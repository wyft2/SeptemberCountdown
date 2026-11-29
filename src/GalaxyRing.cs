using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Threading.Tasks;

namespace SeptemberCountdown
{
    internal sealed class GalaxyRing : FrameworkElement
    {
        private const int TextureSize = 512;

        private sealed class ArmStar
        {
            public int Arm;
            public double T;
            public double Jitter;
            public double Radial;
            public double Size;
            public double Alpha;
            public double Phase;
            public double Speed;
            public double ColorShift;
            public bool Bright;
        }

        private sealed class Knot
        {
            public int Arm;
            public double T;
            public double Jitter;
            public double Radial;
            public double Size;
            public double Alpha;
        }

        private sealed class FieldStar
        {
            public double Angle;
            public double Radius;
            public double Size;
            public double Alpha;
            public double Phase;
            public double Speed;
        }

        private readonly Color[][] _palettes = new Color[][]
        {
            new Color[]
            {
                Color.FromRgb(255, 242, 250),
                Color.FromRgb(255, 122, 200),
                Color.FromRgb(179, 136, 255),
                Color.FromRgb(76, 111, 255),
                Color.FromRgb(30, 42, 120)
            },
            new Color[]
            {
                Color.FromRgb(239, 255, 255),
                Color.FromRgb(94, 234, 212),
                Color.FromRgb(96, 165, 250),
                Color.FromRgb(59, 130, 246),
                Color.FromRgb(23, 37, 84)
            },
            new Color[]
            {
                Color.FromRgb(255, 249, 236),
                Color.FromRgb(251, 113, 133),
                Color.FromRgb(251, 191, 36),
                Color.FromRgb(192, 132, 252),
                Color.FromRgb(76, 29, 149)
            },
            new Color[]
            {
                Color.FromRgb(240, 255, 244),
                Color.FromRgb(74, 222, 128),
                Color.FromRgb(34, 211, 238),
                Color.FromRgb(139, 92, 246),
                Color.FromRgb(46, 16, 101)
            }
        };

        private readonly Random _random = new Random();
        private readonly ArmStar[] _armStars = new ArmStar[560];
        private readonly Knot[] _knots = new Knot[24];
        private readonly FieldStar[] _fieldStars = new FieldStar[140];
        private volatile BitmapSource[] _textures;
        private DispatcherTimer _timer;
        private double _time;
        private double _spin;
        private double _textureFade;

