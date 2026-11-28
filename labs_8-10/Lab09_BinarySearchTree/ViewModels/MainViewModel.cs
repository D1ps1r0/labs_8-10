using System.Collections.ObjectModel;
using System.Windows.Input;
using BinarySearchTree.Infrastructure;
using BinarySearchTree.Models;
namespace BinarySearchTree.ViewModels;
public sealed class TreeItem
{
    public string Name { get; init; } = "";
    public ObservableCollection<TreeItem> Children { get; } = new();
}
public sealed class MainViewModel : ObservableObject
{
    private readonly InventoryTree _tree = new();
    private string _input = "50, 30, 70, 20, 40, 60, 80";
    private string _status = "Демонстраційне дерево готове.";
    private string _inorder = "";
    private string _preorder = "";
    private string _postorder = "";
    private string _statistics = "";
    public string InputText { get => _input; set => Set(ref _input, value); }
    public string Status { get => _status; set => Set(ref _status, value); }
    public string Inorder { get => _inorder; set => Set(ref _inorder, value); }
    public string Preorder { get => _preorder; set => Set(ref _preorder, value); }
    public string Postorder { get => _postorder; set => Set(ref _postorder, value); }
    public string Statistics { get => _statistics; set => Set(ref _statistics, value); }
    public ObservableCollection<TreeItem> Roots { get; } = new();
    public ICommand AddCommand { get; }
    public ICommand FindCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand DemoCommand { get; }
    public MainViewModel()
    {
        AddCommand = new RelayCommand(_ => Add());
        FindCommand = new RelayCommand(_ => Find());
        DeleteCommand = new RelayCommand(_ => Delete());
        ClearCommand = new RelayCommand(_ => { _tree.Clear(); Refresh(); Status = "Дерево очищено."; });
        DemoCommand = new RelayCommand(_ => LoadDemo());
        LoadDemo();
    }
    private static TreeItem Build(Node node, string side = "Корінь")
    {
        TreeItem item = new() { Name = $"{side}: {node.Value}" };
        if (node.Left is not null) item.Children.Add(Build(node.Left, "L"));
        if (node.Right is not null) item.Children.Add(Build(node.Right, "R"));
        return item;
    }
    private void Refresh()
    {
        Roots.Clear();
        if (_tree.Root is not null) Roots.Add(Build(_tree.Root));
        Inorder = string.Join(" → ", _tree.Inorder());
        Preorder = string.Join(" → ", _tree.Preorder());
        Postorder = string.Join(" → ", _tree.Postorder());
        Statistics = $"Кількість: {_tree.Count}  |  Висота: {_tree.Height}  |  Мінімум: {_tree.Min?.ToString() ?? "немає даних"}  |  Максимум: {_tree.Max?.ToString() ?? "немає даних"}";
    }
    private void LoadDemo()
    {
        _tree.Clear();
        foreach (int value in new[] { 50, 30, 70, 20, 40, 60, 80 }) _tree.Add(value);
        Refresh(); Status = "Завантажено 50, 30, 70, 20, 40, 60, 80.";
    }
    private bool TryOne(out int value)
    {
        bool ok = int.TryParse(InputText.Trim(), out value) && value is >= 1 and <= 999999;
        if (!ok) Status = "Уведіть один номер від 1 до 999999.";
        return ok;
    }
    private void Add()
    {
        int added = 0, duplicates = 0, rejected = 0;
        string[] entries = InputText.Split(new[] { ',', ' ', ';', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string entry in entries)
        {
            if (!int.TryParse(entry, out int value) || value is < 1 or > 999999) { rejected++; continue; }
            if (_tree.Add(value)) added++; else duplicates++;
        }
        Refresh(); Status = $"Додано: {added}; дублікати: {duplicates}; некоректні: {rejected}.";
    }
    private void Find()
    {
        if (!TryOne(out int value)) return;
        var path = _tree.FindPath(value, out bool found);
        Status = $"Номер {value}: {(found ? "знайдено" : "не знайдено")}. Шлях: {string.Join(" → ", path)}";
    }
    private void Delete()
    {
        if (!TryOne(out int value)) return;
        bool removed = _tree.Delete(value); Refresh();
        Status = removed ? $"Номер {value} видалено." : $"Номера {value} у дереві немає.";
    }
}
