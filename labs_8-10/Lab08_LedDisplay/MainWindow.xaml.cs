using System.Windows;
using LedDisplay.ViewModels;
namespace LedDisplay;
public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); DataContext = new MainViewModel(); }
}
