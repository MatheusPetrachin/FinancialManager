using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using FinancialManager.Application.Models;
using FinancialManager.Domain.ValueObjects;

namespace FinancialManager.Desktop.Controls;

public partial class CashFlowChart : UserControl
{
    private static readonly Brush IncomeBrush = new SolidColorBrush(Color.FromRgb(22, 163, 74));
    private static readonly Brush OutflowBrush = new SolidColorBrush(Color.FromRgb(220, 38, 38));
    private IReadOnlyList<DailyCashFlowPoint> _points = [];

    public CashFlowChart()
    {
        InitializeComponent();
    }

    public void SetData(IReadOnlyList<DailyCashFlowPoint> points)
    {
        _points = points;
        Draw();
    }

    private void PlotCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => Draw();

    private void Draw()
    {
        PlotCanvas.Children.Clear();
        var width = PlotCanvas.ActualWidth;
        var height = PlotCanvas.ActualHeight;
        if (width < 80 || height < 80 || _points.Count == 0)
        {
            return;
        }

        var hasMovement = _points.Any(point =>
            point.IncomeCents != 0 || point.OutflowCents != 0 || point.CumulativeBalanceCents != 0);
        EmptyStatePanel.Visibility = hasMovement ? Visibility.Collapsed : Visibility.Visible;
        if (!hasMovement)
        {
            return;
        }

        const double left = 10;
        const double right = 10;
        const double top = 10;
        const double bottom = 24;
        var chartWidth = width - left - right;
        var chartHeight = height - top - bottom;
        var zeroY = top + chartHeight / 2;

        var maxValue = _points
            .SelectMany(point => new[] { Math.Abs(point.IncomeCents), Math.Abs(point.OutflowCents), Math.Abs(point.CumulativeBalanceCents) })
            .DefaultIfEmpty(1)
            .Max();
        maxValue = Math.Max(maxValue, 1);

        var gridBrush = TryFindResource("DividerStrokeColorDefaultBrush") as Brush
                        ?? new SolidColorBrush(Color.FromRgb(100, 100, 100));
        var secondaryTextBrush = TryFindResource("TextFillColorSecondaryBrush") as Brush
                                 ?? new SolidColorBrush(Color.FromRgb(107, 114, 128));
        var balanceBrush = TryFindResource("ChartBalanceBrush") as Brush
                           ?? new SolidColorBrush(Color.FromRgb(124, 108, 242));

        foreach (var gridY in new[] { top + chartHeight * 0.25, zeroY, top + chartHeight * 0.75 })
        {
            PlotCanvas.Children.Add(new Line
            {
                X1 = left,
                X2 = width - right,
                Y1 = gridY,
                Y2 = gridY,
                Stroke = gridBrush,
                StrokeThickness = gridY == zeroY ? 1.2 : 0.7,
                Opacity = gridY == zeroY ? 0.9 : 0.45
            });
        }

        var slotWidth = chartWidth / _points.Count;
        var barWidth = Math.Max(2, Math.Min(8, slotWidth * 0.28));
        var scale = chartHeight * 0.45 / maxValue;
        var linePoints = new PointCollection();

        for (var index = 0; index < _points.Count; index++)
        {
            var point = _points[index];
            var centerX = left + slotWidth * index + slotWidth / 2;
            var dateText = point.Date.ToString("dd/MM");
            AddBar(centerX - barWidth - 1, zeroY, point.IncomeCents * scale, barWidth, IncomeBrush, true,
                $"{dateText} · Receitas: {Currency(point.IncomeCents)}");
            AddBar(centerX + 1, zeroY, point.OutflowCents * scale, barWidth, OutflowBrush, false,
                $"{dateText} · Saídas: {Currency(point.OutflowCents)}");
            linePoints.Add(new Point(centerX, zeroY - point.CumulativeBalanceCents * scale));
        }

        PlotCanvas.Children.Add(new Polyline
        {
            Points = linePoints,
            Stroke = balanceBrush,
            StrokeThickness = 2.5,
            StrokeLineJoin = PenLineJoin.Round
        });

        for (var index = 0; index < _points.Count; index++)
        {
            var point = _points[index];
            if (point.IncomeCents == 0 && point.OutflowCents == 0)
            {
                continue;
            }

            var centerX = left + slotWidth * index + slotWidth / 2;
            var centerY = zeroY - point.CumulativeBalanceCents * scale;
            var marker = new Ellipse
            {
                Width = 7,
                Height = 7,
                Fill = balanceBrush,
                Stroke = TryFindResource("CardBackgroundFillColorDefaultBrush") as Brush ?? Brushes.White,
                StrokeThickness = 1.5,
                ToolTip = $"{point.Date:dd/MM} · Saldo: {Currency(point.CumulativeBalanceCents)}"
            };
            Canvas.SetLeft(marker, centerX - 3.5);
            Canvas.SetTop(marker, centerY - 3.5);
            PlotCanvas.Children.Add(marker);
        }

        var labelInterval = Math.Max(1, _points.Count / 6);
        for (var index = 0; index < _points.Count; index += labelInterval)
        {
            var label = new TextBlock
            {
                Text = _points[index].Date.Day.ToString("00"),
                Foreground = secondaryTextBrush,
                FontSize = 10
            };
            Canvas.SetLeft(label, left + slotWidth * index + slotWidth / 2 - 7);
            Canvas.SetTop(label, height - 18);
            PlotCanvas.Children.Add(label);
        }
    }

    private void AddBar(double x, double zeroY, double magnitude, double width, Brush brush, bool upward, string toolTip)
    {
        if (magnitude <= 0)
        {
            return;
        }

        var rectangle = new Rectangle
        {
            Width = width,
            Height = Math.Max(1, magnitude),
            Fill = brush,
            RadiusX = 2,
            RadiusY = 2,
            Opacity = 0.88,
            ToolTip = toolTip
        };
        Canvas.SetLeft(rectangle, x);
        Canvas.SetTop(rectangle, upward ? zeroY - magnitude : zeroY);
        PlotCanvas.Children.Add(rectangle);
    }

    private static string Currency(long cents) => new Money(cents).ToCurrency();
}
