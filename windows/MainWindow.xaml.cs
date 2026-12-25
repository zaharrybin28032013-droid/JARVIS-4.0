using System.Windows;

namespace Jarvis.Windows;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        SystemStatus.Text = "DESKTOP SHELL READY";
    }
}
