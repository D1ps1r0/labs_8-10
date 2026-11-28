using System.Windows;
using SparseMatrix.ViewModels;
namespace SparseMatrix;
public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); DataContext = new MainViewModel(); }
}
