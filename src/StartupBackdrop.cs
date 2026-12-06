using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace SeptemberCountdown
{
    /// <summary>
    /// 启动进度界面的赛博朋克 2077 配色背景：深空紫黑、黄色斜切、青色/洋红霓虹与透视网格。
    /// </summary>
    internal sealed class StartupBackdrop : FrameworkElement
    {
        private readonly LinearGradientBrush _background;
        private readonly LinearGradientBrush _gridBrush;
        private DispatcherTimer _timer;
        private double _time;

        internal StartupBackdrop()
        {
            IsHitTestVisible = false;
            SnapsToDevicePixels = false;

            _background = new LinearGradientBrush();
            _background.StartPoint = new Point(0, 0);
            _background.EndPoint = new Point(1, 1);
            _background.GradientStops.Add(new GradientStop(Color.FromRgb(4, 5, 11), 0));
            _background.GradientStops.Add(new GradientStop(Color.FromRgb(17, 7, 27), 0.44));
            _background.GradientStops.Add(new GradientStop(Color.FromRgb(5, 16, 23), 0.74));
            _background.GradientStops.Add(new GradientStop(Color.FromRgb(2, 3, 9), 1));
            _background.Freeze();

            _gridBrush = new LinearGradientBrush();
            _gridBrush.StartPoint = new Point(0, 0);
            _gridBrush.EndPoint = new Point(0, 1);
            _gridBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 240, 255), 0));
            _gridBrush.GradientStops.Add(new GradientStop(Color.FromArgb(75, 0, 240, 255), 0.5));
            _gridBrush.GradientStops.Add(new GradientStop(Color.FromArgb(5, 255, 42, 109), 1));
            _gridBrush.Freeze();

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
            if (width < 20 || height < 20)
            {
                return;
            }

            context.DrawRectangle(_background, null, new Rect(0, 0, width, height));

            // 2077 风格的黄色斜切块
            StreamGeometry yellow = new StreamGeometry();
            using (StreamGeometryContext g = yellow.Open())
            {
                g.BeginFigure(new Point(0, 0), true, true);
                g.LineTo(new Point(width * 0.43, 0), true, false);
                g.LineTo(new Point(width * 0.18, height * 0.52), true, false);
                g.LineTo(new Point(0, height * 0.62), true, false);
            }
            yellow.Freeze();
            LinearGradientBrush yellowBrush = new LinearGradientBrush();
            yellowBrush.StartPoint = new Point(0, 0);
            yellowBrush.EndPoint = new Point(1, 1);
            yellowBrush.GradientStops.Add(new GradientStop(Color.FromArgb(145, 252, 238, 10), 0));
            yellowBrush.GradientStops.Add(new GradientStop(Color.FromArgb(18, 252, 238, 10), 0.72));
            yellowBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 252, 238, 10), 1));
            yellowBrush.Freeze();
            context.DrawGeometry(yellowBrush, null, yellow);

            Pen yellowLine = new Pen(new SolidColorBrush(Color.FromArgb(200, 252, 238, 10)), 2);
            Pen cyanLine = new Pen(new SolidColorBrush(Color.FromArgb(180, 0, 240, 255)), 1.2);
            Pen magentaLine = new Pen(new SolidColorBrush(Color.FromArgb(180, 255, 42, 109)), 1.2);
            yellowLine.Freeze();
            cyanLine.Freeze();
            magentaLine.Freeze();
            context.DrawLine(yellowLine, new Point(0, height * 0.16), new Point(width * 0.52, height * 0.16));
            context.DrawLine(cyanLine, new Point(0, height * 0.18), new Point(width * 0.38, height * 0.18));
            context.DrawLine(magentaLine, new Point(width * 0.62, height * 0.82),
                new Point(width, height * 0.82));

            // 透视网格
            double horizon = height * 0.7;
            context.DrawRectangle(_gridBrush, null, new Rect(0, horizon, width, height - horizon));
            for (int i = -7; i <= 7; i++)
            {
                double x = width * 0.5 + i * width * 0.12;
                context.DrawLine(i % 2 == 0 ? cyanLine : magentaLine,
                    new Point(width * 0.5, horizon), new Point(x, height));
            }
            for (int i = 1; i <= 8; i++)
            {
                double t = i / 8.0;
                double y = horizon + (height - horizon) * t * t;
                context.DrawLine(cyanLine, new Point(0, y), new Point(width, y));
            }

            // 霓虹光带与扫描线
            double sweep = (_time * 60) % (height + 220) - 220;
            LinearGradientBrush sweepBrush = new LinearGradientBrush();
            sweepBrush.StartPoint = new Point(0, 0);
            sweepBrush.EndPoint = new Point(0, 1);
            sweepBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 240, 255), 0));
            sweepBrush.GradientStops.Add(new GradientStop(Color.FromArgb(32, 0, 240, 255), 0.5));
            sweepBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 240, 255), 1));
            sweepBrush.Freeze();
            context.DrawRectangle(sweepBrush, null, new Rect(0, sweep, width, 180));

            Pen scan = new Pen(new SolidColorBrush(Color.FromArgb(20, 150, 255, 240)), 1);
            scan.Freeze();
            for (double y = 0; y < height; y += 4)
            {
                context.DrawLine(scan, new Point(0, y), new Point(width, y));
            }
        }
    }
}
