using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace SeptemberCountdown
{
    /// <summary>
    /// 赛博风格全屏待机：夜城、绿色代码雨、霓虹 HUD、数字故障；
    /// 进入时先播放扫描/故障启动动画。
    /// </summary>
    internal sealed class CyberWindow : Window
    {
        private readonly AppSettings _settings;
        private readonly Point _ownerCenterScreen;
        private readonly int _density;
        private readonly bool _scanlines;
        private readonly TranslateTransform _contentShift = new TranslateTransform();
        private readonly ScaleTransform _contentScale = new ScaleTransform(0.96, 0.96);
        private readonly Random _random = new Random();
        private readonly CultureInfo _culture = CultureInfo.InvariantCulture;
        private CyberBackdrop _backdrop;
        private Grid _content;
        private TextBlock _nameText;
        private TextBlock _daysText;
        private TextBlock _daysCyan;
        private TextBlock _daysMagenta;
        private TextBlock _daysUnitText;
        private TextBlock _timeText;
        private TextBlock _targetText;
        private TextBlock _statusText;
        private TextBlock _progressText;
        private Border _progressFill;
        private TextBlock _clockTime;
        private TextBlock _clockDate;
        private Grid _intro;
        private Canvas _glitchCanvas;
        private Rectangle _scanBar;
        private TextBlock _bootText;
        private Border _introProgressFill;
        private TextBlock _introPercent;
        private TextBlock _introStatus;
        private readonly System.Collections.Generic.List<Border> _glitchBars =
            new System.Collections.Generic.List<Border>();
        private DispatcherTimer _timer;
        private DispatcherTimer _glitchTimer;
        private DispatcherTimer _introTimer;
        private double _introElapsed;
        private bool _introRevealed;
        private bool _closed;

        internal CyberWindow(AppSettings settings, Window owner, Point ownerCenterScreen,
            int density, bool scanlines)
        {
            _settings = settings;
            _ownerCenterScreen = ownerCenterScreen;
            _density = density;
            _scanlines = scanlines;

            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = false;
            Background = Brushes.Black;
            ShowInTaskbar = false;
            Topmost = true;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Owner = owner;

            PlaceOnOwnerScreen(owner);
            BuildInterface();

            Opacity = 0;
            Loaded += OnLoaded;
            Closed += OnClosed;
            PreviewMouseDown += OnPreviewMouseDown;
            PreviewKeyDown += OnPreviewKeyDown;
        }

        private void PlaceOnOwnerScreen(Window owner)
        {
            Forms.Screen screen = Forms.Screen.FromPoint(
                new System.Drawing.Point((int)_ownerCenterScreen.X, (int)_ownerCenterScreen.Y));
            double scaleX = 1;
            double scaleY = 1;
            PresentationSource source = PresentationSource.FromVisual(owner);
            if (source != null && source.CompositionTarget != null)
            {
                Matrix transform = source.CompositionTarget.TransformToDevice;
                scaleX = transform.M11 <= 0 ? 1 : transform.M11;
                scaleY = transform.M22 <= 0 ? 1 : transform.M22;
            }
            Left = screen.Bounds.Left / scaleX;
            Top = screen.Bounds.Top / scaleY;
            Width = screen.Bounds.Width / scaleX;
            Height = screen.Bounds.Height / scaleY;
        }

        private void BuildInterface()
        {
            Grid root = new Grid();
            root.Background = Brushes.Black;

            _backdrop = new CyberBackdrop(_density, _scanlines);
            _backdrop.Opacity = 0;
            root.Children.Add(_backdrop);

            Border frame = new Border();
            frame.Margin = new Thickness(24);
            frame.BorderThickness = new Thickness(1);
            frame.BorderBrush = new SolidColorBrush(Color.FromArgb(60, 0, 225, 255));
            frame.IsHitTestVisible = false;
            root.Children.Add(frame);

            // 左上角 HUD
            StackPanel topLeft = new StackPanel();
            topLeft.Margin = new Thickness(52, 44, 0, 0);
            topLeft.HorizontalAlignment = HorizontalAlignment.Left;
            topLeft.VerticalAlignment = VerticalAlignment.Top;
            topLeft.IsHitTestVisible = false;
            topLeft.Children.Add(CreateText("NIGHT CITY // IDLE PROTOCOL", 10,
                FontWeights.Bold, Color.FromRgb(64, 255, 160), 10, 0));
            topLeft.Children.Add(CreateText("NET.2077 / SECURE CHANNEL", 8,
                FontWeights.Normal, Color.FromRgb(0, 210, 230), 0, 0));
            Border topLine = new Border();
            topLine.Width = 132;
            topLine.Height = 2;
            topLine.Margin = new Thickness(0, 9, 0, 0);
            topLine.HorizontalAlignment = HorizontalAlignment.Left;
            LinearGradientBrush lineBrush = new LinearGradientBrush(
                Color.FromRgb(64, 255, 160), Color.FromRgb(255, 42, 109),
                new Point(0, 0), new Point(1, 0));
            lineBrush.Freeze();
            topLine.Background = lineBrush;
            topLeft.Children.Add(topLine);
            root.Children.Add(topLeft);

            // 右上角系统时间
            StackPanel topRight = new StackPanel();
            topRight.Margin = new Thickness(0, 42, 64, 0);
            topRight.HorizontalAlignment = HorizontalAlignment.Right;
            topRight.VerticalAlignment = VerticalAlignment.Top;
            topRight.IsHitTestVisible = false;
            TextBlock clockLabel = CreateText("SYS.TIME // LOCAL", 8.5, FontWeights.Bold,
                Color.FromRgb(0, 225, 255), 8, 0);
            clockLabel.HorizontalAlignment = HorizontalAlignment.Right;
            topRight.Children.Add(clockLabel);

            Grid clockGrid = new Grid();
            clockGrid.HorizontalAlignment = HorizontalAlignment.Right;
            clockGrid.Margin = new Thickness(0, 3, 0, 0);
            _clockTime = CreateText("00:00:00", 42, FontWeights.Normal,
                Color.FromRgb(225, 255, 252), 18, 0);
            _clockTime.HorizontalAlignment = HorizontalAlignment.Right;
            clockGrid.Children.Add(_clockTime);
            topRight.Children.Add(clockGrid);

            _clockDate = CreateText("0000.00.00 // ---", 10, FontWeights.Normal,
                Color.FromRgb(120, 210, 215), 0, 0);
            _clockDate.HorizontalAlignment = HorizontalAlignment.Right;
            _clockDate.Margin = new Thickness(0, 2, 0, 0);
            topRight.Children.Add(_clockDate);
            root.Children.Add(topRight);

            // 中央 HUD
            _content = new Grid();
            _content.Width = 720;
            _content.Height = 330;
            _content.HorizontalAlignment = HorizontalAlignment.Center;
            _content.VerticalAlignment = VerticalAlignment.Center;
            _content.RenderTransformOrigin = new Point(0.5, 0.5);
            TransformGroup contentTransforms = new TransformGroup();
            contentTransforms.Children.Add(_contentScale);
            contentTransforms.Children.Add(_contentShift);
            _content.RenderTransform = contentTransforms;
            _content.Opacity = 0;

            Border panel = new Border();
            panel.Background = new SolidColorBrush(Color.FromArgb(105, 3, 8, 14));
            panel.BorderBrush = new SolidColorBrush(Color.FromArgb(72, 0, 225, 255));
            panel.BorderThickness = new Thickness(1);
            panel.Margin = new Thickness(30, 0, 30, 0);
            _content.Children.Add(panel);

            StackPanel stack = new StackPanel();
            stack.HorizontalAlignment = HorizontalAlignment.Center;
            stack.VerticalAlignment = VerticalAlignment.Center;
            _content.Children.Add(stack);

            TextBlock protocol = CreateText("// TARGET COUNTDOWN", 10, FontWeights.Bold,
                Color.FromRgb(0, 225, 255), 10, 0);
            protocol.HorizontalAlignment = HorizontalAlignment.Center;
            stack.Children.Add(protocol);

            _nameText = CreateText("倒计时", 19, FontWeights.Bold,
                Color.FromRgb(225, 255, 250), 14, 0);
            _nameText.HorizontalAlignment = HorizontalAlignment.Center;
            _nameText.TextAlignment = TextAlignment.Center;
            _nameText.Margin = new Thickness(0, 8, 0, 0);
            stack.Children.Add(_nameText);

            Grid daysGrid = new Grid();
            daysGrid.HorizontalAlignment = HorizontalAlignment.Center;
            daysGrid.Margin = new Thickness(0, 2, 0, 0);

            _daysMagenta = CreateText("00", 106, FontWeights.Bold,
                Color.FromRgb(255, 42, 109), 26, 0);
            _daysMagenta.Opacity = 0.42;
            _daysMagenta.RenderTransform = new TranslateTransform(3, 0);
            daysGrid.Children.Add(_daysMagenta);

            _daysCyan = CreateText("00", 106, FontWeights.Bold,
                Color.FromRgb(0, 225, 255), 26, 0);
            _daysCyan.Opacity = 0.58;
            _daysCyan.RenderTransform = new TranslateTransform(-3, 0);
            daysGrid.Children.Add(_daysCyan);

            _daysText = CreateText("00", 106, FontWeights.Bold,
                Color.FromRgb(238, 255, 250), 28, 0);
            _daysText.HorizontalAlignment = HorizontalAlignment.Center;
            daysGrid.Children.Add(_daysText);

            StackPanel dayUnit = new StackPanel();
            dayUnit.VerticalAlignment = VerticalAlignment.Bottom;
            dayUnit.Margin = new Thickness(8, 0, 0, 26);
            _daysUnitText = CreateText("DAYS", 9, FontWeights.Bold,
                Color.FromRgb(64, 255, 160), 8, 0);
            _daysUnitText.HorizontalAlignment = HorizontalAlignment.Left;
            dayUnit.Children.Add(_daysUnitText);
            daysGrid.Children.Add(dayUnit);
            stack.Children.Add(daysGrid);

            _timeText = CreateText("00:00:00", 38, FontWeights.Normal,
                Color.FromRgb(0, 235, 215), 16, 0);
            _timeText.HorizontalAlignment = HorizontalAlignment.Center;
            _timeText.Margin = new Thickness(0, 2, 0, 0);
            stack.Children.Add(_timeText);

            Grid progress = new Grid();
            progress.Width = 330;
            progress.Height = 3;
            progress.HorizontalAlignment = HorizontalAlignment.Center;
            progress.Margin = new Thickness(0, 18, 0, 0);
            Border track = new Border();
            track.Background = new SolidColorBrush(Color.FromArgb(80, 0, 220, 220));
            progress.Children.Add(track);
            _progressFill = new Border();
            _progressFill.HorizontalAlignment = HorizontalAlignment.Left;
            _progressFill.Background = new LinearGradientBrush(
                Color.FromRgb(64, 255, 160), Color.FromRgb(0, 225, 255),
                new Point(0, 0), new Point(1, 0));
            _progressFill.Width = 0;
            progress.Children.Add(_progressFill);
            stack.Children.Add(progress);

            _progressText = CreateText("00.00% // ELAPSED", 9, FontWeights.Normal,
                Color.FromRgb(120, 205, 210), 0, 0);
            _progressText.HorizontalAlignment = HorizontalAlignment.Center;
            _progressText.Margin = new Thickness(0, 6, 0, 0);
            stack.Children.Add(_progressText);

            _targetText = CreateText("TARGET // ----.--.-- --:--", 9.5, FontWeights.Normal,
                Color.FromRgb(255, 42, 109), 0, 0);
            _targetText.HorizontalAlignment = HorizontalAlignment.Center;
            _targetText.Margin = new Thickness(0, 15, 0, 0);
            stack.Children.Add(_targetText);

            _statusText = CreateText("● ONLINE // COUNTDOWN ACTIVE", 9, FontWeights.Bold,
                Color.FromRgb(64, 255, 160), 9, 0);
            _statusText.HorizontalAlignment = HorizontalAlignment.Center;
            _statusText.Margin = new Thickness(0, 5, 0, 0);
            stack.Children.Add(_statusText);

            root.Children.Add(_content);

            // 底部 HUD
            StackPanel bottomLeft = new StackPanel();
            bottomLeft.Margin = new Thickness(52, 0, 0, 40);
            bottomLeft.HorizontalAlignment = HorizontalAlignment.Left;
            bottomLeft.VerticalAlignment = VerticalAlignment.Bottom;
            bottomLeft.IsHitTestVisible = false;
            bottomLeft.Children.Add(CreateText("NIGHT CITY NET // NODE 07", 8,
                FontWeights.Normal, Color.FromRgb(92, 180, 188), 0, 0));
            bottomLeft.Children.Add(CreateText("STATUS: STANDBY", 8,
                FontWeights.Normal, Color.FromRgb(64, 255, 160), 0, 0));
            root.Children.Add(bottomLeft);

            TextBlock exit = CreateText("CLICK / ESC / SPACE TO EXIT", 8, FontWeights.Bold,
                Color.FromRgb(0, 210, 230), 0, 0);
            exit.HorizontalAlignment = HorizontalAlignment.Right;
            exit.VerticalAlignment = VerticalAlignment.Bottom;
            exit.Margin = new Thickness(0, 0, 52, 40);
            exit.IsHitTestVisible = false;
            root.Children.Add(exit);

            // 进入赛博模式的启动层
            _intro = new Grid();
            LinearGradientBrush introBackground = new LinearGradientBrush();
            introBackground.StartPoint = new Point(0, 0);
            introBackground.EndPoint = new Point(1, 1);
            introBackground.GradientStops.Add(new GradientStop(Color.FromRgb(4, 4, 10), 0));
            introBackground.GradientStops.Add(new GradientStop(Color.FromRgb(16, 7, 26), 0.55));
            introBackground.GradientStops.Add(new GradientStop(Color.FromRgb(3, 11, 16), 1));
            introBackground.Freeze();
            _intro.Background = introBackground;
            _glitchCanvas = new Canvas();
            _glitchCanvas.IsHitTestVisible = false;
            _intro.Children.Add(_glitchCanvas);

            _scanBar = new Rectangle();
            _scanBar.Height = 3;
            _scanBar.Fill = new LinearGradientBrush(
                Color.FromRgb(0, 0, 0), Color.FromRgb(252, 238, 10),
                new Point(0, 0), new Point(1, 0));
            _glitchCanvas.Children.Add(_scanBar);

            Border bootPanel = new Border();
            bootPanel.Width = 520;
            bootPanel.Padding = new Thickness(24, 22, 24, 20);
            bootPanel.HorizontalAlignment = HorizontalAlignment.Center;
            bootPanel.VerticalAlignment = VerticalAlignment.Center;
            bootPanel.Background = new SolidColorBrush(Color.FromArgb(205, 5, 6, 14));
            bootPanel.BorderBrush = new SolidColorBrush(Color.FromArgb(145, 252, 238, 10));
            bootPanel.BorderThickness = new Thickness(1);

            StackPanel boot = new StackPanel();
            _bootText = CreateText("CYBER // BOOTING", 22, FontWeights.Bold,
                Color.FromRgb(252, 238, 10), 18, 0);
            _bootText.HorizontalAlignment = HorizontalAlignment.Center;
            boot.Children.Add(_bootText);
            TextBlock bootSub = CreateText("NIGHT CITY / NEURAL LINK", 9, FontWeights.Normal,
                Color.FromRgb(0, 225, 255), 0, 0);
            bootSub.HorizontalAlignment = HorizontalAlignment.Center;
            bootSub.Margin = new Thickness(0, 9, 0, 0);
            boot.Children.Add(bootSub);

            Grid introTrack = new Grid();
            introTrack.Width = 460;
            introTrack.Height = 5;
            introTrack.Margin = new Thickness(0, 18, 0, 0);
            Border introTrackBg = new Border();
            introTrackBg.Background = new SolidColorBrush(Color.FromArgb(65, 255, 255, 255));
            introTrack.Children.Add(introTrackBg);
            _introProgressFill = new Border();
            _introProgressFill.Width = 0;
            _introProgressFill.HorizontalAlignment = HorizontalAlignment.Left;
            LinearGradientBrush introFill = new LinearGradientBrush(
                Color.FromRgb(252, 238, 10), Color.FromRgb(0, 240, 255),
                new Point(0, 0), new Point(1, 0));
            introFill.Freeze();
            _introProgressFill.Background = introFill;
            _introProgressFill.Effect = new DropShadowEffect
            {
                Color = Color.FromRgb(0, 240, 255),
                BlurRadius = 12,
                ShadowDepth = 0,
                Opacity = 0.65
            };
            introTrack.Children.Add(_introProgressFill);
            boot.Children.Add(introTrack);

            Grid introStatusRow = new Grid();
            introStatusRow.Width = 460;
            introStatusRow.Margin = new Thickness(0, 6, 0, 0);
            _introStatus = CreateText("INITIALIZING NEON CORE", 8.5,
                FontWeights.Normal, Color.FromRgb(160, 190, 200), 0, 0);
            _introStatus.HorizontalAlignment = HorizontalAlignment.Left;
            introStatusRow.Children.Add(_introStatus);
            _introPercent = CreateText("0%", 8.5, FontWeights.Bold,
                Color.FromRgb(252, 238, 10), 0, 0);
            _introPercent.HorizontalAlignment = HorizontalAlignment.Right;
            introStatusRow.Children.Add(_introPercent);
            boot.Children.Add(introStatusRow);

            bootPanel.Child = boot;
            _intro.Children.Add(bootPanel);
            root.Children.Add(_intro);

            Content = root;
        }

        private static TextBlock CreateText(string text, double size, FontWeight weight,
            Color color, double glow, double shadowDepth)
        {
            TextBlock block = new TextBlock();
            block.Text = text;
            block.FontFamily = new FontFamily("Consolas, Cascadia Mono, Lucida Console, Segoe UI");
            block.FontSize = size;
            block.FontWeight = weight;
            block.Foreground = new SolidColorBrush(color);
            TextOptions.SetTextFormattingMode(block, TextFormattingMode.Display);
            TextOptions.SetTextRenderingMode(block, TextRenderingMode.Grayscale);
            if (glow > 0)
            {
                DropShadowEffect effect = new DropShadowEffect();
                effect.Color = Color.FromArgb(230, color.R, color.G, color.B);
                effect.BlurRadius = glow;
                effect.ShadowDepth = shadowDepth;
                effect.Direction = 270;
                effect.Opacity = 0.62;
                block.Effect = effect;
            }
            return block;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            UpdateLayout();
            DoubleAnimation windowFade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180));
            windowFade.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            BeginAnimation(OpacityProperty, windowFade);

            _scanBar.Width = ActualWidth;
            Canvas.SetLeft(_scanBar, 0);
            Canvas.SetTop(_scanBar, -20);
            for (int i = 0; i < 9; i++)
            {
                Border bar = new Border();
                bar.Width = ActualWidth;
                bar.Height = 2 + _random.Next(12);
                bar.Background = new SolidColorBrush(i % 3 == 0
                    ? Color.FromArgb(180, 255, 42, 109)
                    : (i % 3 == 1 ? Color.FromArgb(160, 0, 225, 255)
                        : Color.FromArgb(140, 64, 255, 160)));
                bar.Opacity = 0;
                bar.IsHitTestVisible = false;
                _glitchBars.Add(bar);
                _glitchCanvas.Children.Add(bar);
            }

            // 用 WPF 动画保证入场揭示不被首帧渲染阻塞；扫描线与故障条仍由计时器驱动。
            DoubleAnimation contentFade = new DoubleAnimation(0, 1,
                TimeSpan.FromMilliseconds(480));
            contentFade.BeginTime = TimeSpan.FromMilliseconds(1150);
            contentFade.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            _content.BeginAnimation(OpacityProperty, contentFade);

            DoubleAnimation contentScale = new DoubleAnimation(0.96, 1,
                TimeSpan.FromMilliseconds(620));
            contentScale.BeginTime = TimeSpan.FromMilliseconds(1150);
            contentScale.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            _contentScale.BeginAnimation(ScaleTransform.ScaleXProperty, contentScale);
            _contentScale.BeginAnimation(ScaleTransform.ScaleYProperty, contentScale);

            _backdrop.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(650)));

            TranslateTransform scanShift = new TranslateTransform();
            _scanBar.RenderTransform = scanShift;
            DoubleAnimation scanAnimation = new DoubleAnimation(0, ActualHeight + 20,
                TimeSpan.FromMilliseconds(560));
            scanAnimation.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            scanShift.BeginAnimation(TranslateTransform.YProperty, scanAnimation);

            DoubleAnimation introFade = new DoubleAnimation(1, 0,
                TimeSpan.FromMilliseconds(320));
            introFade.BeginTime = TimeSpan.FromMilliseconds(1450);
            introFade.Completed += delegate
            {
                _intro.Visibility = Visibility.Collapsed;
                if (_introTimer != null)
                {
                    _introTimer.Stop();
                }
            };
            _intro.BeginAnimation(OpacityProperty, introFade);

            _introElapsed = 0;
            _introTimer = new DispatcherTimer(DispatcherPriority.Render);
            _introTimer.Interval = TimeSpan.FromMilliseconds(16);
            _introTimer.Tick += OnIntroTick;
            _introTimer.Start();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += delegate { UpdateCountdown(); };
            _timer.Start();
            UpdateCountdown();
        }

        private void OnIntroTick(object sender, EventArgs e)
        {
            _introElapsed += 0.016;
            double height = ActualHeight;
            if (height < 2)
            {
                return;
            }

            double progress = Math.Min(1, _introElapsed / 1.15);
            if (_introProgressFill != null)
            {
                _introProgressFill.Width = 460 * progress;
            }
            if (_introPercent != null)
            {
                _introPercent.Text = ((int)Math.Round(progress * 100)) + "%";
            }
            if (_introStatus != null)
            {
                if (progress < 0.3) _introStatus.Text = "INITIALIZING NEON CORE";
                else if (progress < 0.6) _introStatus.Text = "LOADING NIGHT CITY DATA";
                else if (progress < 0.86) _introStatus.Text = "SYNCING NEURAL LINK";
                else _introStatus.Text = "READY // ENTERING";
            }
            if (_bootText != null && progress >= 1.0)
            {
                _bootText.Text = "SYSTEM ONLINE";
            }

            for (int i = 0; i < _glitchBars.Count; i++)
            {
                Border bar = _glitchBars[i];
                if (_introElapsed < 0.86 && _random.NextDouble() < 0.42)
                {
                    Canvas.SetTop(bar, _random.NextDouble() * height);
                    bar.Opacity = 0.25 + _random.NextDouble() * 0.55;
                }
                else
                {
                    bar.Opacity = 0;
                }
            }

            if (_bootText != null)
            {
                _bootText.Opacity = 0.45 + 0.55 * Math.Abs(Math.Sin(_introElapsed * 16));
            }

            if (!_introRevealed && _introElapsed >= 1.15)
            {
                _introRevealed = true;
                StartGlitch();
            }
        }

        private void StartGlitch()
        {
            if (_glitchTimer != null)
            {
                return;
            }
            _glitchTimer = new DispatcherTimer();
            _glitchTimer.Interval = TimeSpan.FromMilliseconds(3600);
            _glitchTimer.Tick += delegate
            {
                if (_closed)
                {
                    return;
                }
                _daysCyan.RenderTransform = new TranslateTransform(-4, 0);
                _daysMagenta.RenderTransform = new TranslateTransform(4, 0);
                _statusText.Opacity = 0.55;
                DispatcherTimer reset = new DispatcherTimer();
                reset.Interval = TimeSpan.FromMilliseconds(110);
                reset.Tick += delegate
                {
                    reset.Stop();
                    _daysCyan.RenderTransform = new TranslateTransform(-3, 0);
                    _daysMagenta.RenderTransform = new TranslateTransform(3, 0);
                    _statusText.Opacity = 1;
                };
                reset.Start();
            };
            _glitchTimer.Start();
        }

        private void UpdateCountdown()
        {
            DateTime now = DateTime.Now;
            DateTime target = _settings.GetTarget();
            DateTime start = _settings.GetStartAt();
            TimeSpan left = target - now;
            if (left.TotalSeconds < 0)
            {
                left = TimeSpan.Zero;
            }
            int days = (int)left.TotalDays;
            int hours = left.Hours;
            int minutes = left.Minutes;
            int seconds = left.Seconds;
            string dayText = days.ToString("D2", _culture);
            _daysText.Text = dayText;
            _daysCyan.Text = dayText;
            _daysMagenta.Text = dayText;
            _timeText.Text = string.Format(_culture, "{0:00}:{1:00}:{2:00}",
                hours, minutes, seconds);
            _nameText.Text = "// " + (_settings.Name ?? "");
            _targetText.Text = "TARGET // " + target.ToString("yyyy.MM.dd HH:mm", _culture);
            _clockTime.Text = now.ToString("HH:mm:ss", _culture);
            _clockDate.Text = now.ToString("yyyy.MM.dd", _culture) + " // " +
                now.ToString("ddd", _culture).ToUpperInvariant();
            double total = Math.Max(1, (target - start).TotalSeconds);
            double elapsed = Math.Max(0, Math.Min(1,
                (now - start).TotalSeconds / total));
            if (_progressFill != null)
            {
                _progressFill.Width = 330 * elapsed;
            }
            _progressText.Text = (elapsed * 100).ToString("00.00", _culture) + "% // ELAPSED";
        }

        private void OnPreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Close();
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape || e.Key == Key.Space)
            {
                Close();
                e.Handled = true;
            }
        }

        private void OnClosed(object sender, EventArgs e)
        {
            _closed = true;
            if (_timer != null) _timer.Stop();
            if (_glitchTimer != null) _glitchTimer.Stop();
            if (_introTimer != null) _introTimer.Stop();
        }
    }
}
