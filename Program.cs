using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

const string endpoint = "https://api.openai.com/v1/responses";
string? apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
string model = Environment.GetEnvironmentVariable("OPENAI_MODEL") ?? "gpt-6.2-astra";

using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
if (!string.IsNullOrWhiteSpace(apiKey))
{
    httpClient.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", apiKey);
}

Console.WriteLine("AI Calculator");
Console.WriteLine("Type an expression or ask a math question. Type 'quit' to exit.");
Console.WriteLine();

while (true)
{
    Console.Write("You: ");
    string? input = Console.ReadLine();

    if (input is null || input.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase))
        break;

    if (string.IsNullOrWhiteSpace(input))
        continue;

    // Plain arithmetic works locally and does not need an API key.
    try
    {
        double localResult = ExpressionEvaluator.Evaluate(input);
        PrintAnswer("Expression", input, localResult);
        continue;
    }
    catch (FormatException)
    {
        // Treat non-expression input as a natural-language request for the AI.
    }
    catch (DivideByZeroException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
        continue;
    }
    catch (ArithmeticException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
        continue;
    }

    if (string.IsNullOrWhiteSpace(apiKey))
    {
        Console.WriteLine("For natural-language questions, set the OPENAI_API_KEY environment variable.");
        Console.WriteLine("Basic expressions such as (12 + 8) / 2 work without an API key.");
        continue;
    }

    try
    {
        string expression = await GetExpressionFromModelAsync(httpClient, endpoint, model, input);

        if (expression.Equals("UNSUPPORTED", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("I can handle arithmetic with +, -, *, /, powers, and parentheses.");
            continue;
        }

        double result = ExpressionEvaluator.Evaluate(expression);
        PrintAnswer("AI expression", expression, result);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

static void PrintAnswer(string label, string expression, double result)
{
    string formattedResult = result.ToString("G", CultureInfo.InvariantCulture);
    Console.WriteLine($"{label}: {expression}");
    Console.WriteLine($"Result: {formattedResult}");
    Console.WriteLine();
}

static async Task<string> GetExpressionFromModelAsync(
    HttpClient httpClient,
    string endpoint,
    string model,
    string question)
{
    const string instructions = """
        Convert the user's request into one arithmetic expression only.
        Allowed syntax: decimal numbers, parentheses, +, -, *, /, and ^ for powers.
        Convert percentages into decimal arithmetic. For square roots, use a power of 0.5.
        Do not calculate the answer. Do not include markdown or an explanation.
        If the request is not a supported arithmetic question, output exactly UNSUPPORTED.
        """;

    var requestBody = new
    {
        model,
        instructions,
        input = question
    };

    using var requestContent = new StringContent(
        JsonSerializer.Serialize(requestBody),
        Encoding.UTF8,
        "application/json");

    using HttpResponseMessage response = await httpClient.PostAsync(endpoint, requestContent);
    string responseBody = await response.Content.ReadAsStringAsync();

    if (!response.IsSuccessStatusCode)
    {
        throw new InvalidOperationException(
            $"OpenAI API returned {(int)response.StatusCode}: {responseBody}");
    }

    using JsonDocument document = JsonDocument.Parse(responseBody);
    if (!document.RootElement.TryGetProperty("output", out JsonElement output) ||
        output.ValueKind != JsonValueKind.Array)
    {
        throw new InvalidOperationException("The API response did not contain an output array.");
    }

    var text = new StringBuilder();
    foreach (JsonElement item in output.EnumerateArray())
    {
        if (!item.TryGetProperty("type", out JsonElement itemType) ||
            itemType.GetString() != "message" ||
            !item.TryGetProperty("content", out JsonElement content) ||
            content.ValueKind != JsonValueKind.Array)
        {
            continue;
        }

        foreach (JsonElement part in content.EnumerateArray())
        {
            if (part.TryGetProperty("type", out JsonElement partType) &&
                partType.GetString() == "output_text" &&
                part.TryGetProperty("text", out JsonElement textValue))
            {
                text.Append(textValue.GetString());
            }
        }
    }

    string expression = text.ToString().Trim();
    if (expression.Length == 0)
        throw new InvalidOperationException("The model returned no expression.");

    return expression;
}

internal static class ExpressionEvaluator
{
    public static double Evaluate(string expression)
    {
        if (expression.Length > 256)
            throw new FormatException("Expression is too long.");

        var parser = new Parser(expression);
        double result = parser.Parse();

        if (!double.IsFinite(result))
            throw new ArithmeticException("The result is outside the supported number range.");

        return result;
    }

    private sealed class Parser(string text)
    {
        private int _position;
        private int _parenthesisDepth;

        public double Parse()
        {
            double result = ParseExpression();
            SkipWhitespace();

            if (_position != text.Length)
                throw new FormatException($"Unexpected character '{text[_position]}'.");

            return result;
        }

        private double ParseExpression()
        {
            double value = ParseTerm();

            while (true)
            {
                if (Match('+'))
                    value += ParseTerm();
                else if (Match('-'))
                    value -= ParseTerm();
                else
                    return value;
            }
        }

        private double ParseTerm()
        {
            double value = ParseUnary();

            while (true)
            {
                if (Match('*'))
                {
                    value *= ParseUnary();
                }
                else if (Match('/'))
                {
                    double divisor = ParseUnary();
                    if (divisor == 0)
                        throw new DivideByZeroException("Cannot divide by zero.");
                    value /= divisor;
                }
                else
                {
                    return value;
                }
            }
        }

        private double ParseUnary()
        {
            if (Match('+'))
                return ParseUnary();
            if (Match('-'))
                return -ParseUnary();

            return ParsePower();
        }

        private double ParsePower()
        {
            double value = ParsePrimary();
            if (Match('^'))
                value = Math.Pow(value, ParseUnary());
            return value;
        }

        private double ParsePrimary()
        {
            SkipWhitespace();

            if (Match('('))
            {
                _parenthesisDepth++;
                if (_parenthesisDepth > 32)
                    throw new FormatException("Too many nested parentheses.");

                double value = ParseExpression();
                if (!Match(')'))
                    throw new FormatException("Missing closing parenthesis.");

                _parenthesisDepth--;
                return value;
            }

            return ParseNumber();
        }

        private double ParseNumber()
        {
            SkipWhitespace();
            int start = _position;
            bool hasDigit = false;

            while (_position < text.Length && char.IsDigit(text[_position]))
            {
                hasDigit = true;
                _position++;
            }

            if (_position < text.Length && text[_position] == '.')
            {
                _position++;
                while (_position < text.Length && char.IsDigit(text[_position]))
                {
                    hasDigit = true;
                    _position++;
                }
            }

            if (!hasDigit)
                throw new FormatException("Expected a number.");

            if (_position < text.Length && (text[_position] == 'e' || text[_position] == 'E'))
            {
                _position++;
                if (_position < text.Length && (text[_position] == '+' || text[_position] == '-'))
                    _position++;

                int exponentStart = _position;
                while (_position < text.Length && char.IsDigit(text[_position]))
                    _position++;

                if (exponentStart == _position)
                    throw new FormatException("Invalid exponent.");
            }

            string token = text[start.._position];
            if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                throw new FormatException($"Invalid number '{token}'.");

            return value;
        }

        private bool Match(char expected)
        {
            SkipWhitespace();
            if (_position >= text.Length || text[_position] != expected)
                return false;

            _position++;
            return true;
        }

        private void SkipWhitespace()
        {
            while (_position < text.Length && char.IsWhiteSpace(text[_position]))
                _position++;
        }
    }
}
