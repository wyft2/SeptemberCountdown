using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace SeptemberCountdown
{
    /// <summary>
    /// 设置窗口的星空背景：深空渐变、星云光晕、呼吸星点。
    /// 只负责画面，不参与命中测试。
    /// </summary>
    internal sealed class SettingsBackdrop : FrameworkElement
    {
        private sealed class Star
        {
            public double X;
            public double Y;
            public double Radius;
            public double Alpha;
            public double Phase;
            public double Speed;
            public Color Color;
            public bool Cross;
        }

        private readonly Random _random = new Random();
        private readonly Star[] _stars = new Star[220];
        private readonly LinearGradientBrush _background;
        private readonly RadialGradientBrush _cloudA;
        private readonly RadialGradientBrush _cloudB;
        private readonly RadialGradientBrush _cloudC;
        private readonly LinearGradientBrush _milkyWay;
        private DispatcherTimer _timer;
        private double _time;

        internal SettingsBackdrop()
        {
            IsHitTestVisible = false;
            SnapsToDevicePixels = false;

            _background = new LinearGradientBrush();
            _background.StartPoint = new Point(0, 0);
            _background.EndPoint = new Point(1, 1);
            _background.GradientStops.Add(new GradientStop(Color.FromRgb(4, 7, 18), 0));
            _background.GradientStops.Add(new GradientStop(Color.FromRgb(10, 12, 31), 0.42));
            _background.GradientStops.Add(new GradientStop(Color.FromRgb(8, 8, 23), 0.72));
            _background.GradientStops.Add(new GradientStop(Color.FromRgb(2, 4, 12), 1));
            _background.Freeze();

            _cloudA = CreateCloud(Color.FromRgb(108, 76, 220), 82);
            _cloudB = CreateCloud(Color.FromRgb(35, 180, 220), 60);
            _cloudC = CreateCloud(Color.FromRgb(202, 74, 160), 48);

            _milkyWay = new LinearGradientBrush();
            _milkyWay.StartPoint = new Point(0, 0);
            _milkyWay.EndPoint = new Point(0, 1);
            _milkyWay.GradientStops.Add(new GradientStop(Color.FromArgb(0, 255, 255, 255), 0));
            _milkyWay.GradientStops.Add(new GradientStop(Color.FromArgb(22, 159, 180, 255), 0.34));
            _milkyWay.GradientStops.Add(new GradientStop(Color.FromArgb(36, 255, 255, 255), 0.5));
            _milkyWay.GradientStops.Add(new GradientStop(Color.FromArgb(18, 220, 160, 255), 0.68));
            _milkyWay.GradientStops.Add(new GradientStop(Color.FromArgb(0, 255, 255, 255), 1));
            _milkyWay.Freeze();

            Color[] colors = new Color[]
            {
                Color.FromRgb(255, 255, 255),
                Color.FromRgb(207, 226, 255),
                Color.FromRgb(196, 181, 253),
                Color.FromRgb(165, 243, 252),
                Color.FromRgb(255, 228, 196)
            };
            for (int i = 0; i < _stars.Length; i++)
            {
                Star star = new Star();
                star.X = _random.NextDouble();
                star.Y = _random.NextDouble();
                star.Radius = 0.35 + _random.NextDouble() * 1.35;
                star.Alpha = 0.28 + _random.NextDouble() * 0.72;
                star.Phase = _random.NextDouble() * Math.PI * 2;
                star.Speed = 0.25 + _random.NextDouble() * 1.45;
                star.Color = colors[_random.Next(colors.Length)];
                star.Cross = _random.NextDouble() > 0.9;
                _stars[i] = star;
            }

            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private static RadialGradientBrush CreateCloud(Color color, byte alpha)
        {
            RadialGradientBrush brush = new RadialGradientBrush();
            brush.Center = new Point(0.5, 0.5);
            brush.GradientOrigin = new Point(0.45, 0.42);
            brush.RadiusX = 0.5;
            brush.RadiusY = 0.5;
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(alpha, color.R, color.G, color.B), 0));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb((byte)(alpha * 0.45), color.R, color.G, color.B), 0.48));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb((byte)(alpha * 0.12), color.R, color.G, color.B), 0.74));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(0, color.R, color.G, color.B), 1));
            brush.Freeze();
            return brush;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (_timer != null)
            {
                return;
            }
            _timer = new DispatcherTimer(DispatcherPriority.Render);
            _timer.Interval = TimeSpan.FromMilliseconds(40);
            _timer.Tick += delegate
            {
                _time += 0.04;
                InvalidateVisual();
            };
            _timer.Start();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer = null;
            }
        }

        protected override void OnRender(DrawingContext context)
        {
            double width = ActualWidth;
            double height = ActualHeight;
            if (width < 2 || height < 2)
            {
                return;
            }

            context.DrawRectangle(_background, null, new Rect(0, 0, width, height));

            context.PushClip(new RectangleGeometry(new Rect(0, 0, width, height)));
            context.PushTransform(new RotateTransform(-18, width * 0.5, height * 0.5));
            context.DrawRectangle(_milkyWay, null, new Rect(-width * 0.3, height * 0.3,
                width * 1.6, height * 0.38));
            context.Pop();
            context.Pop();

            context.DrawEllipse(_cloudA, null, new Point(width * 0.18, height * 0.22),
                width * 0.52, height * 0.48);
            context.DrawEllipse(_cloudB, null, new Point(width * 0.86, height * 0.34),
                width * 0.46, height * 0.5);
            context.DrawEllipse(_cloudC, null, new Point(width * 0.62, height * 0.92),
                width * 0.55, height * 0.4);

            for (int i = 0; i < _stars.Length; i++)
            {
                Star star = _stars[i];
                double twinkle = 0.52 + 0.48 * Math.Sin(_time * star.Speed * 1.7 + star.Phase);
                byte alpha = (byte)Math.Max(0, Math.Min(255, star.Alpha * twinkle * 255));
                if (alpha < 8)
                {
                    continue;
                }
                Point point = new Point(star.X * width, star.Y * height);
                SolidColorBrush brush = new SolidColorBrush(
                    Color.FromArgb(alpha, star.Color.R, star.Color.G, star.Color.B));
                brush.Freeze();
                if (star.Cross)
                {
                    Pen pen = new Pen(brush, 0.9);
                    pen.Freeze();
                    double size = star.Radius * 3.4;
                    context.DrawLine(pen, new Point(point.X - size, point.Y),
                        new Point(point.X + size, point.Y));
                    context.DrawLine(pen, new Point(point.X, point.Y - size),
                        new Point(point.X, point.Y + size));
                }
                context.DrawEllipse(brush, null, point, star.Radius, star.Radius);
            }
        }
    }
}
