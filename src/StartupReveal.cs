using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace SeptemberCountdown
{
    internal sealed class StartupReveal : FrameworkElement
    {
        private readonly Color _accent1;
        private readonly Color _accent2;
        private DispatcherTimer _timer;
        private double _progress;
        private bool _started;
        private bool _completed;

        internal event EventHandler Completed;

        internal StartupReveal(Color accent1, Color accent2)
        {
            _accent1 = accent1;
            _accent2 = accent2;
            IsHitTestVisible = false;
            SnapsToDevicePixels = false;
        }

        internal void Start()
        {
            if (_started)
            {
                return;
            }
            _started = true;
            if (_timer == null)
            {
                _timer = new DispatcherTimer(DispatcherPriority.Render);
                _timer.Interval = TimeSpan.FromMilliseconds(16);
                _timer.Tick += OnTick;
            }
            _timer.Start();
        }

        private void OnTick(object sender, EventArgs e)
        {
            _progress += 16.0 / 1150.0;
            if (_progress >= 1.0)
            {
                _progress = 1.0;
                if (_timer != null)
                {
                    _timer.Stop();
                }
                InvalidateVisual();
                if (!_completed)
                {
                    _completed = true;
                    EventHandler handler = Completed;
                    if (handler != null)
                    {
                        handler(this, EventArgs.Empty);
                    }
                }
                return;
            }
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext context)
        {
            double width = ActualWidth;
            double height = ActualHeight;
            if (width < 80 || height < 80)
            {
                return;
            }

            double inset = 13;
            double radius = 22;
            List<Point> points = BuildRoundedRectangle(width, height, inset, radius);
            double total = 0;
            double[] lengths = new double[points.Count];
            for (int i = 1; i < points.Count; i++)
            {
                double dx = points[i].X - points[i - 1].X;
                double dy = points[i].Y - points[i - 1].Y;
                lengths[i] = Math.Sqrt(dx * dx + dy * dy);
                total += lengths[i];
            }

            double target = total * _progress;
            StreamGeometry geometry = new StreamGeometry();
            Point last = points[0];
            using (StreamGeometryContext ctx = geometry.Open())
            {
                ctx.BeginFigure(points[0], false, false);
                double walked = 0;
                for (int i = 1; i < points.Count; i++)
                {
                    double next = walked + lengths[i];
                    if (next <= target)
                    {
                        ctx.LineTo(points[i], true, false);
                        walked = next;
                        last = points[i];
                    }
                    else
                    {
                        double remain = target - walked;
                        if (lengths[i] > 0.001 && remain > 0)
                        {
                            double fraction = remain / lengths[i];
                            Point partial = new Point(
                                points[i - 1].X + (points[i].X - points[i - 1].X) * fraction,
                                points[i - 1].Y + (points[i].Y - points[i - 1].Y) * fraction);
                            ctx.LineTo(partial, true, false);
                            last = partial;
                        }
                        break;
                    }
                }
            }
            geometry.Freeze();

            LinearGradientBrush strokeBrush = new LinearGradientBrush(
                _accent1, _accent2, new Point(0, 0), new Point(1, 1));
            strokeBrush.Freeze();
            Pen glow = new Pen(new SolidColorBrush(Color.FromArgb(34, _accent2.R, _accent2.G, _accent2.B)), 6);
            glow.Freeze();
            Pen line = new Pen(strokeBrush, 1.5);
            line.Freeze();
            context.DrawGeometry(null, glow, geometry);
            context.DrawGeometry(null, line, geometry);

            if (_progress < 1.0)
            {
                RadialGradientBrush dot = new RadialGradientBrush();
                dot.Center = new Point(0.5, 0.5);
                dot.GradientStops.Add(new GradientStop(Color.FromArgb(240, 255, 255, 255), 0));
                dot.GradientStops.Add(new GradientStop(Color.FromArgb(90, _accent2.R, _accent2.G, _accent2.B), 0.45));
                dot.GradientStops.Add(new GradientStop(Color.FromArgb(0, _accent2.R, _accent2.G, _accent2.B), 1));
                dot.Freeze();
                context.DrawEllipse(dot, null, last, 11, 11);
                SolidColorBrush center = new SolidColorBrush(Color.FromArgb(245, 255, 255, 255));
                center.Freeze();
                context.DrawEllipse(center, null, last, 2.2, 2.2);
            }
        }

        private static List<Point> BuildRoundedRectangle(double width, double height,
            double inset, double radius)
        {
            List<Point> points = new List<Point>();
            double left = inset;
            double top = inset;
            double right = width - inset;
            double bottom = height - inset;
            radius = Math.Min(radius, Math.Min((right - left) / 2, (bottom - top) / 2));
            int arcSteps = 8;

            AddLine(points, new Point(left + radius, top), new Point(right - radius, top), 8);
            AddArc(points, new Point(right - radius, top + radius), radius,
                -Math.PI / 2, 0, arcSteps);
            AddLine(points, new Point(right, top + radius), new Point(right, bottom - radius), 8);
            AddArc(points, new Point(right - radius, bottom - radius), radius,
                0, Math.PI / 2, arcSteps);
            AddLine(points, new Point(right - radius, bottom), new Point(left + radius, bottom), 8);
            AddArc(points, new Point(left + radius, bottom - radius), radius,
                Math.PI / 2, Math.PI, arcSteps);
            AddLine(points, new Point(left, bottom - radius), new Point(left, top + radius), 8);
            AddArc(points, new Point(left + radius, top + radius), radius,
                Math.PI, Math.PI * 1.5, arcSteps);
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