        internal GalaxyRing()
        {
            IsHitTestVisible = false;

            for (int i = 0; i < _armStars.Length; i++)
            {
                ArmStar star = new ArmStar();
                star.Arm = i % 2;
                double seed = _random.NextDouble();
                star.T = seed * seed;
                star.Jitter = (_random.NextDouble() - 0.5) * 0.2;
                star.Radial = 0.96 + _random.NextDouble() * 0.08;
                star.Size = 0.4 + _random.NextDouble() * 2.1;
                star.Alpha = 0.22 + _random.NextDouble() * 0.72;
                star.Phase = _random.NextDouble() * Math.PI * 2;
                star.Speed = 0.3 + _random.NextDouble() * 1.5;
                star.ColorShift = (_random.NextDouble() - 0.5) * 0.14;
                star.Bright = _random.Next(100) < 8;
                _armStars[i] = star;
            }

            int knotsPerArm = _knots.Length / 2;
            for (int i = 0; i < _knots.Length; i++)
            {
                Knot knot = new Knot();
                knot.Arm = i % 2;
                int index = i / 2;
                knot.T = (index + 0.4) / knotsPerArm;
                knot.Jitter = (_random.NextDouble() - 0.5) * 0.06;
                knot.Radial = 0.99 + _random.NextDouble() * 0.02;
                knot.Size = 0.0045 + _random.NextDouble() * 0.006;
                knot.Alpha = 0.42 + _random.NextDouble() * 0.25;
                _knots[i] = knot;
            }

            for (int i = 0; i < _fieldStars.Length; i++)
            {
                FieldStar star = new FieldStar();
                star.Angle = _random.NextDouble() * Math.PI * 2;
                star.Radius = _random.NextDouble();
                star.Size = 0.3 + _random.NextDouble() * 1.25;
                star.Alpha = 0.1 + _random.NextDouble() * 0.45;
                star.Phase = _random.NextDouble() * Math.PI * 2;
                star.Speed = 0.2 + _random.NextDouble() * 1.1;
                _fieldStars[i] = star;
            }

            Task.Run(() =>
            {
                BitmapSource[] built = new BitmapSource[_palettes.Length];
                for (int i = 0; i < _palettes.Length; i++)
                {
                    built[i] = BuildTexture(_palettes[i]);
                }
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    _textures = built;
                    InvalidateVisual();
                }));
            });

            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private static BitmapSource BuildTexture(Color[] palette)
        {
            int size = TextureSize;
            int stride = size * 4;
            int[] pixels = new int[size * size];
            double half = size / 2.0;

            for (int y = 0; y < size; y++)
            {
                double ny = (y + 0.5) / half - 1.0;
                for (int x = 0; x < size; x++)
                {
                    double nx = (x + 0.5) / half - 1.0;
                    double radius = Math.Sqrt(nx * nx + ny * ny);
                    if (radius > 0.98)
                    {
                        continue;
                    }

                    double edge = 1.0 - SmoothStep(0.82, 0.98, radius);
                    if (edge <= 0.002)
                    {
                        continue;
                    }

                    double angle = Math.Atan2(ny, nx);
                    double phase = 2.0 * angle - 4.6 * Math.Log(radius + 0.07);
                    double arms = Math.Pow(0.5 + 0.5 * Math.Cos(phase), 2.1);
                    double noise = Fbm(nx * 5.0 + 3.1, ny * 5.0 - 6.7);
                    double core = Math.Exp(-Math.Pow(radius / 0.13, 2.0));
                    double density = (0.08 + 0.12 * noise +
                        arms * (0.72 + 0.28 * noise) + core * 0.9) * edge;
                    double dust = Math.Pow(0.5 + 0.5 * Math.Cos(phase + 0.95), 7.0) * edge;
                    density *= 1.0 - dust * 0.5;

                    int alpha = (int)(Math.Min(1.0, density) * 245.0);
                    if (alpha < 2)
                    {
                        continue;
                    }

                    double u = Math.Max(0, Math.Min(1, radius));
                    Color color;
                    if (u < 0.09)
                    {
                        color = palette[0];
                    }
                    else if (u < 0.3)
                    {
                        color = Lerp(palette[0], palette[1], (u - 0.09) / 0.21);
                    }
                    else if (u < 0.55)
                    {
                        color = Lerp(palette[1], palette[2], (u - 0.3) / 0.25);
                    }
                    else if (u < 0.8)
                    {
                        color = Lerp(palette[2], palette[3], (u - 0.55) / 0.25);
                    }
                    else
                    {
                        color = Lerp(palette[3], palette[4], (u - 0.8) / 0.22);
                    }

                    color = Lerp(color, palette[0], Math.Min(0.32, arms * 0.22 + core * 0.4));
                    double brightness = 0.82 + noise * 0.3;
                    color = Scale(color, brightness);

                    int a = alpha;
                    int r = color.R * a / 255;
                    int g = color.G * a / 255;
                    int b = color.B * a / 255;
                    pixels[y * size + x] = (a << 24) | (r << 16) | (g << 8) | b;
                }
            }

            BitmapSource bitmap = BitmapSource.Create(size, size, 96, 96,
                PixelFormats.Pbgra32, null, pixels, stride);
            bitmap.Freeze();
            return bitmap;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (_timer == null)
            {
                _timer = new DispatcherTimer(DispatcherPriority.Render);
                _timer.Interval = TimeSpan.FromMilliseconds(42);
                _timer.Tick += OnTick;
            }
            _timer.Start();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_timer != null)
            {
                _timer.Stop();
            }
        }

        private void OnTick(object sender, EventArgs e)
        {
            _time += 0.042;
            _spin += 0.042 * 0.075;
            if (_textures != null && _textureFade < 1.0)
            {
                _textureFade = Math.Min(1.0, _textureFade + 0.045);
            }
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext context)
        {
            double width = ActualWidth;
            double height = ActualHeight;
            if (width < 100 || height < 100 || _textures == null)
            {
                return;
            }

            context.PushOpacity(_textureFade);

            double unit = Math.Min(width, height);
            double cx = width / 2.0;
            double cy = height / 2.0;
            double outer = Math.Min(width * 0.48, Math.Max(760, unit * 0.78));
            double darkRadius = Math.Max(370, outer * 0.47);
            double inner = darkRadius * 0.99;
            const double ratio = 0.62;
            const double tilt = -20;
            double turns = 2.55 + Math.Sin(_time * 0.06) * 0.12;
            Color[] palette = CurrentPalette();

            context.PushTransform(new RotateTransform(tilt, cx, cy));

            DrawBackgroundShade(context, cx, cy, outer);
            DrawCoreGlow(context, cx, cy, inner, ratio, palette);

            double drawSize = outer * 2.4;
            Rect rect = new Rect(cx - drawSize / 2, cy - drawSize * ratio / 2,
                drawSize, drawSize * ratio);
            int index = (int)(_time / 16.0) % _textures.Length;
            int next = (index + 1) % _textures.Length;
            double phase = _time / 16.0 - Math.Floor(_time / 16.0);
            double blend = phase > 0.78 ? SmoothStep(0.78, 1.0, phase) : 0;

            context.PushTransform(new RotateTransform(_spin * 180.0 / Math.PI, cx, cy));
            if (blend > 0.001)
            {
                context.PushOpacity(1.0 - blend);
                context.DrawImage(_textures[index], rect);
                context.Pop();
                context.PushOpacity(blend);
                context.DrawImage(_textures[next], rect);
                context.Pop();
            }
            else
            {
                context.DrawImage(_textures[index], rect);
            }
            context.Pop();

            DrawCenterShade(context, cx, cy, darkRadius, ratio, palette);

            for (int i = 0; i < _fieldStars.Length; i++)
            {
                FieldStar star = _fieldStars[i];
                double angle = star.Angle + _spin * 0.65;
                double radius = inner + (outer - inner) * star.Radius;
                double x = cx + Math.Cos(angle) * radius;
                double y = cy + Math.Sin(angle) * radius * ratio;
                double twinkle = 0.5 + 0.5 * (0.5 + 0.5 * Math.Sin(_time * star.Speed + star.Phase));
                byte alpha = (byte)Math.Max(0, Math.Min(255, star.Alpha * twinkle * 255));
                Color color = ArmColor(star.Radius, palette);
                SolidColorBrush brush = new SolidColorBrush(WithAlpha(color, alpha));
                brush.Freeze();
                context.DrawEllipse(brush, null, new Point(x, y), star.Size, star.Size);
            }

            for (int i = 0; i < _armStars.Length; i++)
            {
                ArmStar star = _armStars[i];
                double x, y;
                ArmPoint(star.Arm, star.T, star.Jitter, star.Radial,
                    _spin, turns, inner, outer, ratio, out x, out y);
                double twinkle = 0.55 + 0.45 * (0.5 + 0.5 * Math.Sin(_time * star.Speed + star.Phase));
                double armFactor = star.Arm == 0 ? 1.0 : 0.8;
                byte alpha = (byte)Math.Max(0, Math.Min(255,
                    star.Alpha * twinkle * armFactor * 255));
                Color color = ArmColor(star.T + star.ColorShift, palette);
                if (star.Bright)
                {
                    color = Lerp(color, palette[0], 0.45);
                }
                SolidColorBrush brush = new SolidColorBrush(WithAlpha(color, alpha));
                brush.Freeze();
                if (star.Bright)
                {
                    SolidColorBrush glow = new SolidColorBrush(WithAlpha(color, (byte)(alpha / 3)));
                    glow.Freeze();
                    context.DrawEllipse(glow, null, new Point(cx + x, cy + y),
                        star.Size * 4.2, star.Size * 4.2);
                }
                context.DrawEllipse(brush, null, new Point(cx + x, cy + y), star.Size, star.Size);
            }

            for (int i = 0; i < _knots.Length; i++)
            {
                Knot knot = _knots[i];
                double x, y;
                ArmPoint(knot.Arm, knot.T, knot.Jitter, knot.Radial,
                    _spin, turns, inner, outer, ratio, out x, out y);
                double size = width * knot.Size;
                Color color = Lerp(palette[0], palette[1], 0.35);
                RadialGradientBrush brush = new RadialGradientBrush();
                brush.Center = new Point(0.5, 0.5);
                brush.GradientStops.Add(new GradientStop(
                    WithAlpha(color, (byte)(knot.Alpha * 255)), 0.0));
                brush.GradientStops.Add(new GradientStop(
                    WithAlpha(palette[1], (byte)(knot.Alpha * 60)), 0.55));
                brush.GradientStops.Add(new GradientStop(WithAlpha(color, 0), 1.0));
                brush.Freeze();
                context.DrawEllipse(brush, null, new Point(cx + x, cy + y), size, size);
                SolidColorBrush core = new SolidColorBrush(
                    WithAlpha(palette[0], (byte)(knot.Alpha * 220)));
                core.Freeze();
                context.DrawEllipse(core, null, new Point(cx + x, cy + y),
                    size * 0.25, size * 0.25);
            }

            context.Pop();
            context.Pop();
        }

        private static void DrawBackgroundShade(DrawingContext context, double cx, double cy,
            double outer)
        {
            double radius = outer * 1.2;
            RadialGradientBrush shade = new RadialGradientBrush();
            shade.Center = new Point(0.5, 0.5);
            shade.GradientOrigin = new Point(0.5, 0.5);
            shade.RadiusX = 0.5;
            shade.RadiusY = 0.5;
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(86, 2, 3, 10), 0.0));
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(56, 2, 3, 10), 0.48));
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(16, 2, 3, 10), 0.78));
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(0, 2, 3, 10), 1.0));
            shade.Freeze();
            context.DrawEllipse(shade, null, new Point(cx, cy), radius, radius * 0.78);
        }

        private static void DrawCenterShade(DrawingContext context, double cx, double cy,
            double darkRadius, double ratio, Color[] palette)
        {
            RadialGradientBrush shade = new RadialGradientBrush();
            shade.Center = new Point(0.5, 0.5);
            shade.GradientOrigin = new Point(0.5, 0.5);
            shade.RadiusX = 0.5;
            shade.RadiusY = 0.5;
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(178, 3, 4, 12), 0.0));
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(166, 3, 4, 12), 0.48));
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(112, 3, 4, 12), 0.72));
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(34, 3, 4, 12), 0.84));
            shade.GradientStops.Add(new GradientStop(WithAlpha(palette[1], 8), 0.9));
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(0, 3, 4, 12), 0.96));
            shade.Freeze();
            context.DrawEllipse(shade, null, new Point(cx, cy),
                darkRadius, darkRadius * ratio);
        }

        private static void DrawCenterGlow(DrawingContext context, double cx, double cy,
            double darkRadius, double ratio, Color[] palette)
        {
            RadialGradientBrush glow = new RadialGradientBrush();
            glow.Center = new Point(0.5, 0.5);
            glow.GradientOrigin = new Point(0.5, 0.5);
            glow.RadiusX = 0.5;
            glow.RadiusY = 0.5;
            glow.GradientStops.Add(new GradientStop(WithAlpha(palette[0], 22), 0.0));
            glow.GradientStops.Add(new GradientStop(WithAlpha(palette[1], 14), 0.34));
            glow.GradientStops.Add(new GradientStop(WithAlpha(palette[2], 4), 0.6));
            glow.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 0.82));
            glow.Freeze();
            context.DrawEllipse(glow, null, new Point(cx, cy),
                darkRadius * 0.9, darkRadius * 0.9 * ratio);
        }
        private static void DrawCoreGlow(DrawingContext context, double cx, double cy,
            double inner, double ratio, Color[] palette)
        {
            RadialGradientBrush halo = new RadialGradientBrush();
            halo.Center = new Point(0.5, 0.5);
            halo.GradientOrigin = new Point(0.5, 0.48);
            halo.RadiusX = 0.5;
            halo.RadiusY = 0.5;
            halo.GradientStops.Add(new GradientStop(WithAlpha(palette[0], 12), 0.0));
            halo.GradientStops.Add(new GradientStop(WithAlpha(palette[1], 8), 0.22));
            halo.GradientStops.Add(new GradientStop(WithAlpha(palette[2], 3), 0.48));
            halo.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 0.7));
            halo.Freeze();
            context.DrawEllipse(halo, null, new Point(cx, cy),
                inner * 1.25, inner * 1.25 * ratio);
        }

        private static void ArmPoint(int arm, double t, double jitter, double radial,
            double spin, double turns, double inner, double outer, double ratio,
            out double x, out double y)
        {
            double radius = (inner + (outer - inner) * t) * radial;
            double angle = arm * Math.PI + t * turns * Math.PI * 2 + jitter + spin;
            x = Math.Cos(angle) * radius;
            y = Math.Sin(angle) * radius * ratio;
        }

        private Color[] CurrentPalette()
        {
            double t = _time / 16.0;
            int index = (int)Math.Floor(t) % _palettes.Length;
            int next = (index + 1) % _palettes.Length;
            double phase = t - Math.Floor(t);
            double blend = phase > 0.78 ? SmoothStep(0.78, 1.0, phase) : 0;
            Color[] result = new Color[5];
            for (int i = 0; i < 5; i++)
            {
                result[i] = Lerp(_palettes[index][i], _palettes[next][i], blend);
            }
            return result;
        }

        private static Color ArmColor(double t, Color[] palette)
        {
            double u = Math.Max(0, Math.Min(1, t));
            if (u < 0.12)
            {
                return Lerp(palette[1], palette[0], 1.0 - u / 0.12);
            }
            if (u < 0.42)
            {
                return Lerp(palette[1], palette[2], (u - 0.12) / 0.3);
            }
            if (u < 0.72)
            {
                return Lerp(palette[2], palette[3], (u - 0.42) / 0.3);
            }
            return Lerp(palette[3], palette[4], (u - 0.72) / 0.28);
        }

        private static double Fbm(double x, double y)
        {
            return 0.55 * ValueNoise(x, y) +
                0.3 * ValueNoise(x * 2.03 + 4.1, y * 2.03 - 2.7) +
                0.15 * ValueNoise(x * 4.07 - 8.3, y * 4.07 + 5.9);
        }

        private static double ValueNoise(double x, double y)
        {
            int xi = (int)Math.Floor(x);
            int yi = (int)Math.Floor(y);
            double xf = x - xi;
            double yf = y - yi;
            double u = xf * xf * (3 - 2 * xf);
            double v = yf * yf * (3 - 2 * yf);
            double a = Hash(xi, yi);
            double b = Hash(xi + 1, yi);
            double c = Hash(xi, yi + 1);
            double d = Hash(xi + 1, yi + 1);
            return (a + (b - a) * u) + ((c + (d - c) * u) - (a + (b - a) * u)) * v;
        }

        private static double Hash(int x, int y)
        {
            unchecked
            {
                int n = x * 374761393 + y * 668265263;
                n = (n ^ (n >> 13)) * 1274126177;
                return ((n ^ (n >> 16)) & 0x7fffffff) / 2147483647.0;
            }
        }

        private static double SmoothStep(double edge0, double edge1, double x)
        {
            double t = Math.Max(0, Math.Min(1, (x - edge0) / (edge1 - edge0)));
            return t * t * (3 - 2 * t);
        }

        private static Color Scale(Color color, double factor)
        {
            return Color.FromRgb(
                (byte)Math.Min(255, color.R * factor),
                (byte)Math.Min(255, color.G * factor),
                (byte)Math.Min(255, color.B * factor));
        }

        private static Color Lerp(Color a, Color b, double amount)
        {
            if (amount <= 0) return a;
            if (amount >= 1) return b;
            return Color.FromRgb(
                (byte)(a.R + (b.R - a.R) * amount),
                (byte)(a.G + (b.G - a.G) * amount),
                (byte)(a.B + (b.B - a.B) * amount));
        }

        private static Color WithAlpha(Color color, byte alpha)
        {
            return Color.FromArgb(alpha, color.R, color.G, color.B);
        }
    }
}
