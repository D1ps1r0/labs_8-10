using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using LedDisplay.Infrastructure;
using LedDisplay.Models;
namespace LedDisplay.ViewModels;
public sealed class PixelCell : ObservableObject
{
    public int X { get; }
    public int Y { get; }
    private bool _isOn;
    public bool IsOn { get => _isOn; set => Set(ref _isOn, value); }
    public PixelCell(int x, int y) { X = x; Y = y; }
}
public sealed class MainViewModel : ObservableObject
{
    private readonly DispatcherTimer _timer = new();
    private Glyph8x10 _editedGlyph = GlyphFont.Get('A');
    private int _offset;
    private string _text = "HELLO 2026 ";
    private string _hex = "";
    private string _speedText = "130";
    private string _status = "Редактор 8×10 і рухомий дисплей 64×10.";
    private bool[,] _pixels = new bool[10, 64];
    public ObservableCollection<PixelCell> EditorCells { get; } = new();
    public string Text { get => _text; set { if (Set(ref _text, value)) { _offset = 0; Redraw(); } } }
    public string HexText { get => _hex; set => Set(ref _hex, value); }
    public string SpeedText { get => _speedText; set => Set(ref _speedText, value); }
    public string Status { get => _status; set => Set(ref _status, value); }
    public bool[,] Pixels { get => _pixels; set => Set(ref _pixels, value); }
    public ICommand StartCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand ImportCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand ToggleCommand { get; }
    public MainViewModel()
    {
        for (int y = 0; y < 10; y++) for (int x = 0; x < 8; x++) EditorCells.Add(new(x, y));
        _timer.Interval = TimeSpan.FromMilliseconds(130);
        _timer.Tick += (_, _) => { _offset++; Redraw(); };
        ToggleCommand = new RelayCommand(o => Toggle(o as PixelCell));
        StartCommand = new RelayCommand(_ => Start());
        StopCommand = new RelayCommand(_ => _timer.Stop());
        ImportCommand = new RelayCommand(_ => Import());
        ResetCommand = new RelayCommand(_ => { _editedGlyph = GlyphFont.Get('A'); UpdateEditor(); });
        UpdateEditor(); Redraw();
    }
    private void Toggle(PixelCell? cell)
    {
        if (cell is null) return;
        _editedGlyph.Toggle(cell.X, cell.Y);
        UpdateEditor();
    }
    private void UpdateEditor()
    {
        foreach (var cell in EditorCells) cell.IsOn = _editedGlyph.GetPixel(cell.X, cell.Y);
        HexText = _editedGlyph.ToHex();
    }
    private void Import()
    {
        try { _editedGlyph = Glyph8x10.FromHex(HexText); UpdateEditor(); Status = "10 HEX-байтів успішно імпортовано."; }
        catch (Exception ex) when (ex is FormatException or OverflowException or ArgumentException) { Status = ex.Message; }
    }
    private void Start()
    {
        if (!int.TryParse(SpeedText, out int interval) || interval < 30 || interval > 1500)
        {
            Status = "Швидкість: інтервал 30–1500 мс."; return;
        }
        _timer.Interval = TimeSpan.FromMilliseconds(interval);
        _timer.Start(); Status = "Прокручування запущено.";
    }
    private void Redraw()
    {
        string line = string.IsNullOrEmpty(Text) ? " " : Text;
        var glyphs = line.Select(GlyphFont.Get).ToArray();
        int width = glyphs.Length * 8;
        bool[,] screen = new bool[10, 64];
        for (int x = 0; x < 64; x++)
        {
            int position = (_offset + x) % width;
            var glyph = glyphs[position / 8];
            for (int y = 0; y < 10; y++) screen[y, x] = glyph.GetPixel(position % 8, y);
        }
        Pixels = screen;
    }
}
