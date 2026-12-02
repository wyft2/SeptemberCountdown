using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace SeptemberCountdown.Setup
{
    internal static class InstallerProgram
    {
        [STAThread]
        private static void Main()
        {
            try
            {
                Application app = new Application();
                app.ShutdownMode = ShutdownMode.OnMainWindowClose;
                InstallerWindow window = new InstallerWindow();
                app.MainWindow = window;
                app.Run(window);
            }
            catch (Exception ex)
            {
                try
                {
                    MessageBox.Show("安装程序启动失败：\n\n" + ex.Message,
                        "九月倒计时", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch
                {
                }
            }
        }
    }

    internal sealed class InstallerWindow : Window
    {
        private static readonly Color Accent1 = Color.FromRgb(139, 92, 246);
        private static readonly Color Accent2 = Color.FromRgb(34, 211, 238);
        private readonly string _installDir;
        private readonly bool _isUpdate;
        private TextBlock _headline;
        private TextBlock _status;
        private TextBlock _primaryText;
        private TextBlock _secondaryText;
        private Button _primary;
        private Button _secondary;
        private Button _close;
        private Grid _progressHost;
        private Canvas _progressCanvas;
        private Border _progressBar;
        private bool _installing;
        private bool _installed;
        private string _enginePath;
        private string _tempDir;

        internal InstallerWindow()
        {
            _installDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Programs", "SeptemberCountdown");
            _isUpdate = File.Exists(Path.Combine(_installDir, "九月倒计时.exe"));

            Title = "九月倒计时 安装程序";
            Width = 620;
            Height = 520;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = true;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            Grid outer = new Grid();
            outer.Margin = new Thickness(26);
            Border panel = new Border();
            panel.Background = new SolidColorBrush(Color.FromArgb(251, 9, 13, 22));
            panel.BorderBrush = new SolidColorBrush(Color.FromArgb(48, 255, 255, 255));
            panel.BorderThickness = new Thickness(1);
            panel.CornerRadius = new CornerRadius(22);
            panel.Padding = new Thickness(28, 22, 28, 24);
            DropShadowEffect shadow = new DropShadowEffect();
            shadow.BlurRadius = 42;
            shadow.ShadowDepth = 10;
            shadow.Direction = 270;
            shadow.Color = Colors.Black;
            shadow.Opacity = 0.72;
            panel.Effect = shadow;
            outer.Children.Add(panel);

            StackPanel content = new StackPanel();
            panel.Child = content;

            Grid header = new Grid();
            header.Margin = new Thickness(0, 0, 0, 18);
            StackPanel left = new StackPanel();
            left.Orientation = Orientation.Horizontal;
            Image icon = new Image();
            icon.Width = 58;
            icon.Height = 58;
            icon.Source = LoadIcon();
            icon.VerticalAlignment = VerticalAlignment.Center;
            left.Children.Add(icon);
            StackPanel nameBlock = new StackPanel();
            nameBlock.Margin = new Thickness(13, 0, 0, 0);
            nameBlock.VerticalAlignment = VerticalAlignment.Center;
            TextBlock name = new TextBlock();
            name.Text = "九月倒计时";
            name.FontFamily = new FontFamily("Microsoft YaHei UI");
            name.FontSize = 18;
            name.FontWeight = FontWeights.SemiBold;
            name.Foreground = new SolidColorBrush(Color.FromRgb(246, 248, 255));
            nameBlock.Children.Add(name);
            TextBlock version = new TextBlock();
            version.Text = "v" + Assembly.GetExecutingAssembly().GetName().Version.ToString(3) +
                "  ·  " + (_isUpdate ? "更新安装" : "全新安装");
            version.FontFamily = new FontFamily("Microsoft YaHei UI");
            version.FontSize = 10;
            version.Foreground = new SolidColorBrush(Color.FromRgb(142, 160, 186));
            version.Margin = new Thickness(0, 4, 0, 0);
            nameBlock.Children.Add(version);
            left.Children.Add(nameBlock);
            header.Children.Add(left);
            header.MouseLeftButtonDown += OnWindowDrag;

            _close = CreateCloseButton();
            _close.HorizontalAlignment = HorizontalAlignment.Right;
            _close.VerticalAlignment = VerticalAlignment.Top;
            _close.Click += delegate { Close(); };
            header.Children.Add(_close);
            content.Children.Add(header);

            Border accent = new Border();
            accent.Width = 46;
            accent.Height = 3;
            accent.CornerRadius = new CornerRadius(2);
            accent.HorizontalAlignment = HorizontalAlignment.Left;
            accent.Margin = new Thickness(0, 0, 0, 14);
            LinearGradientBrush accentBrush = new LinearGradientBrush(
                Accent1, Accent2, new Point(0, 0), new Point(1, 1));
            accentBrush.Freeze();
            accent.Background = accentBrush;
            content.Children.Add(accent);

            _headline = new TextBlock();
            _headline.Text = _isUpdate ? "更新九月倒计时" : "安装九月倒计时";
            _headline.FontFamily = new FontFamily("Microsoft YaHei UI");
            _headline.FontSize = 24;
            _headline.FontWeight = FontWeights.SemiBold;
            _headline.Foreground = new SolidColorBrush(Color.FromRgb(247, 249, 255));
            content.Children.Add(_headline);

            TextBlock subtitle = new TextBlock();
            subtitle.Text = "安装到当前用户目录，不需要管理员权限。";
            subtitle.FontFamily = new FontFamily("Microsoft YaHei UI");
            subtitle.FontSize = 11;
            subtitle.Foreground = new SolidColorBrush(Color.FromRgb(151, 168, 192));
            subtitle.Margin = new Thickness(0, 7, 0, 0);
            content.Children.Add(subtitle);

            StackPanel features = new StackPanel();
            features.Margin = new Thickness(0, 18, 0, 0);
            AddFeature(features, "独立更新弹窗", "软件内检查更新、下载进度，下载完成自动打开安装包");
            AddFeature(features, "星空与数字效果", "3D 体积星云、随机星云、数字流光与五种流沙配色");
            AddFeature(features, "轻量安装", "自动创建桌面和开始菜单快捷方式，设置保留不变");
            content.Children.Add(features);

            Border pathBox = new Border();
            pathBox.Background = new SolidColorBrush(Color.FromArgb(16, 255, 255, 255));
            pathBox.BorderBrush = new SolidColorBrush(Color.FromArgb(24, 255, 255, 255));
            pathBox.BorderThickness = new Thickness(1);
            pathBox.CornerRadius = new CornerRadius(10);
            pathBox.Padding = new Thickness(12, 9, 12, 9);
            pathBox.Margin = new Thickness(0, 16, 0, 0);
            Grid pathGrid = new Grid();
            TextBlock pathLabel = new TextBlock();
            pathLabel.Text = "安装位置";
            pathLabel.FontFamily = new FontFamily("Microsoft YaHei UI");
            pathLabel.FontSize = 10;
            pathLabel.Foreground = new SolidColorBrush(Color.FromRgb(120, 137, 160));
            pathGrid.Children.Add(pathLabel);
            TextBlock path = new TextBlock();
            path.Text = _installDir;
            path.FontFamily = new FontFamily("Consolas, Microsoft YaHei UI");
            path.FontSize = 10;
            path.Foreground = new SolidColorBrush(Color.FromRgb(186, 201, 220));
            path.HorizontalAlignment = HorizontalAlignment.Right;
            path.TextTrimming = TextTrimming.CharacterEllipsis;
            path.Margin = new Thickness(70, 0, 0, 0);
            pathGrid.Children.Add(path);
            pathBox.Child = pathGrid;
            content.Children.Add(pathBox);

            _progressHost = new Grid();
            _progressHost.Margin = new Thickness(0, 18, 0, 0);
            _progressHost.Visibility = Visibility.Collapsed;
            _progressCanvas = new Canvas();
            _progressCanvas.Height = 8;
            _progressCanvas.ClipToBounds = true;
            Border track = new Border();
            track.Height = 8;
            track.CornerRadius = new CornerRadius(4);
            track.Background = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255));
            _progressCanvas.Children.Add(track);
            _progressBar = new Border();
            _progressBar.Width = 150;
            _progressBar.Height = 8;
            _progressBar.CornerRadius = new CornerRadius(4);
            LinearGradientBrush barBrush = new LinearGradientBrush(
                Accent1, Accent2, new Point(0, 0), new Point(1, 0));
            barBrush.Freeze();
            _progressBar.Background = barBrush;
            Canvas.SetLeft(_progressBar, -150);
            _progressCanvas.Children.Add(_progressBar);
            _progressHost.Children.Add(_progressCanvas);
            content.Children.Add(_progressHost);

            _status = new TextBlock();
            _status.Text = "";
            _status.FontFamily = new FontFamily("Microsoft YaHei UI");
            _status.FontSize = 10.5;
            _status.Foreground = new SolidColorBrush(Color.FromRgb(151, 168, 192));
            _status.Margin = new Thickness(0, 8, 0, 0);
            content.Children.Add(_status);

            StackPanel buttons = new StackPanel();
            buttons.Orientation = Orientation.Horizontal;
            buttons.HorizontalAlignment = HorizontalAlignment.Right;
            buttons.Margin = new Thickness(0, 20, 0, 0);
            _secondary = CreateActionButton("取消", false);
            _secondary.Click += delegate
            {
                if (_installing)
                {
                    return;
                }
                Close();
            };
            buttons.Children.Add(_secondary);
            _primary = CreateActionButton(_isUpdate ? "立即更新" : "立即安装", true);
            _primary.Margin = new Thickness(10, 0, 0, 0);
            _primary.Click += OnPrimaryClick;
            buttons.Children.Add(_primary);
            content.Children.Add(buttons);
            _primaryText = FindLabel(_primary);
            _secondaryText = FindLabel(_secondary);

            Content = outer;
            Opacity = 0;
            Loaded += OnLoaded;
            Closing += OnClosing;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DoubleAnimation fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(220));
            fade.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            BeginAnimation(OpacityProperty, fade);
        }

        private void OnWindowDrag(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                try
                {
                    DragMove();
                }
                catch
                {
                }
            }
        }

        private void OnClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_installing)
            {
                e.Cancel = true;
                return;
            }
            CleanupEngine();
        }

        private void OnPrimaryClick(object sender, RoutedEventArgs e)
        {
            if (_installed)
            {
                LaunchApp();
                Close();
                return;
            }
            if (_installing)
            {
                return;
            }
            StartInstall();
        }


        private void StartInstall()
        {
            _installing = true;
            _headline.Text = _isUpdate ? "正在更新九月倒计时" : "正在安装九月倒计时";
            _status.Text = "正在准备安装文件…";
            _progressHost.Visibility = Visibility.Visible;
            _primaryText.Text = "正在安装…";
            _secondaryText.Text = "请稍候";
            _secondary.IsEnabled = false;
            _close.IsEnabled = false;
            StartProgressAnimation();

            Task.Run(delegate
            {
                int exitCode = -1;
                string error = null;
                try
                {
                    _tempDir = Path.Combine(Path.GetTempPath(), "SeptemberCountdownSetup");
                    Directory.CreateDirectory(_tempDir);
                    _enginePath = Path.Combine(_tempDir, "SetupEngine.exe");
                    using (Stream source = Assembly.GetExecutingAssembly()
                        .GetManifestResourceStream("SeptemberCountdown.SetupEngine.exe"))
                    {
                        if (source == null)
                        {
                            throw new InvalidOperationException("安装组件缺失。");
                        }
                        using (FileStream target = File.Create(_enginePath))
                        {
                            source.CopyTo(target);
                        }
                    }

                    ProcessStartInfo info = new ProcessStartInfo();
                    info.FileName = _enginePath;
                    info.Arguments = "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP- /DIR=\"" +
                        _installDir + "\"";
                    info.UseShellExecute = false;
                    info.CreateNoWindow = true;
                    info.WorkingDirectory = _tempDir;
                    using (Process process = Process.Start(info))
                    {
                        process.WaitForExit();
                        exitCode = process.ExitCode;
                    }
                }
                catch (Exception ex)
                {
                    error = ex.GetBaseException().Message;
                }
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    FinishInstall(exitCode, error);
                }));
            });
        }

        private void FinishInstall(int exitCode, string error)
        {
            _installing = false;
            StopProgressAnimation();
            if (exitCode == 0 &&
                File.Exists(Path.Combine(_installDir, "九月倒计时.exe")))
            {
                _installed = true;
                _headline.Text = _isUpdate ? "更新完成" : "安装完成";
                _status.Text = "九月倒计时已经安装完成，可以立即启动。";
                _primaryText.Text = "启动九月倒计时";
                _secondaryText.Text = "关闭";
                _secondary.IsEnabled = true;
                _close.IsEnabled = true;
                _progressBar.Width = _progressCanvas.ActualWidth > 1
                    ? _progressCanvas.ActualWidth
                    : 500;
                Canvas.SetLeft(_progressBar, 0);
                return;
            }

            _headline.Text = "安装没有完成";
            _status.Text = error != null
                ? "错误：" + error
                : "安装程序返回错误代码 " + exitCode + "，可以重试。";
            _progressHost.Visibility = Visibility.Collapsed;
            _primaryText.Text = "重试安装";
            _secondaryText.Text = "关闭";
            _secondary.IsEnabled = true;
            _close.IsEnabled = true;
        }

        private void StartProgressAnimation()
        {
            double width = _progressCanvas.ActualWidth > 1 ? _progressCanvas.ActualWidth : 520;
            _progressBar.Width = 150;
            Canvas.SetLeft(_progressBar, -150);
            DoubleAnimation animation = new DoubleAnimation(-150, width + 150,
                TimeSpan.FromMilliseconds(1100));
            animation.RepeatBehavior = RepeatBehavior.Forever;
            _progressBar.BeginAnimation(Canvas.LeftProperty, animation);
        }

        private void StopProgressAnimation()
        {
            _progressBar.BeginAnimation(Canvas.LeftProperty, null);
        }

        private void LaunchApp()
        {
            try
            {
                string exe = Path.Combine(_installDir, "九月倒计时.exe");
                if (File.Exists(exe))
                {
                    Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true });
                }
            }
            catch
            {
            }
        }

        private void CleanupEngine()
        {
            try
            {
                if (!string.IsNullOrEmpty(_tempDir) && Directory.Exists(_tempDir))
                {
                    Directory.Delete(_tempDir, true);
                }
            }
            catch
            {
            }
        }

        private static void AddFeature(StackPanel features, string title, string detail)
        {
            Grid row = new Grid();
            row.Margin = new Thickness(0, 0, 0, 8);
            Border dot = new Border();
            dot.Width = 6;
            dot.Height = 6;
            dot.CornerRadius = new CornerRadius(3);
            dot.Background = new SolidColorBrush(Accent2);
            dot.HorizontalAlignment = HorizontalAlignment.Left;
            dot.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(dot);
            StackPanel text = new StackPanel();
            text.Margin = new Thickness(14, 0, 0, 0);
            TextBlock t = new TextBlock();
            t.Text = title;
            t.FontFamily = new FontFamily("Microsoft YaHei UI");
            t.FontSize = 11;
            t.FontWeight = FontWeights.SemiBold;
            t.Foreground = new SolidColorBrush(Color.FromRgb(218, 228, 242));
            text.Children.Add(t);
            TextBlock d = new TextBlock();
            d.Text = detail;
            d.FontFamily = new FontFamily("Microsoft YaHei UI");
            d.FontSize = 9.5;
            d.Foreground = new SolidColorBrush(Color.FromRgb(125, 143, 167));
            d.Margin = new Thickness(0, 2, 0, 0);
            text.Children.Add(d);
            row.Children.Add(text);
            features.Children.Add(row);
        }

        private static ImageSource LoadIcon()
        {
            try
            {
                using (Stream stream = Assembly.GetExecutingAssembly()
                    .GetManifestResourceStream("SeptemberCountdown.Assets.app.ico"))
                {
                    if (stream != null)
                    {
                        BitmapDecoder decoder = BitmapDecoder.Create(stream,
                            BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                        BitmapFrame best = null;
                        foreach (BitmapFrame frame in decoder.Frames)
                        {
                            if (best == null || frame.PixelWidth > best.PixelWidth)
                            {
                                best = frame;
                            }
                        }
                        return best ?? decoder.Frames[0];
                    }
                }
            }
            catch
            {
            }
            return null;
        }

        private static Button CreateActionButton(string text, bool primary)
        {
            Border border = new Border();
            border.CornerRadius = new CornerRadius(11);
            border.Padding = new Thickness(19, 9, 19, 9);
            if (primary)
            {
                LinearGradientBrush brush = new LinearGradientBrush(
                    Accent1, Accent2, new Point(0, 0), new Point(1, 1));
                brush.Freeze();
                border.Background = brush;
            }
            else
            {
                border.Background = new SolidColorBrush(Color.FromArgb(14, 255, 255, 255));
                border.BorderBrush = new SolidColorBrush(Color.FromArgb(28, 255, 255, 255));
                border.BorderThickness = new Thickness(1);
            }
            TextBlock label = new TextBlock();
            label.Text = text;
            label.FontFamily = new FontFamily("Microsoft YaHei UI");
            label.FontSize = 11.5;
            label.FontWeight = primary ? FontWeights.SemiBold : FontWeights.Normal;
            label.Foreground = new SolidColorBrush(primary
                ? Color.FromRgb(250, 252, 255)
                : Color.FromRgb(203, 214, 230));
            border.Child = label;

            Button button = new Button();
            button.Content = border;
            button.Background = Brushes.Transparent;
            button.BorderThickness = new Thickness(0);
            button.Padding = new Thickness(0);
            button.Cursor = Cursors.Hand;
            button.Focusable = false;
            ControlTemplate template = new ControlTemplate(typeof(Button));
            template.VisualTree = new FrameworkElementFactory(typeof(ContentPresenter));
            button.Template = template;
            AutomationProperties.SetName(button, text);
            return button;
        }

        private static TextBlock FindLabel(Button button)
        {
            Border border = button.Content as Border;
            return border != null ? border.Child as TextBlock : null;
        }

        private static Button CreateCloseButton()
        {
            Button button = new Button();
            button.Width = 28;
            button.Height = 28;
            button.Content = "✕";
            button.FontFamily = new FontFamily("Segoe UI Symbol");
            button.FontSize = 11;
            button.Foreground = new SolidColorBrush(Color.FromRgb(139, 155, 179));
            button.Background = Brushes.Transparent;
            button.BorderThickness = new Thickness(0);
            button.Cursor = Cursors.Hand;
            button.Focusable = false;
            ControlTemplate template = new ControlTemplate(typeof(Button));
            template.VisualTree = new FrameworkElementFactory(typeof(ContentPresenter));
            button.Template = template;
            AutomationProperties.SetName(button, "关闭");
            return button;
        }
    }
}
