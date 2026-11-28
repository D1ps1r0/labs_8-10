using System.Windows;
using System.Windows.Media;
namespace LedDisplay.Controls;
public sealed class LedMatrixControl : FrameworkElement
{
    public static readonly DependencyProperty PixelsProperty = DependencyProperty.Register(nameof(Pixels), typeof(bool[,]), typeof(LedMatrixControl), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
    public bool[,]? Pixels { get => (bool[,]?)GetValue(PixelsProperty); set => SetValue(PixelsProperty, value); }
    protected override Size MeasureOverride(Size availableSize) => new(640, 100);
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromRgb(13, 24, 42)), null, new Rect(0, 0, ActualWidth, ActualHeight), 12, 12);
        if (Pixels is null) return;
        double width = ActualWidth / 64;
        double height = ActualHeight / 10;
        for (int y = 0; y < 10; y++)
            for (int x = 0; x < 64; x++)
                dc.DrawEllipse(Pixels[y, x] ? Brushes.LimeGreen : new SolidColorBrush(Color.FromRgb(37, 54, 67)), null,
                    new Point((x + 0.5) * width, (y + 0.5) * height), Math.Max(1, width * 0.35), Math.Max(1, height * 0.35));
    }
}
