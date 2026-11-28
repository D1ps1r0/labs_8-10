using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using SparseMatrix.Infrastructure;
using SparseMatrix.Models;
using Matrix = SparseMatrix.Models.SparseMatrix;
namespace SparseMatrix.ViewModels;
public sealed class MainViewModel : ObservableObject
{
    private Matrix _matrix = new(4, 4);
    private string _row = "0";
    private string _column = "0";
    private string _value = "5";
    private string _scale = "2";
    private string _status = "Матриця 4×4 з демонстраційними значеннями.";
    private string _stats = "";
    public ObservableCollection<MatrixEntry> Entries { get; } = new();
    public string RowText { get => _row; set => Set(ref _row, value); }
    public string ColumnText { get => _column; set => Set(ref _column, value); }
    public string ValueText { get => _value; set => Set(ref _value, value); }
    public string ScaleText { get => _scale; set => Set(ref _scale, value); }
    public string Status { get => _status; set => Set(ref _status, value); }
    public string Stats { get => _stats; set => Set(ref _stats, value); }
    public ICommand SetCommand { get; }
    public ICommand RemoveCommand { get; }
    public ICommand TransposeCommand { get; }
    public ICommand ScaleCommand { get; }
    public ICommand AddDemoCommand { get; }
    public ICommand MultiplyDemoCommand { get; }
    public ICommand TestCommand { get; }
    public MainViewModel()
    {
        SetCommand = new RelayCommand(_ => SetValue(false));
        RemoveCommand = new RelayCommand(_ => SetValue(true));
        TransposeCommand = new RelayCommand(_ => { _matrix = _matrix.Transpose(); Update(); Status = "Матрицю транспоновано."; });
        ScaleCommand = new RelayCommand(_ => Scale());
        AddDemoCommand = new RelayCommand(_ => AddDemo());
        MultiplyDemoCommand = new RelayCommand(_ => MultiplyDemo());
        TestCommand = new RelayCommand(_ => { try { Status = SparseMatrixChecks.Run(); } catch (Exception ex) { Status = ex.Message; } });
        Demo();
    }
    private void Demo()
    {
        _matrix = new(4, 4);
        _matrix[0, 0] = 5; _matrix[0, 3] = 2; _matrix[2, 1] = -7; _matrix[3, 3] = 9;
        Update();
    }
    private void Update()
    {
        Entries.Clear();
        foreach (var entry in _matrix.Entries) Entries.Add(entry);
        Stats = $"{_matrix.Rows} × {_matrix.Columns}; ненульових: {_matrix.NonZeroCount}; щільних комірок: {(long)_matrix.Rows * _matrix.Columns}";
    }
    private void SetValue(bool remove)
    {
        if (!int.TryParse(RowText, out int row) || !int.TryParse(ColumnText, out int col) ||
            !double.TryParse(ValueText.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double val) || !double.IsFinite(val))
        { Status = "Некоректні координати або значення."; return; }
        try { _matrix[row, col] = remove ? 0 : val; Update(); Status = "Елемент оновлено."; }
        catch (ArgumentOutOfRangeException ex) { Status = ex.Message; }
    }
    private void Scale()
    {
        if (!double.TryParse(ScaleText.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double value) || !double.IsFinite(value))
        { Status = "Некоректний множник."; return; }
        try { _matrix = _matrix * value; Update(); Status = $"Матрицю помножено на {value}."; }
        catch (ArgumentException ex) { Status = ex.Message; }
    }
    private void AddDemo()
    {
        Matrix other = new(_matrix.Rows, _matrix.Columns);
        other[0, 0] = 1;
        _matrix += other; Update(); Status = "Додано матрицю, де (0,0) = 1.";
    }
    private void MultiplyDemo()
    {
        Matrix identity = new(_matrix.Columns, _matrix.Columns);
        for (int i = 0; i < identity.Rows; i++) identity[i, i] = 1;
        _matrix *= identity; Update(); Status = "Множення на одиничну матрицю виконано.";
    }
}
