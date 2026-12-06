using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Threading;

namespace SeptemberCountdown
{
    /// <summary>
    /// 带进度条的赛博朋克启动界面；完成后关闭并让主窗口淡入。
    /// </summary>
    internal sealed class StartupSplashWindow : Window
    {
        private readonly ImageSource _icon;
        private readonly TextBlock _titleCyan;
        private readonly TextBlock _titleMagenta;
        private readonly TextBlock _statusText;
        private readonly TextBlock _percentText;
        private readonly Border _progressFill;
        private readonly TextBlock _entryText;
        private readonly Random _random = new Random();
        private DispatcherTimer _timer;
        private double _elapsed;
        private bool _finishing;

        internal event EventHandler Completed;

        internal StartupSplashWindow(ImageSource icon)
        {
            _icon = icon;
            Width = 680;
            Height = 400;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            Topmost = true;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            Grid root = new Grid();
            root.ClipToBounds = true;

            Border shell = new Border();
            shell.CornerRadius = new CornerRadius(20);
            shell.Background = new SolidColorBrush(Color.FromArgb(245, 5, 6, 14));
            shell.BorderThickness = new Thickness(1);
            shell.BorderBrush = new SolidColorBrush(Color.FromArgb(120, 252, 238, 10));
            DropShadowEffect shadow = new DropShadowEffect();
            shadow.BlurRadius = 34;
            shadow.ShadowDepth = 0;
            shadow.Color = Color.FromRgb(0, 0, 0);
            shadow.Opacity = 0.8;
            shell.Effect = shadow;
            root.Children.Add(shell);

            Border clip = new Border();
            clip.CornerRadius = new CornerRadius(19);
            clip.ClipToBounds = true;
            shell.Child = clip;

            Grid body = new Grid();
            clip.Child = body;
            StartupBackdrop backdrop = new StartupBackdrop();
            body.Children.Add(backdrop);

            Grid content = new Grid();
            content.Margin = new Thickness(38, 28, 38, 24);
            content.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            content.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            body.Children.Add(content);

            // 顶部状态
            Grid top = new Grid();
            TextBlock boot = MakeText("SEP // SYSTEM BOOT", 9, FontWeights.Bold,
                Color.FromRgb(252, 238, 10), 0);
            boot.HorizontalAlignment = HorizontalAlignment.Left;
            top.Children.Add(boot);
            TextBlock version = MakeText("v2.5.7  //  NIGHT CITY", 8.5,
                FontWeights.Normal, Color.FromRgb(0, 240, 255), 0);
            version.HorizontalAlignment = HorizontalAlignment.Right;
            top.Children.Add(version);
            Grid.SetRow(top, 0);
            content.Children.Add(top);

            // 中部标题
            Grid middle = new Grid();
            middle.VerticalAlignment = VerticalAlignment.Center;
            StackPanel center = new StackPanel();
            center.HorizontalAlignment = HorizontalAlignment.Center;
            center.VerticalAlignment = VerticalAlignment.Center;

            if (_icon != null)
            {
                Image logo = new Image();
                logo.Source = _icon;
                logo.Width = 62;
                logo.Height = 62;
                logo.Stretch = Stretch.Uniform;
                logo.HorizontalAlignment = HorizontalAlignment.Center;
                center.Children.Add(logo);
            }

            Grid titleGrid = new Grid();
            titleGrid.HorizontalAlignment = HorizontalAlignment.Center;
            titleGrid.Margin = new Thickness(0, 12, 0, 0);
            _titleMagenta = MakeText("九月倒计时", 31, FontWeights.Bold,
                Color.FromRgb(255, 42, 109), 12);
            _titleMagenta.Opacity = 0.55;
            _titleMagenta.RenderTransform = new TranslateTransform(3, 0);
            titleGrid.Children.Add(_titleMagenta);
            _titleCyan = MakeText("九月倒计时", 31, FontWeights.Bold,
                Color.FromRgb(0, 240, 255), 12);
            _titleCyan.Opacity = 0.62;
            _titleCyan.RenderTransform = new TranslateTransform(-3, 0);
            titleGrid.Children.Add(_titleCyan);
            TextBlock title = MakeText("九月倒计时", 31, FontWeights.Bold,
                Color.FromRgb(255, 248, 228), 16);
            title.HorizontalAlignment = HorizontalAlignment.Center;
            titleGrid.Children.Add(title);
            center.Children.Add(titleGrid);

            TextBlock subtitle = MakeText("SEPTEMBER COUNTDOWN  //  IDLE PROTOCOL", 8.5,
                FontWeights.Normal, Color.FromRgb(252, 238, 10), 0);
            subtitle.HorizontalAlignment = HorizontalAlignment.Center;
            subtitle.Margin = new Thickness(0, 7, 0, 0);
            center.Children.Add(subtitle);

            _entryText = MakeText("INITIALIZING NEON CORE", 9, FontWeights.Bold,
                Color.FromRgb(0, 240, 255), 0);
            _entryText.HorizontalAlignment = HorizontalAlignment.Center;
            _entryText.Margin = new Thickness(0, 22, 0, 0);
            center.Children.Add(_entryText);

            middle.Children.Add(center);
            Grid.SetRow(middle, 1);
            content.Children.Add(middle);

            // 底部进度
            StackPanel bottom = new StackPanel();
            Grid statusRow = new Grid();
            _statusText = MakeText("LOADING...", 9, FontWeights.Normal,
                Color.FromRgb(170, 190, 200), 0);
            _statusText.HorizontalAlignment = HorizontalAlignment.Left;
            statusRow.Children.Add(_statusText);
            _percentText = MakeText("0%", 9, FontWeights.Bold,
                Color.FromRgb(252, 238, 10), 0);
            _percentText.HorizontalAlignment = HorizontalAlignment.Right;
            statusRow.Children.Add(_percentText);
            bottom.Children.Add(statusRow);

            Grid track = new Grid();
            track.Width = 604;
            track.Height = 7;
            track.HorizontalAlignment = HorizontalAlignment.Left;
            track.Margin = new Thickness(0, 7, 0, 0);
            Border trackBg = new Border();
            trackBg.Background = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255));
            trackBg.CornerRadius = new CornerRadius(3);
            track.Children.Add(trackBg);
            _progressFill = new Border();
            _progressFill.HorizontalAlignment = HorizontalAlignment.Left;
            _progressFill.Width = 0;
            _progressFill.CornerRadius = new CornerRadius(3);
            LinearGradientBrush fillBrush = new LinearGradientBrush(
                Color.FromRgb(252, 238, 10), Color.FromRgb(0, 240, 255),
                new Point(0, 0), new Point(1, 0));
            fillBrush.Freeze();
            _progressFill.Background = fillBrush;
            _progressFill.Effect = new DropShadowEffect
            {
                Color = Color.FromRgb(0, 240, 255),
                BlurRadius = 16,
                ShadowDepth = 0,
                Opacity = 0.7
            };
            track.Children.Add(_progressFill);
            bottom.Children.Add(track);

