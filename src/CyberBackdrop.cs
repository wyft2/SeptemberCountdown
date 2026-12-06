using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace SeptemberCountdown
{
    /// <summary>
    /// 赛博待机背景：夜城剪影、霓虹网格、绿色代码雨、扫描线。
    /// </summary>
    internal sealed class CyberBackdrop : FrameworkElement
    {
        private sealed class RainColumn
        {
            public double X;
            public double Speed;
            public double Offset;
            public double Alpha;
            public double Height;
            public DrawingGroup Group;
        }

        private readonly Random _random = new Random();
        private readonly List<RainColumn> _columns = new List<RainColumn>();
        private readonly bool _scanlines;
        private readonly int _density;
        private readonly LinearGradientBrush _sky;
        private readonly LinearGradientBrush _groundGlow;
        private readonly Typeface _typeface;
        private readonly CultureInfo _culture = CultureInfo.GetCultureInfo("en-US");
        private DispatcherTimer _timer;
        private double _time;
        private DrawingGroup _city;
        private double _cityWidth;
        private double _cityHeight;

        internal CyberBackdrop(int density, bool scanlines)
        {
            _density = Math.Max(10, Math.Min(60, density));
            _scanlines = scanlines;
            _typeface = new Typeface(new FontFamily("Consolas"),
                FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
            IsHitTestVisible = false;
            SnapsToDevicePixels = false;

            _sky = new LinearGradientBrush();
            _sky.StartPoint = new Point(0, 0);
            _sky.EndPoint = new Point(0, 1);
            _sky.GradientStops.Add(new GradientStop(Color.FromRgb(2, 4, 10), 0));
            _sky.GradientStops.Add(new GradientStop(Color.FromRgb(8, 9, 24), 0.44));
            _sky.GradientStops.Add(new GradientStop(Color.FromRgb(20, 10, 28), 0.67));
            _sky.GradientStops.Add(new GradientStop(Color.FromRgb(3, 5, 12), 1));
            _sky.Freeze();

            _groundGlow = new LinearGradientBrush();
            _groundGlow.StartPoint = new Point(0, 0);
            _groundGlow.EndPoint = new Point(0, 1);
            _groundGlow.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 0));
            _groundGlow.GradientStops.Add(new GradientStop(Color.FromArgb(70, 0, 200, 190), 0.55));
            _groundGlow.GradientStops.Add(new GradientStop(Color.FromArgb(15, 255, 40, 140), 1));
            _groundGlow.Freeze();

            BuildRainColumns();
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (_timer != null)
            {
                return;
            }
            _timer = new DispatcherTimer(DispatcherPriority.Render);
            _timer.Interval = TimeSpan.FromMilliseconds(33);
            _timer.Tick += delegate
            {
                _time += 0.033;
                InvalidateVisual();
            };
            _timer.Start();
            InvalidateVisual();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer = null;
            }
        }

        private void BuildRainColumns()
        {
            string chars = "01ABCDEF#$%&*+=<>/\\|01";
            for (int i = 0; i < _density; i++)
            {
                RainColumn column = new RainColumn();
                column.X = _random.NextDouble();
                column.Speed = 24 + _random.NextDouble() * 90;
                column.Offset = _random.NextDouble() * 1400;
                column.Alpha = 0.18 + _random.NextDouble() * 0.62;
                int lines = 7 + _random.Next(11);
                column.Height = lines * 14;
                DrawingGroup group = new DrawingGroup();
                using (DrawingContext dc = group.Open())
                {
                    for (int line = 0; line < lines; line++)
                    {
                        char ch = chars[_random.Next(chars.Length)];
                        bool head = line == lines - 1;
                        byte alpha = head ? (byte)245 : (byte)(50 + line * 14);
                        Color color = head
                            ? Color.FromRgb(220, 255, 230)
                            : Color.FromRgb(30, 240, 130);
                        SolidColorBrush brush = new SolidColorBrush(
                            Color.FromArgb(alpha, color.R, color.G, color.B));
                        brush.Freeze();
                        FormattedText text = new FormattedText(ch.ToString(), _culture,
                            FlowDirection.LeftToRight, _typeface, 12, brush, 1.0);
                        dc.DrawText(text, new Point(0, line * 14));
                    }
                }
                group.Freeze();
                column.Group = group;
                _columns.Add(column);
            }
        }

        protected override void OnRender(DrawingContext context)
        {
            double width = ActualWidth;
            double height = ActualHeight;
            if (width < 20 || height < 20)
            {
                return;
            }

            context.DrawRectangle(_sky, null, new Rect(0, 0, width, height));

            // 2077 标志性的黄色斜切与霓虹光带
            StreamGeometry yellowWedge = new StreamGeometry();
            using (StreamGeometryContext g = yellowWedge.Open())
            {
                g.BeginFigure(new Point(0, 0), true, true);
                g.LineTo(new Point(width * 0.36, 0), true, false);
                g.LineTo(new Point(width * 0.12, height * 0.34), true, false);
                g.LineTo(new Point(0, height * 0.44), true, false);
            }
            yellowWedge.Freeze();
            LinearGradientBrush yellowFill = new LinearGradientBrush();
            yellowFill.StartPoint = new Point(0, 0);
            yellowFill.EndPoint = new Point(1, 1);
            yellowFill.GradientStops.Add(new GradientStop(Color.FromArgb(100, 252, 238, 10), 0));
            yellowFill.GradientStops.Add(new GradientStop(Color.FromArgb(12, 252, 238, 10), 0.7));
            yellowFill.GradientStops.Add(new GradientStop(Color.FromArgb(0, 252, 238, 10), 1));
            yellowFill.Freeze();
            context.DrawGeometry(yellowFill, null, yellowWedge);

            Pen yellow = new Pen(new SolidColorBrush(Color.FromArgb(210, 252, 238, 10)), 1.4);
            Pen yellowSoft = new Pen(new SolidColorBrush(Color.FromArgb(100, 252, 238, 10)), 1);
            yellow.Freeze();
            yellowSoft.Freeze();
            context.DrawLine(yellow, new Point(0, height * 0.58), new Point(width, height * 0.58));
            context.DrawLine(yellowSoft, new Point(width * 0.58, height * 0.12),
                new Point(width, height * 0.12));

            if (_city == null || Math.Abs(_cityWidth - width) > 2 || Math.Abs(_cityHeight - height) > 2)
            {
                _city = BuildCity(width, height);
                _cityWidth = width;
                _cityHeight = height;
            }
            context.DrawDrawing(_city);

            DrawGrid(context, width, height);

            for (int i = 0; i < _columns.Count; i++)
            {
                RainColumn column = _columns[i];
                double y = (column.Offset + _time * column.Speed) % (height + column.Height) - column.Height;
                context.PushOpacity(column.Alpha);
                context.PushTransform(new TranslateTransform(column.X * width, y));
                context.DrawDrawing(column.Group);
                context.Pop();
                context.Pop();
            }

            // 偶尔掠过的亮色数据流
            double pulse = (_time * 45) % (height + 260) - 260;
            LinearGradientBrush pulseBrush = new LinearGradientBrush();
            pulseBrush.StartPoint = new Point(0, 0);
            pulseBrush.EndPoint = new Point(0, 1);
            pulseBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 0));
            pulseBrush.GradientStops.Add(new GradientStop(Color.FromArgb(55, 39, 255, 177), 0.5));
            pulseBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1));
            pulseBrush.Freeze();
            context.DrawRectangle(pulseBrush, null, new Rect(0, pulse, width, 180));

            if (_scanlines)
            {
                Pen scan = new Pen(new SolidColorBrush(Color.FromArgb(18, 140, 255, 220)), 1);
                scan.Freeze();
                for (double y = 0; y < height; y += 4)
                {
                    context.DrawLine(scan, new Point(0, y), new Point(width, y));
                }
                double sweepY = (_time * 55) % height;
                LinearGradientBrush sweep = new LinearGradientBrush();
                sweep.StartPoint = new Point(0, 0);
                sweep.EndPoint = new Point(0, 1);
                sweep.GradientStops.Add(new GradientStop(Color.FromArgb(0, 60, 255, 220), 0));
                sweep.GradientStops.Add(new GradientStop(Color.FromArgb(28, 60, 255, 220), 0.5));
                sweep.GradientStops.Add(new GradientStop(Color.FromArgb(0, 60, 255, 220), 1));
                sweep.Freeze();
                context.DrawRectangle(sweep, null, new Rect(0, sweepY - 45, width, 90));
            }
        }

        private DrawingGroup BuildCity(double width, double height)
        {
            DrawingGroup group = new DrawingGroup();
            using (DrawingContext dc = group.Open())
            {
                double horizon = height * 0.64;
                dc.DrawRectangle(_groundGlow, null, new Rect(0, horizon - 80, width, height - horizon + 80));

                int count = 22;
                for (int i = 0; i < count; i++)
                {
                    double x = width * i / count + _random.NextDouble() * width * 0.025;
                    double w = width / count * (0.7 + _random.NextDouble() * 0.9);
                    double h = height * (0.07 + _random.NextDouble() * 0.22);
                    double top = horizon - h;
                    SolidColorBrush body = new SolidColorBrush(
                        Color.FromArgb((byte)220, (byte)(5 + _random.Next(8)), (byte)(8 + _random.Next(8)), (byte)(16 + _random.Next(14))));
                    body.Freeze();
                    dc.DrawRectangle(body, null, new Rect(x, top, w, h + 20));

                    int edgeKind = _random.Next(3);
                    Color edgeColor = edgeKind == 0
                        ? Color.FromRgb(252, 238, 10)
                        : (edgeKind == 1 ? Color.FromRgb(0, 230, 210) : Color.FromRgb(255, 42, 109));
                    Pen edge = new Pen(new SolidColorBrush(
                        Color.FromArgb((byte)(65 + _random.Next(45)), edgeColor.R, edgeColor.G, edgeColor.B)), 1);
                    edge.Freeze();
                    dc.DrawLine(edge, new Point(x, top), new Point(x, height));
                    Pen roof = new Pen(new SolidColorBrush(
                        Color.FromArgb((byte)(80 + _random.Next(80)), 252, 238, 10)), 1.2);
                    roof.Freeze();
                    dc.DrawLine(roof, new Point(x, top), new Point(x + w, top));

                    int windows = _random.Next(4, 12);
                    for (int j = 0; j < windows; j++)
                    {
                        Color win = j % 5 == 0
                            ? Color.FromRgb(255, 42, 109)
                            : (j % 3 == 0 ? Color.FromRgb(252, 238, 10) : Color.FromRgb(0, 230, 220));
                        SolidColorBrush wb = new SolidColorBrush(
                            Color.FromArgb((byte)(90 + _random.Next(100)), win.R, win.G, win.B));
                        wb.Freeze();
                        dc.DrawRectangle(wb, null, new Rect(
                            x + 5 + _random.NextDouble() * Math.Max(2, w - 12),
                            top + 8 + _random.NextDouble() * Math.Max(2, h - 16),
                            1.5, 3));
                    }
                }
            }
            group.Freeze();
            return group;
        }

        private void DrawGrid(DrawingContext context, double width, double height)
        {
            double horizon = height * 0.64;
            double bottom = height;
            Pen cyan = new Pen(new SolidColorBrush(Color.FromArgb(42, 0, 240, 220)), 1);
            Pen magenta = new Pen(new SolidColorBrush(Color.FromArgb(35, 255, 45, 122)), 1);
            cyan.Freeze();
            magenta.Freeze();
            for (int i = -8; i <= 8; i++)
            {
                double x = width * 0.5 + i * width * 0.13;
                context.DrawLine(i % 2 == 0 ? cyan : magenta,
                    new Point(width * 0.5, horizon), new Point(x, bottom));
            }
            for (int i = 1; i <= 10; i++)
            {
                double t = i / 10.0;
                double y = horizon + (bottom - horizon) * t * t;
                context.DrawLine(cyan, new Point(0, y), new Point(width, y));
            }
        }
    }
}
