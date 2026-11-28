using System.Windows;
using BinarySearchTree.ViewModels;
namespace BinarySearchTree;
public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); DataContext = new MainViewModel(); }
}
