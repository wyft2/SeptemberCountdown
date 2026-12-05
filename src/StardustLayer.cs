using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace SeptemberCountdown
{
    /// <summary>
    /// 倒计时周围的细微星尘与环绕微光。它不是固定渐变，
    /// 而是缓慢漂移、呼吸闪烁的小光点，用来打破纯渐变的单调。
    /// </summary>
    internal sealed class StardustLayer : FrameworkElement
    {
        private sealed class Dust
        {
            public double X;
            public double Y;
            public double Radius;
            public double Alpha;
            public double Phase;
            public double Speed;
            public double DriftX;
            public double DriftY;
            public Color Color;
        }

        private readonly Dust[] _dust = new Dust[80];
        private int _density = 34;
        private readonly Random _random = new Random();
        private DispatcherTimer _timer;
        private double _time;
        private Color _accent1;
        private Color _accent2;
        private bool _active;

        internal StardustLayer(Color accent1, Color accent2, int density = 34)
        {
            _accent1 = accent1;
            _accent2 = accent2;
            _density = Math.Max(8, Math.Min(80, density));
            IsHitTestVisible = false;
            SnapsToDevicePixels = false;
            Opacity = 0;

            Color[] palette = new Color[]
            {
                Color.FromRgb(255, 255, 255),
                Lighten(accent1, 0.55),
                Lighten(accent2, 0.6),
                Color.FromRgb(255, 236, 205)
            };
            for (int i = 0; i < _dust.Length; i++)
            {
                Dust item = new Dust();
                item.X = _random.NextDouble();
                item.Y = _random.NextDouble();
                item.Radius = 0.45 + _random.NextDouble() * 1.35;
                item.Alpha = 0.18 + _random.NextDouble() * 0.46;
                item.Phase = _random.NextDouble() * Math.PI * 2;
                item.Speed = 0.22 + _random.NextDouble() * 0.65;
                item.DriftX = (_random.NextDouble() - 0.5) * 0.008;
                item.DriftY = -0.004 - _random.NextDouble() * 0.008;
                item.Color = palette[_random.Next(palette.Length)];
                _dust[i] = item;
            }

            Loaded += delegate { if (_active) Start(); };
            Unloaded += delegate { Stop(); };
            IsVisibleChanged += delegate
            {
                if (IsVisible && _active)
                {
                    Start();
                }
                else
                {
                    Stop();
                }
            };
        }

        internal void SetColors(Color accent1, Color accent2)
        {
            _accent1 = accent1;
            _accent2 = accent2;
        }

        internal void SetDensity(int density)
        {
            _density = Math.Max(8, Math.Min(80, density));
            InvalidateVisual();
        }

        internal void SetActive(bool active)
        {
            _active = active;
            if (!active)
            {
                Stop();
                BeginAnimation(OpacityProperty, null);
                Opacity = 0;
                return;
            }
            if (IsLoaded && IsVisible)
            {
                Start();
            }
        }

        private void Start()
        {
            if (_timer != null)
            {
                return;
            }
            _timer = new DispatcherTimer(DispatcherPriority.Render);
            _timer.Interval = TimeSpan.FromMilliseconds(40);
            _timer.Tick += OnTick;
            _timer.Start();
            DoubleAnimation fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(900));
            fade.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            BeginAnimation(OpacityProperty, fade);
        }

        private void Stop()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer = null;
            }
        }

        private void OnTick(object sender, EventArgs e)
        {
            _time += 0.04;
            for (int i = 0; i < _density; i++)
            {
                Dust item = _dust[i];
                item.X += item.DriftX * 0.04;
                item.Y += item.DriftY * 0.04;
                if (item.Y < -0.05)
                {
                    item.Y = 1.05;
                    item.X = _random.NextDouble();
                }
                if (item.X < -0.05)
                {
                    item.X = 1.05;
                }
                else if (item.X > 1.05)
                {
                    item.X = -0.05;
                }
            }
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext context)
        {
            double width = ActualWidth;
            double height = ActualHeight;
            if (width < 20 || height < 20)
            {
                return;
            }

            for (int i = 0; i < _density; i++)
            {
                Dust item = _dust[i];
                double twinkle = 0.45 + 0.55 * Math.Sin(_time * item.Speed * 2.2 + item.Phase);
                byte alpha = (byte)Math.Max(0, Math.Min(255, item.Alpha * twinkle * 255));
                if (alpha < 6)
                {
                    continue;
                }
                SolidColorBrush brush = new SolidColorBrush(
                    Color.FromArgb(alpha, item.Color.R, item.Color.G, item.Color.B));
                brush.Freeze();
                Point point = new Point(item.X * width, item.Y * height);
                context.DrawEllipse(brush, null, point, item.Radius, item.Radius);
                if (item.Radius > 1.25)
                {
                    SolidColorBrush halo = new SolidColorBrush(
                        Color.FromArgb((byte)(alpha / 3), item.Color.R, item.Color.G, item.Color.B));
                    halo.Freeze();
                    context.DrawEllipse(halo, null, point, item.Radius * 3.2, item.Radius * 3.2);
                }
            }

            // 三颗沿椭圆缓慢环绕的微光，像星光从数字边缘掠过
            double cx = width * 0.5;
            double cy = height * 0.52;
            double rx = Math.Max(70, width * 0.32);
            double ry = Math.Max(24, height * 0.22);
            for (int i = 0; i < 3; i++)
            {
                double angle = _time * (0.16 + i * 0.012) + i * Math.PI * 2 / 3;
                double x = cx + Math.Cos(angle) * rx;
                double y = cy + Math.Sin(angle) * ry;
                Color color = i == 0 ? Lighten(_accent2, 0.55) : Lighten(_accent1, 0.65);
                byte alpha = (byte)(80 + 42 * Math.Sin(_time * 1.2 + i));
                SolidColorBrush glow = new SolidColorBrush(
                    Color.FromArgb((byte)(alpha / 4), color.R, color.G, color.B));
                glow.Freeze();
                SolidColorBrush core = new SolidColorBrush(
                    Color.FromArgb(Math.Min((byte)210, alpha), color.R, color.G, color.B));
                core.Freeze();
                context.DrawEllipse(glow, null, new Point(x, y), 8, 8);
                context.DrawEllipse(core, null, new Point(x, y), 1.35, 1.35);
            }
        }

        private static Color Lighten(Color color, double amount)
        {
            return Color.FromRgb(
                (byte)Math.Min(255, color.R + (255 - color.R) * amount),
                (byte)Math.Min(255, color.G + (255 - color.G) * amount),
                (byte)Math.Min(255, color.B + (255 - color.B) * amount));
        }
    }
}
