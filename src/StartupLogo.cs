using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace SeptemberCountdown
{
    internal sealed class StartupLogo : FrameworkElement
    {
        private readonly ImageSource _icon;
        private readonly Color _accent1;
        private readonly Color _accent2;
        private DispatcherTimer _timer;
        private DispatcherTimer _holdTimer;
        private double _progress;
        private bool _started;
        private bool _completed;
        private Point _lead;

        internal event EventHandler Completed;

        internal StartupLogo(ImageSource icon, Color accent1, Color accent2)
        {
            _icon = icon;
            _accent1 = accent1;
            _accent2 = accent2;
            IsHitTestVisible = false;
        }

        internal void Start()
        {
            if (_started)
            {
                return;
            }
            _started = true;
            _timer = new DispatcherTimer(DispatcherPriority.Render);
            _timer.Interval = TimeSpan.FromMilliseconds(16);
            _timer.Tick += OnTick;
            _timer.Start();
        }

        private void OnTick(object sender, EventArgs e)
        {
            _progress += 16.0 / 1250.0;
            if (_progress >= 1.0)
            {
                _progress = 1.0;
                _timer.Stop();
                InvalidateVisual();
                if (!_completed)
                {
                    _completed = true;
                    _holdTimer = new DispatcherTimer();
                    _holdTimer.Interval = TimeSpan.FromMilliseconds(240);
                    _holdTimer.Tick += delegate
                    {
                        _holdTimer.Stop();
                        EventHandler handler = Completed;
                        if (handler != null)
                        {
                            handler(this, EventArgs.Empty);
                        }
                    };
                    _holdTimer.Start();
                }
                return;
            }
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext context)
        {
            double width = ActualWidth;
            double height = ActualHeight;
            if (width < 60 || height < 60)
            {
                return;
            }

            double cx = width / 2.0;
            double cy = height / 2.0;
            double size = Math.Min(width, height) * 0.48;
            size = Math.Max(96, Math.Min(160, size));
            double p = Math.Max(0, Math.Min(1, _progress));

            // 柔和的背景光
            RadialGradientBrush halo = new RadialGradientBrush();
            halo.Center = new Point(0.5, 0.5);
            halo.GradientStops.Add(new GradientStop(
                Color.FromArgb(55, _accent1.R, _accent1.G, _accent1.B), 0.0));
            halo.GradientStops.Add(new GradientStop(
                Color.FromArgb(22, _accent2.R, _accent2.G, _accent2.B), 0.45));
            halo.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            halo.Freeze();
            context.DrawEllipse(halo, null, new Point(cx, cy), size * 1.15, size * 1.15);

            LinearGradientBrush strokeBrush = new LinearGradientBrush(
                _accent1, _accent2, new Point(0, 0), new Point(1, 1));
            strokeBrush.Freeze();
            Pen line = new Pen(strokeBrush, 2.0);
            Pen glow = new Pen(new SolidColorBrush(Color.FromArgb(45, _accent2.R,
                _accent2.G, _accent2.B)), 7);
            glow.Freeze();

            double outerEnd = 0.22;
            double ringEnd = 0.72;
            double starEnd = 1.0;
            double phase = p;
            Point lead = new Point(cx, cy);
            bool hasLead = false;

            // 外层圆角方框
            if (phase > 0)
            {
                List<Point> rect = RoundedRectangle(cx - size / 2, cy - size / 2,
                    size, size, size * 0.2);
                double amount = Math.Min(1, phase / outerEnd);
                List<Point> part = Partial(rect, amount);
                DrawPolyline(context, part, line, glow);
                if (amount < 1 && part.Count > 0)
                {
                    lead = part[part.Count - 1];
                    hasLead = true;
                }
            }

            // 圆环
            if (phase > outerEnd)
            {
                double amount = Math.Min(1, (phase - outerEnd) / (ringEnd - outerEnd));
                double radius = size * 0.32;
                int steps = Math.Max(2, (int)(120 * amount));
                List<Point> arc = new List<Point>();
                for (int i = 0; i <= steps; i++)
                {
                    double angle = -Math.PI / 2 + Math.PI * 2 * amount * i / steps;
                    arc.Add(new Point(cx + Math.Cos(angle) * radius,
                        cy + Math.Sin(angle) * radius));
                }
                DrawPolyline(context, arc, line, glow);
                if (amount < 1 && arc.Count > 0)
                {
                    lead = arc[arc.Count - 1];
                    hasLead = true;
                }
            }

            // 星芒
            if (phase > ringEnd)
            {
                double amount = Math.Min(1, (phase - ringEnd) / (starEnd - ringEnd));
                double radius = size * 0.22;
                List<Point> star = new List<Point>();
                for (int i = 0; i <= 8; i++)
                {
                    double angle = -Math.PI / 2 + i * Math.PI / 4;
                    double r = i % 2 == 0 ? radius : radius * 0.34;
                    star.Add(new Point(cx + Math.Cos(angle) * r,
                        cy + Math.Sin(angle) * r));
                }
                List<Point> part = Partial(star, amount);
                DrawPolyline(context, part, line, glow);
                if (amount < 1 && part.Count > 0)
                {
                    lead = part[part.Count - 1];
                    hasLead = true;
                }
            }

            // 最后淡入真实图标
            if (p > 0.86 && _icon != null)
            {
                double amount = Math.Min(1, (p - 0.86) / 0.14);
                double iconSize = size * 0.94;
                context.PushOpacity(amount);
                context.DrawImage(_icon, new Rect(cx - iconSize / 2, cy - iconSize / 2,
                    iconSize, iconSize));
                context.Pop();
            }

            if (hasLead)
            {
                RadialGradientBrush dot = new RadialGradientBrush();
                dot.Center = new Point(0.5, 0.5);
                dot.GradientStops.Add(new GradientStop(Color.FromArgb(235, 255, 255, 255), 0.0));
                dot.GradientStops.Add(new GradientStop(Color.FromArgb(95, _accent2.R,
                    _accent2.G, _accent2.B), 0.45));
                dot.GradientStops.Add(new GradientStop(Color.FromArgb(0, _accent2.R,
                    _accent2.G, _accent2.B), 1.0));
                dot.Freeze();
                context.DrawEllipse(dot, null, lead, 10, 10);
                SolidColorBrush core = new SolidColorBrush(Color.FromArgb(245, 255, 255, 255));
                core.Freeze();
                context.DrawEllipse(core, null, lead, 2.0, 2.0);
            }

            _lead = lead;
        }

        private static void DrawPolyline(DrawingContext context, List<Point> points,
            Pen line, Pen glow)
        {
            if (points == null || points.Count < 2)
            {
                return;
            }
            StreamGeometry geometry = new StreamGeometry();
            using (StreamGeometryContext ctx = geometry.Open())
            {
                ctx.BeginFigure(points[0], false, false);
                for (int i = 1; i < points.Count; i++)
                {
                    ctx.LineTo(points[i], true, false);
                }
            }
            geometry.Freeze();
            context.DrawGeometry(null, glow, geometry);
            context.DrawGeometry(null, line, geometry);
        }

        private static List<Point> Partial(List<Point> points, double amount)
        {
            List<Point> result = new List<Point>();
            if (points == null || points.Count == 0)
            {
                return result;
            }
            amount = Math.Max(0, Math.Min(1, amount));
            if (amount >= 1)
            {
                result.AddRange(points);
                return result;
            }
            int count = Math.Max(1, (int)((points.Count - 1) * amount));
            for (int i = 0; i <= count && i < points.Count; i++)
            {
                result.Add(points[i]);
            }
            return result;
        }

        private static List<Point> RoundedRectangle(double left, double top,
            double width, double height, double radius)
        {
            List<Point> points = new List<Point>();
            double right = left + width;
            double bottom = top + height;
            int steps = 10;
            AddLine(points, new Point(left + radius, top), new Point(right - radius, top), steps);
            AddArc(points, new Point(right - radius, top + radius), radius,
                -Math.PI / 2, 0, steps);
            AddLine(points, new Point(right, top + radius), new Point(right, bottom - radius), steps);
            AddArc(points, new Point(right - radius, bottom - radius), radius,
                0, Math.PI / 2, steps);
            AddLine(points, new Point(right - radius, bottom), new Point(left + radius, bottom), steps);
            AddArc(points, new Point(left + radius, bottom - radius), radius,
                Math.PI / 2, Math.PI, steps);
            AddLine(points, new Point(left, bottom - radius), new Point(left, top + radius), steps);
            AddArc(points, new Point(left + radius, top + radius), radius,
                Math.PI, Math.PI * 1.5, steps);
            points.Add(new Point(left + radius, top));
            return points;
        }

        private static void AddLine(List<Point> points, Point from, Point to, int steps)
        {
            for (int i = 0; i <= steps; i++)
            {
                double t = i / (double)steps;
                points.Add(new Point(from.X + (to.X - from.X) * t,
                    from.Y + (to.Y - from.Y) * t));
            }
        }

        private static void AddArc(List<Point> points, Point center, double radius,
            double start, double end, int steps)
        {
            for (int i = 1; i <= steps; i++)
            {
                double angle = start + (end - start) * i / steps;
                points.Add(new Point(center.X + Math.Cos(angle) * radius,
                    center.Y + Math.Sin(angle) * radius));
            }
        }
    }
}
