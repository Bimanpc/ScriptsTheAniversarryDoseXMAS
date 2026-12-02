
#include <QApplication>
#include <QMainWindow>
#include <QGraphicsView>
#include <QGraphicsScene>
#include <QGraphicsEllipseItem>
#include <QGraphicsPolygonItem>
#include <QGraphicsRectItem>
#include <QGraphicsTextItem>
#include <QToolBar>
#include <QAction>
#include <QFileDialog>
#include <QMessageBox>
#include <QFile>
#include <QTextStream>
#include <QPainter>
#include <QGraphicsLineItem>
#include <QPen>
#include <QBrush>
#include <QPolygonF>

class CCTVDesigner : public QMainWindow {
    Q_OBJECT

public:
    QGraphicsScene *scene;
    QGraphicsView *view;
    int cameraCount = 0;

    CCTVDesigner() {
        setWindowTitle("CCTV CAMZ - Room Designer");
        resize(1100, 750);

        scene = new QGraphicsScene(this);
        scene->setSceneRect(0, 0, 900, 600);
        scene->setBackgroundBrush(QColor("#18212f"));

        view = new QGraphicsView(scene);
        view->setRenderHint(QPainter::Antialiasing);
        view->setDragMode(
            QGraphicsView::RubberBandDrag
        );

        setCentralWidget(view);

        QToolBar *toolbar = addToolBar("Designer");

        addAction(toolbar, "Add Camera",
                  [this]() { addCamera(); });

        addAction(toolbar, "Add Room",
                  [this]() { addRoom(); });

        addAction(toolbar, "Add Wall",
                  [this]() { addWall(); });

        addAction(toolbar, "Add Door",
                  [this]() { addDoor(); });

        addAction(toolbar, "Add Window",
                  [this]() { addWindow(); });

        addAction(toolbar, "Save",
                  [this]() { saveProject(); });

        addAction(toolbar, "Load",
                  [this]() { loadProject(); });

        addAction(toolbar, "Export PNG",
                  [this]() { exportPNG(); });

        addRoom();
    }

    void addAction(QToolBar *toolbar,
                   QString name,
                   std::function<void()> callback) {
        QAction *action = toolbar->addAction(name);
        connect(action, &QAction::triggered,
                this, callback);
    }

    void addRoom() {
        QPen pen(QColor("#42a5f5"), 5);

        auto *room = scene->addRect(
            100, 100, 650, 400,
            pen, QBrush(Qt::NoBrush)
        );

        room->setZValue(-5);
    }

    void addCamera() {
        cameraCount++;

        QPointF position(
            150 + (cameraCount % 5) * 90,
            150 + (cameraCount % 3) * 70
        );

        QPolygonF cone;
        cone << QPointF(0, 0)
             << QPointF(130, -55)
             << QPointF(130, 55);

        auto *coverage = scene->addPolygon(
            cone,
            QPen(QColor(0, 255, 100, 100)),
            QBrush(QColor(0, 255, 100, 45))
        );

        coverage->setPos(position);
        coverage->setFlag(
            QGraphicsItem::ItemIsMovable
        );
        coverage->setFlag(
            QGraphicsItem::ItemIsSelectable
        );

        auto *camera = scene->addEllipse(
            -12, -12, 24, 24,
            QPen(Qt::white, 2),
            QBrush(QColor("#00c853"))
        );

        camera->setPos(position);
        camera->setFlag(
            QGraphicsItem::ItemIsMovable
        );
        camera->setFlag(
            QGraphicsItem::ItemIsSelectable
        );

        auto *label = scene->addText(
            QString("CAM %1").arg(cameraCount)
        );

        label->setDefaultTextColor(Qt::white);
        label->setPos(position + QPointF(-20, 15));
        label->setFlag(
            QGraphicsItem::ItemIsMovable
        );
    }

    void addWall() {
        QPen pen(QColor("#eeeeee"), 8);

        auto *wall = scene->addLine(
            200, 200, 450, 200, pen
        );

        wall->setFlag(
            QGraphicsItem::ItemIsMovable
        );
    }

    void addDoor() {
        auto *door = scene->addRect(
            300, 490, 90, 12,
            QPen(Qt::yellow, 2),
            QBrush(QColor("#f9a825"))
        );

        door->setFlag(
            QGraphicsItem::ItemIsMovable
        );
    }

    void addWindow() {
        auto *window = scene->addRect(
            500, 100, 100, 12,
            QPen(Qt::cyan, 2),
            QBrush(QColor("#00bcd4"))
        );

        window->setFlag(
            QGraphicsItem::ItemIsMovable
        );
    }

    void saveProject() {
        QString filename = QFileDialog::getSaveFileName(
            this, "Save CCTV Project",
            "", "CCTV Project (*.txt)"
        );

        if (filename.isEmpty()) return;

        QFile file(filename);

        if (!file.open(QIODevice::WriteOnly |
                       QIODevice::Text)) {
            QMessageBox::warning(
                this, "Error", "Cannot save project."
            );
            return;
        }

        QTextStream out(&file);

        for (auto *item : scene->items()) {
            QPointF p = item->pos();

            out << item->type() << " "
                << p.x() << " "
                << p.y() << "\n";
        }

        file.close();

        QMessageBox::information(
            this, "Saved", "Project saved!"
        );
    }

    void loadProject() {
        QString filename = QFileDialog::getOpenFileName(
            this, "Load CCTV Project",
            "", "CCTV Project (*.txt)"
        );

        if (filename.isEmpty()) return;

        QFile file(filename);

        if (!file.open(QIODevice::ReadOnly |
                       QIODevice::Text)) {
            QMessageBox::warning(
                this, "Error", "Cannot open project."
            );
            return;
        }

        scene->clear();
        cameraCount = 0;

        QTextStream in(&file);
        QString line;

        while (in.readLineInto(&line)) {
            QStringList parts = line.split(' ');

            if (parts.size() < 3) continue;

            int type = parts[0].toInt();
            qreal x = parts[1].toDouble();
            qreal y = parts[2].toDouble();

            if (type == QGraphicsRectItem::Type) {
                scene->addRect(
                    x, y, 80, 20,
                    QPen(Qt::white),
                    QBrush(Qt::darkGray)
                );
            }
        }

        file.close();

        QMessageBox::information(
            this, "Loaded",
            "Project data loaded. "
            "Basic saved shapes were restored."
        );
    }

    void exportPNG() {
        QString filename = QFileDialog::getSaveFileName(
            this, "Export Floor Plan",
            "cctv-floorplan.png",
            "PNG Image (*.png)"
        );

        if (filename.isEmpty()) return;

        QImage image(1200, 800,
                     QImage::Format_ARGB32);

        image.fill(QColor("#18212f"));

        QPainter painter(&image);
        painter.setRenderHint(
            QPainter::Antialiasing
        );

        scene->render(&painter);
        painter.end();

        image.save(filename);
    }
};

int main(int argc, char *argv[]) {
    QApplication app(argc, argv);

    CCTVDesigner window;
    window.show();

    return app.exec();
}

#include "main.moc"
