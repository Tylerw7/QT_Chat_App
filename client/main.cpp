#include <QApplication>
#include <QFormLayout>
#include <QLabel>
#include <QLineEdit>
#include <QPushButton>
#include <QVBoxLayout>
#include <QWidget>

int main(int argc, char *argv[])
{
    QApplication app(argc, argv);

    QWidget window;
    window.setWindowTitle("Chat - Sign in");

    auto *title = new QLabel("Welcome back");
    auto *usernameEdit = new QLineEdit;
    auto *passwordEdit = new QLineEdit;
    auto *signInButton = new QPushButton("Sign in");

    auto *form = new QFormLayout;
    form->addRow("Username", usernameEdit);
    form->addRow("Password", passwordEdit);

    auto *layout = new QVBoxLayout(&window);
    layout->addWidget(title);
    layout->addLayout(form);
    layout->addWidget(signInButton);

    window.show();
    return app.exec();
}