namespace Proiect2MIP;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Aici este linia critic?: îi spunem s? porneasc? AppShell
        MainPage = new AppShell();
    }
}