            Grid bottomRow = new Grid();
            bottomRow.Margin = new Thickness(0, 8, 0, 0);
            TextBlock left = MakeText("NIGHT CITY // BOOT SEQUENCE", 8,
                FontWeights.Normal, Color.FromRgb(120, 180, 190), 0);
            left.HorizontalAlignment = HorizontalAlignment.Left;
            bottomRow.Children.Add(left);
            TextBlock right = MakeText("SECURE CHANNEL // 2077", 8,
                FontWeights.Normal, Color.FromRgb(255, 42, 109), 0);
            right.HorizontalAlignment = HorizontalAlignment.Right;
            bottomRow.Children.Add(right);
            bottom.Children.Add(bottomRow);

            Grid.SetRow(bottom, 2);
            content.Children.Add(bottom);

            Content = root;
            Opacity = 0;
            Loaded += OnLoaded;
            Closed += OnClosed;
        }

        private static TextBlock MakeText(string text, double size, FontWeight weight,
            Color color, double glow)
        {
            TextBlock block = new TextBlock();
            block.Text = text;
            block.FontFamily = new FontFamily("Microsoft YaHei UI, Segoe UI, Consolas");
            block.FontSize = size;
            block.FontWeight = weight;
            block.Foreground = new SolidColorBrush(color);
            TextOptions.SetTextFormattingMode(block, TextFormattingMode.Display);
            if (glow > 0)
            {
                DropShadowEffect effect = new DropShadowEffect();
                effect.Color = Color.FromArgb(220, color.R, color.G, color.B);
                effect.BlurRadius = glow;
                effect.ShadowDepth = 0;
                effect.Opacity = 0.65;
                block.Effect = effect;
            }
            return block;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DoubleAnimation fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(220));
            fade.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            BeginAnimation(OpacityProperty, fade);

            _elapsed = 0;
            _timer = new DispatcherTimer(DispatcherPriority.Render);
            _timer.Interval = TimeSpan.FromMilliseconds(25);
            _timer.Tick += OnTick;
            _timer.Start();
        }

        private void OnTick(object sender, EventArgs e)
        {
            _elapsed += 0.025;
            double progress = Math.Min(1, _elapsed / 1.65);
            _progressFill.Width = 604 * progress;
            _percentText.Text = ((int)Math.Round(progress * 100)) + "%";

            if (progress < 0.24)
            {
                _entryText.Text = "INITIALIZING NEON CORE";
            }
            else if (progress < 0.52)
            {
                _entryText.Text = "LOADING TIME DATA";
            }
            else if (progress < 0.82)
            {
                _entryText.Text = "SYNCING SYSTEM CLOCK";
            }
            else
            {
                _entryText.Text = "SYSTEM READY";
            }
            _statusText.Text = progress >= 1 ? "READY // ENTERING" : "BOOTING...";

            // 标题故障重影
            if (_random.NextDouble() > 0.78)
            {
                _titleCyan.RenderTransform = new TranslateTransform(-2 - _random.Next(4), 0);
                _titleMagenta.RenderTransform = new TranslateTransform(2 + _random.Next(4), 0);
            }

            if (progress >= 1 && !_finishing)
            {
                _finishing = true;
                _timer.Stop();
                DispatcherTimer hold = new DispatcherTimer();
                hold.Interval = TimeSpan.FromMilliseconds(260);
                hold.Tick += delegate
                {
                    hold.Stop();
                    DoubleAnimation outFade = new DoubleAnimation(1, 0,
                        TimeSpan.FromMilliseconds(260));
                    outFade.Completed += delegate
                    {
                        EventHandler handler = Completed;
                        if (handler != null)
                        {
                            handler(this, EventArgs.Empty);
                        }
                        Close();
                    };
                    BeginAnimation(OpacityProperty, outFade);
                };
                hold.Start();
            }
        }

        private void OnClosed(object sender, EventArgs e)
        {
            if (_timer != null)
            {
                _timer.Stop();
            }
        }
    }
}
