' Ancient Greek Text To Speech
Option Explicit

Dim Voice
Set Voice = CreateObject("SAPI.SpVoice")

Voice.Rate = 0
Voice.Volume = 100

Dim Text
Text = "Χαῖρε, ὦ φίλε. Καλῶς ἦλθες. Αὕτη ἐστὶ δοκιμὴ συνθέσεως φωνῆς ἐν τῇ Ἑλληνικῇ γλώσσῃ."

Voice.Speak Text

Set Voice = Nothing
