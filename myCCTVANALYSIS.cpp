
#include <opencv2/opencv.hpp>
#include <iostream>
#include <fstream>
#include <string>
#include <ctime>
#include <filesystem>

using namespace cv;
using namespace std;

class AICCTVAnalyzer {
private:
    VideoCapture camera;
    Mat frame, previousFrame, gray, diff;
    Ptr<BackgroundSubtractor> bg =
        createBackgroundSubtractorMOG2();

    int motionThreshold = 5000;
    int eventCount = 0;

public:

    void initialize(string source) {

        if (source == "0")
            camera.open(0);
        else
            camera.open(source);

        if (!camera.isOpened()) {
            cout << "Cannot open CCTV camera/video!\n";
            exit(1);
        }

        filesystem::create_directories("snapshots");

        cout << "AI CCTV Analyzer Started!\n";
    }

    void motionDetection(Mat& image) {

        Mat mask;
        bg->apply(image, mask);

        threshold(mask, mask, 200, 255, THRESH_BINARY);

        morphologyEx(mask, mask, MORPH_OPEN,
                     getStructuringElement(
                         MORPH_RECT, Size(3, 3)));

        vector<vector<Point>> contours;

        findContours(mask, contours,
                     RETR_EXTERNAL,
                     CHAIN_APPROX_SIMPLE);

        for (auto& contour : contours) {

            double area = contourArea(contour);

            if (area > motionThreshold) {

                Rect box = boundingRect(contour);

                rectangle(image, box,
                          Scalar(0, 0, 255), 2);

                putText(image, "MOTION DETECTED",
                        Point(box.x, box.y - 10),
                        FONT_HERSHEY_SIMPLEX,
                        0.6, Scalar(0, 0, 255), 2);

                eventCount++;

                saveSnapshot(image);
            }
        }
    }

    void saveSnapshot(Mat& image) {

        static time_t lastCapture = 0;
        time_t now = time(nullptr);

        if (now - lastCapture < 3)
            return;

        lastCapture = now;

        string filename =
            "snapshots/event_" +
            to_string(now) + ".jpg";

        imwrite(filename, image);

        cout << "[EVENT] Snapshot saved: "
             << filename << endl;
    }

    void displayInformation(Mat& image) {

        putText(image,
                "AI CCTV VIDEO ANALYZER",
                Point(20, 35),
                FONT_HERSHEY_SIMPLEX,
                0.8, Scalar(0, 255, 0), 2);

        putText(image,
                "Events: " + to_string(eventCount),
                Point(20, 70),
                FONT_HERSHEY_SIMPLEX,
                0.7, Scalar(255, 255, 0), 2);
    }

    void run() {

        while (true) {

            camera >> frame;

            if (frame.empty())
                break;

            motionDetection(frame);
            displayInformation(frame);

            imshow("AI LLM CCTV Analyzer", frame);

            char key = (char)waitKey(30);

            if (key == 27 || key == 'q')
                break;
        }

        camera.release();
        destroyAllWindows();
    }
};

int main(int argc, char* argv[]) {

    cout << "================================\n";
    cout << " AI LLM CCTV VIDEO ANALYSIS\n";
    cout << "================================\n";

    string source = "0";

    if (argc > 1)
        source = argv[1];

    AICCTVAnalyzer analyzer;

    analyzer.initialize(source);
    analyzer.run();

    return 0;
}
