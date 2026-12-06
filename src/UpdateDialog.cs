using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Threading;

namespace SeptemberCountdown
{
    internal sealed class UpdateDialog : Window
    {
        private readonly Color _accent1;
        private readonly Color _accent2;
        private readonly string _downloadUrl;
        private readonly string _latestVersion;
        private readonly bool _retryPrimary;
        private TextBlock _headline;
        private TextBlock _detail;
        private TextBlock _progressInfo;
        private TextBlock _progressSpeed;
        private TextBlock _progressStatus;
        private ScrollViewer _notesScroll;
        private StackPanel _progressPanel;
        private Border _progressTrack;
        private Border _progressFill;
        private Button _primary;
        private Button _secondary;
        private WebClient _client;
        private string _setupPath;
        private bool _downloading;
        private bool _retry;
        private long _lastBytes;
        private DateTime _lastProgressAt;

        internal bool RetryRequested
        {
            get { return _retry; }
        }

        internal UpdateDialog(Window owner, Color accent1, Color accent2,
            string headline, string detail, string notes,
            string primaryText, string secondaryText,
            string downloadUrl, string latestVersion, bool retryPrimary)
        {
            _accent1 = accent1;
            _accent2 = accent2;
            _downloadUrl = downloadUrl;
            _latestVersion = latestVersion;
            _retryPrimary = retryPrimary;

            Title = "检查更新";
            Width = 540;
            SizeToContent = SizeToContent.Height;
            MaxHeight = 650;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            WindowStartupLocation = owner != null && owner.IsVisible
                ? WindowStartupLocation.CenterOwner
                : WindowStartupLocation.CenterScreen;
            if (owner != null && owner.IsVisible)
            {
                Owner = owner;
                Topmost = owner.Topmost;
            }

            Grid outer = new Grid();
            outer.Margin = new Thickness(22);
            Border panel = new Border();
            panel.Background = new SolidColorBrush(Color.FromArgb(248, 9, 13, 21));
            panel.BorderBrush = new SolidColorBrush(Color.FromArgb(44, 255, 255, 255));
            panel.BorderThickness = new Thickness(1);
            panel.CornerRadius = new CornerRadius(20);
            panel.Padding = new Thickness(24, 20, 24, 22);
            DropShadowEffect shadow = new DropShadowEffect();
            shadow.BlurRadius = 34;
            shadow.ShadowDepth = 8;
            shadow.Direction = 270;
            shadow.Color = Colors.Black;
            shadow.Opacity = 0.7;
            panel.Effect = shadow;
            outer.Children.Add(panel);

            StackPanel content = new StackPanel();
            panel.Child = content;

            Border accent = new Border();
            accent.Width = 44;
            accent.Height = 3;
            accent.CornerRadius = new CornerRadius(2);
            accent.HorizontalAlignment = HorizontalAlignment.Left;
            accent.Margin = new Thickness(0, 0, 0, 16);
            LinearGradientBrush accentBrush = new LinearGradientBrush(
                accent1, accent2, new Point(0, 0), new Point(1, 1));
            accentBrush.Freeze();
            accent.Background = accentBrush;
            content.Children.Add(accent);

            Grid header = new Grid();
            header.Margin = new Thickness(0, 0, 0, 13);
            StackPanel headerLeft = new StackPanel();
            headerLeft.Orientation = Orientation.Horizontal;
            Border icon = new Border();
            icon.Width = 29;
            icon.Height = 29;
            icon.CornerRadius = new CornerRadius(9);
            icon.Background = new SolidColorBrush(Color.FromArgb(30, accent1.R, accent1.G, accent1.B));
            TextBlock iconText = new TextBlock();
            iconText.Text = "✦";
            iconText.FontFamily = new FontFamily("Segoe UI Symbol");
            iconText.FontSize = 14;
            iconText.Foreground = new SolidColorBrush(accent2);
            iconText.HorizontalAlignment = HorizontalAlignment.Center;
            iconText.VerticalAlignment = VerticalAlignment.Center;
            icon.Child = iconText;
            headerLeft.Children.Add(icon);
            TextBlock title = new TextBlock();
            title.Text = "检查更新";
            title.FontFamily = new FontFamily("Microsoft YaHei UI");
            title.FontSize = 12;
            title.Foreground = new SolidColorBrush(Color.FromRgb(151, 166, 188));
            title.VerticalAlignment = VerticalAlignment.Center;
            title.Margin = new Thickness(9, 0, 0, 0);
            headerLeft.Children.Add(title);
            header.Children.Add(headerLeft);

            Button close = CreateCloseButton();
            close.HorizontalAlignment = HorizontalAlignment.Right;
            close.VerticalAlignment = VerticalAlignment.Center;
            close.Click += delegate { Close(); };
            header.Children.Add(close);
            content.Children.Add(header);

            _headline = new TextBlock();
            _headline.Text = headline;
            _headline.FontFamily = new FontFamily("Microsoft YaHei UI");
            _headline.FontSize = 23;
            _headline.FontWeight = FontWeights.SemiBold;
            _headline.Foreground = new SolidColorBrush(Color.FromRgb(246, 248, 255));
            _headline.TextWrapping = TextWrapping.Wrap;
            content.Children.Add(_headline);

            _detail = new TextBlock();
            _detail.Text = detail;
            _detail.FontFamily = new FontFamily("Microsoft YaHei UI");
            _detail.FontSize = 11.5;
            _detail.Foreground = new SolidColorBrush(Color.FromRgb(160, 175, 198));
            _detail.TextWrapping = TextWrapping.Wrap;
            _detail.Margin = new Thickness(0, 8, 0, 0);
            content.Children.Add(_detail);

            _notesScroll = new ScrollViewer();
            _notesScroll.MaxHeight = 150;
            _notesScroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            _notesScroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            _notesScroll.Margin = new Thickness(0, 14, 0, 0);
            TextBlock notesText = new TextBlock();
            notesText.Text = notes ?? "";
            notesText.FontFamily = new FontFamily("Microsoft YaHei UI");
            notesText.FontSize = 11;
            notesText.LineHeight = 18;
            notesText.Foreground = new SolidColorBrush(Color.FromRgb(139, 155, 179));
            notesText.TextWrapping = TextWrapping.Wrap;
            _notesScroll.Content = notesText;
            _notesScroll.Visibility = string.IsNullOrWhiteSpace(notes)
                ? Visibility.Collapsed
                : Visibility.Visible;
            content.Children.Add(_notesScroll);

            _progressPanel = new StackPanel();
            _progressPanel.Visibility = Visibility.Collapsed;
            _progressPanel.Margin = new Thickness(0, 18, 0, 0);
            _progressStatus = new TextBlock();
            _progressStatus.FontFamily = new FontFamily("Microsoft YaHei UI");
            _progressStatus.FontSize = 10.5;
            _progressStatus.Foreground = new SolidColorBrush(Color.FromRgb(165, 180, 203));
            _progressStatus.Text = "正在连接更新服务器…";
            _progressPanel.Children.Add(_progressStatus);

            Grid trackHost = new Grid();
            trackHost.Margin = new Thickness(0, 10, 0, 0);
            _progressTrack = new Border();
            _progressTrack.Height = 9;
            _progressTrack.CornerRadius = new CornerRadius(4.5);
            _progressTrack.Background = new SolidColorBrush(Color.FromArgb(28, 255, 255, 255));
            trackHost.Children.Add(_progressTrack);
            _progressFill = new Border();
            _progressFill.Height = 9;
            _progressFill.Width = 0;
            _progressFill.HorizontalAlignment = HorizontalAlignment.Left;
            _progressFill.CornerRadius = new CornerRadius(4.5);
            LinearGradientBrush fillBrush = new LinearGradientBrush(
                accent1, accent2, new Point(0, 0), new Point(1, 0));
            fillBrush.Freeze();
            _progressFill.Background = fillBrush;
            trackHost.Children.Add(_progressFill);
            _progressPanel.Children.Add(trackHost);

            Grid progressLine = new Grid();
            progressLine.Margin = new Thickness(0, 8, 0, 0);
            _progressInfo = new TextBlock();
            _progressInfo.FontFamily = new FontFamily("Microsoft YaHei UI");
            _progressInfo.FontSize = 10;
            _progressInfo.Foreground = new SolidColorBrush(Color.FromRgb(139, 155, 179));
            _progressInfo.Text = "0%";
            progressLine.Children.Add(_progressInfo);
            _progressSpeed = new TextBlock();
            _progressSpeed.FontFamily = new FontFamily("Microsoft YaHei UI");
            _progressSpeed.FontSize = 10;
            _progressSpeed.Foreground = new SolidColorBrush(Color.FromRgb(112, 130, 156));
            _progressSpeed.HorizontalAlignment = HorizontalAlignment.Right;
            _progressSpeed.Text = "";
            progressLine.Children.Add(_progressSpeed);
            _progressPanel.Children.Add(progressLine);
            content.Children.Add(_progressPanel);

            StackPanel buttons = new StackPanel();
            buttons.Orientation = Orientation.Horizontal;
            buttons.HorizontalAlignment = HorizontalAlignment.Right;
            buttons.Margin = new Thickness(0, 22, 0, 0);
            _secondary = CreateActionButton(secondaryText, false, accent1, accent2);
            _secondary.Visibility = string.IsNullOrWhiteSpace(secondaryText)
                ? Visibility.Collapsed
                : Visibility.Visible;
            _secondary.Click += delegate
            {
                if (_downloading && _client != null)
                {
                    CancelDownload();
                }
                Close();
            };
            buttons.Children.Add(_secondary);
            _primary = CreateActionButton(primaryText, true, accent1, accent2);
            _primary.Margin = new Thickness(10, 0, 0, 0);
            _primary.Click += OnPrimaryClick;
            buttons.Children.Add(_primary);
            content.Children.Add(buttons);

            Content = outer;
            Opacity = 0;
            Loaded += OnLoaded;
            Closing += OnClosing;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DoubleAnimation fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180));
            fade.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            BeginAnimation(OpacityProperty, fade);
        }

        private void OnClosing(object sender, CancelEventArgs e)
        {
            if (_downloading && _client != null)
            {
                CancelDownload();
            }
        }

        private void OnPrimaryClick(object sender, RoutedEventArgs e)
        {
            if (_downloading)
            {
                CancelDownload();
                Close();
                return;
            }
            if (!string.IsNullOrWhiteSpace(_downloadUrl))
            {
                StartDownload();
                return;
            }
            if (_retryPrimary)
            {
                _retry = true;
            }
            Close();
        }

        private void StartDownload()
        {
            if (_downloading)
            {
                return;
            }
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                string dir = Path.Combine(Path.GetTempPath(), "SeptemberCountdown", "Updates");
                Directory.CreateDirectory(dir);
                string name = "SeptemberCountdown";
                if (!string.IsNullOrWhiteSpace(_latestVersion))
                {
                    name += "_v" + _latestVersion;
                }
                _setupPath = Path.Combine(dir, name + "_Setup.exe");
                if (File.Exists(_setupPath))
                {
                    File.Delete(_setupPath);
                }

                _downloading = true;
                _headline.Text = "正在下载更新";
                _detail.Text = "安装包会在下载完成后自动打开，不需要跳转浏览器。";
                _notesScroll.Visibility = Visibility.Collapsed;
                _progressPanel.Visibility = Visibility.Visible;
                _progressStatus.Text = "正在连接更新服务器…";
                _progressInfo.Text = "0%";
                _progressSpeed.Text = "";
                _progressFill.Width = 0;
                SetButtonText(_primary, "取消");
                SetButtonText(_secondary, "");
                _secondary.Visibility = Visibility.Collapsed;
                _lastBytes = 0;
                _lastProgressAt = DateTime.Now;

                _client = new WebClient();
                _client.Headers[HttpRequestHeader.UserAgent] = "SeptemberCountdown/2.5.7";
                _client.DownloadProgressChanged += OnDownloadProgress;
                _client.DownloadFileCompleted += OnDownloadCompleted;
                _client.DownloadFileAsync(new Uri(_downloadUrl), _setupPath);
            }
            catch (Exception ex)
            {
                _downloading = false;
                ShowDownloadError(ex.GetBaseException().Message);
            }
        }

        private void OnDownloadProgress(object sender, DownloadProgressChangedEventArgs e)
        {
            if (!_downloading)
            {
                return;
            }
            Dispatcher.BeginInvoke(new Action(delegate
            {
                if (!_downloading)
                {
                    return;
                }
                double fraction = e.TotalBytesToReceive > 0
                    ? e.BytesReceived / (double)e.TotalBytesToReceive
                    : 0;
                _progressStatus.Text = e.TotalBytesToReceive > 0
                    ? "正在下载安装包…"
                    : "正在下载安装包（文件大小未知）…";
                double trackWidth = _progressTrack.ActualWidth > 1
                    ? _progressTrack.ActualWidth
                    : 430;
                _progressFill.Width = Math.Max(0, Math.Min(trackWidth, trackWidth * fraction));
                _progressInfo.Text = e.TotalBytesToReceive > 0
                    ? string.Format("{0:P0} · {1} / {2}",
                        fraction, FormatBytes(e.BytesReceived), FormatBytes(e.TotalBytesToReceive))
                    : FormatBytes(e.BytesReceived);
                double seconds = (DateTime.Now - _lastProgressAt).TotalSeconds;
                if (seconds > 0.25 && e.BytesReceived > _lastBytes)
                {
                    double speed = (e.BytesReceived - _lastBytes) / seconds;
                    _progressSpeed.Text = FormatBytes((long)speed) + "/s";
                    _lastBytes = e.BytesReceived;
                    _lastProgressAt = DateTime.Now;
                }
            }));
        }

        private void OnDownloadCompleted(object sender, AsyncCompletedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(delegate
            {
                _downloading = false;
                if (e.Cancelled)
                {
                    return;
                }
                if (e.Error != null)
                {
                    ShowDownloadError(e.Error.GetBaseException().Message);
                    return;
                }
                try
                {
                    if (!File.Exists(_setupPath) || new FileInfo(_setupPath).Length < 1024)
                    {
                        ShowDownloadError("安装包下载不完整，请重试。");
                        return;
                    }
                    _progressStatus.Text = "下载完成，正在打开安装包…";
                    _progressInfo.Text = "100%";
                    _progressFill.Width = _progressTrack.ActualWidth > 1
                        ? _progressTrack.ActualWidth
                        : 430;
                    SetButtonText(_primary, "正在打开安装包…");
                    _primary.IsEnabled = false;
                    _secondary.Visibility = Visibility.Collapsed;

                    Process.Start(new ProcessStartInfo(_setupPath) { UseShellExecute = true });
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        Application.Current.Shutdown();
                    }), DispatcherPriority.Background);
                }
                catch (Exception ex)
                {
                    ShowDownloadError("安装包启动失败：" + ex.GetBaseException().Message);
                }
            }));
        }

        private void ShowDownloadError(string message)
        {
            _downloading = false;
            _headline.Text = "下载失败";
            _detail.Text = "下载更新时遇到问题，可以重试。";
            _progressPanel.Visibility = Visibility.Collapsed;
            _notesScroll.Visibility = Visibility.Visible;
            (_notesScroll.Content as TextBlock).Text = message ?? "未知错误";
            SetButtonText(_primary, "重试下载");
            SetButtonText(_secondary, "关闭");
            _secondary.Visibility = Visibility.Visible;
        }

        private void CancelDownload()
        {
            _downloading = false;
            try
            {
                if (_client != null)
                {
                    _client.CancelAsync();
                }
            }
            catch
            {
            }
            try
            {
                if (!string.IsNullOrEmpty(_setupPath) && File.Exists(_setupPath))
                {
                    File.Delete(_setupPath);
                }
            }
            catch
            {
            }
        }

        private static string FormatBytes(long bytes)
        {
            if (bytes >= 1024L * 1024L * 1024L)
            {
                return (bytes / (1024.0 * 1024.0 * 1024.0)).ToString("0.00") + " GB";
            }
            if (bytes >= 1024L * 1024L)
            {
                return (bytes / (1024.0 * 1024.0)).ToString("0.00") + " MB";
            }
            if (bytes >= 1024L)
            {
                return (bytes / 1024.0).ToString("0.0") + " KB";
            }
            return bytes + " B";
        }

        private static Button CreateActionButton(string text, bool primary,
            Color accent1, Color accent2)
        {
            Border border = new Border();
            border.CornerRadius = new CornerRadius(10);
            border.Padding = new Thickness(17, 8, 17, 8);
            if (primary)
            {
                LinearGradientBrush brush = new LinearGradientBrush(
                    accent1, accent2, new Point(0, 0), new Point(1, 1));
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
            label.Text = text ?? "";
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
            AutomationProperties.SetName(button, text ?? "");
            return button;
        }

        private static void SetButtonText(Button button, string text)
        {
            Border border = button.Content as Border;
            if (border != null)
            {
                TextBlock label = border.Child as TextBlock;
                if (label != null)
                {
                    label.Text = text ?? "";
                }
                AutomationProperties.SetName(button, text ?? "");
            }
        }

        private static Button CreateCloseButton()
        {
            Button button = new Button();
            button.Width = 27;
            button.Height = 27;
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
