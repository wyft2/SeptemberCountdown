using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace SeptemberCountdown
{
    internal sealed class StarWindow : Window
    {
        private readonly AppSettings _settings;
        private readonly Point _ownerCenterScreen;
        private readonly Color _accent1;
        private readonly Color _accent2;
        private readonly Color _nebula1;
        private readonly Color _nebula2;
        private readonly Color _nebula3;
        private readonly Color _nebula4;
        private readonly NebulaProfile _nebulaProfile;
        private readonly bool _showNebula;
        private readonly string _starQuality;
        private readonly int _starFps;
        private readonly TranslateTransform _contentShift = new TranslateTransform();
        private readonly ScaleTransform _contentScale = new ScaleTransform(0.92, 0.92);
        private readonly ScaleTransform _skyScale = new ScaleTransform(0.92, 0.92);
        private TextBlock _nameText;
        private TextBlock _daysText;
        private TextBlock _hoursText;
        private TextBlock _minutesText;
        private TextBlock _secondsText;
        private StackPanel _secondsGroup;
        private TextBlock _hintText;
        private Grid _contentGrid;
        private Starfield _starfield;
        private GalaxyRing _galaxyRing;
        private ScaleTransform _galaxyScale = new ScaleTransform(0.9, 0.9);
        private FrameworkElement _clockPanel;
        private TextBlock _clockDate;
        private TextBlock _clockWeekday;
        private readonly List<ClockGlyph> _clockGlyphs = new List<ClockGlyph>();
        private DispatcherTimer _timer;
        private DispatcherTimer _clockWriteTimer;
        private DispatcherTimer _clockRevealTimer;
        private bool _clockWritten;
        private bool _closed;

        private sealed class ClockGlyph
        {
            public TextBlock Block;
            public RectangleGeometry Clip;
            public double FullWidth;
            public double Height;
        }

        internal StarWindow(AppSettings settings, Window owner, Point ownerCenterScreen,
            Color accent1, Color accent2, Color nebula1, Color nebula2, Color nebula3, Color nebula4,
            NebulaProfile nebulaProfile, bool showNebula, string starQuality, int starFps)
        {
            _settings = settings;
            _ownerCenterScreen = ownerCenterScreen;
            _accent1 = accent1;
            _accent2 = accent2;
            _nebula1 = nebula1;
            _nebula2 = nebula2;
            _nebula3 = nebula3;
            _nebula4 = nebula4;
            _nebulaProfile = nebulaProfile;
            _showNebula = showNebula;
            _starQuality = starQuality;
            _starFps = starFps;

            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = false;
            ShowInTaskbar = false;
            Topmost = true;
            Background = Brushes.Black;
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
            _starfield = new Starfield(_accent1, _accent2, _nebula1, _nebula2, _nebula3, _showNebula,
                _starQuality, _starFps);
            _starfield.RenderTransform = _skyScale;
            _starfield.RenderTransformOrigin = new Point(0.5, 0.5);
            _starfield.Opacity = 0;
            root.Children.Add(_starfield);

            if (_showNebula)
            {
                _galaxyRing = new GalaxyRing(_nebulaProfile, _starQuality, _starFps);
                _galaxyRing.RenderTransform = _galaxyScale;
                _galaxyRing.RenderTransformOrigin = new Point(0.5, 0.5);
                _galaxyRing.Opacity = 0;
                root.Children.Add(_galaxyRing);
            }

            Grid content = new Grid();
            _contentGrid = content;
            content.Width = 680;
            content.Height = 300;
            content.HorizontalAlignment = HorizontalAlignment.Center;
            content.VerticalAlignment = VerticalAlignment.Center;
            content.RenderTransformOrigin = new Point(0.5, 0.5);
            TransformGroup transforms = new TransformGroup();
            transforms.Children.Add(_contentScale);
            transforms.Children.Add(_contentShift);
            content.RenderTransform = transforms;
            content.Opacity = 0;

            StackPanel stack = new StackPanel();
            stack.HorizontalAlignment = HorizontalAlignment.Center;
            stack.VerticalAlignment = VerticalAlignment.Center;

            _nameText = CreateText(_settings.Name, 20, FontWeights.SemiBold,
                Color.FromRgb(247, 249, 255), 14, 1);
            _nameText.HorizontalAlignment = HorizontalAlignment.Center;
            _nameText.TextAlignment = TextAlignment.Center;
            _nameText.MaxWidth = 620;
            _nameText.TextTrimming = TextTrimming.CharacterEllipsis;
            stack.Children.Add(_nameText);

            StackPanel daysRow = new StackPanel();
            daysRow.Orientation = Orientation.Horizontal;
            daysRow.HorizontalAlignment = HorizontalAlignment.Center;
            daysRow.Margin = new Thickness(0, 6, 0, 0);

            _daysText = CreateText("0", 84, FontWeights.SemiBold,
                Color.FromRgb(248, 250, 255), 24, 2);
            _daysText.LineHeight = 88;
            _daysText.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
            Typography.SetNumeralAlignment(_daysText, FontNumeralAlignment.Tabular);
            daysRow.Children.Add(_daysText);

            StackPanel dayUnit = new StackPanel();
            dayUnit.VerticalAlignment = VerticalAlignment.Bottom;
            dayUnit.Margin = new Thickness(12, 0, 0, 17);
            TextBlock day = CreateText("天", 15, FontWeights.SemiBold,
                Color.FromRgb(235, 241, 250), 8, 1);
            TextBlock daysCaption = CreateText("D A Y S", 7.5, FontWeights.Normal,
                Color.FromRgb(197, 210, 228), 6, 1);
            daysCaption.Margin = new Thickness(0, 3, 0, 0);
            dayUnit.Children.Add(day);
            dayUnit.Children.Add(daysCaption);
            daysRow.Children.Add(dayUnit);
            stack.Children.Add(daysRow);

            StackPanel clockRow = new StackPanel();
            clockRow.Orientation = Orientation.Horizontal;
            clockRow.HorizontalAlignment = HorizontalAlignment.Center;
            clockRow.Margin = new Thickness(0, -3, 0, 0);

            _hoursText = CreateText("00", 36, FontWeights.SemiBold,
                Color.FromRgb(235, 241, 250), 14, 1);
            _hoursText.VerticalAlignment = VerticalAlignment.Center;
            clockRow.Children.Add(_hoursText);
            clockRow.Children.Add(CreateColon());
            _minutesText = CreateText("00", 36, FontWeights.SemiBold,
                Color.FromRgb(235, 241, 250), 14, 1);
            _minutesText.VerticalAlignment = VerticalAlignment.Center;
            clockRow.Children.Add(_minutesText);

            _secondsGroup = new StackPanel();
            _secondsGroup.Orientation = Orientation.Horizontal;
            _secondsGroup.Children.Add(CreateColon());
            _secondsText = CreateText("00", 36, FontWeights.SemiBold,
                _accent1, 14, 1);
            _secondsText.VerticalAlignment = VerticalAlignment.Center;
            _secondsGroup.Children.Add(_secondsText);
            clockRow.Children.Add(_secondsGroup);
            stack.Children.Add(clockRow);

            content.Children.Add(stack);

            _hintText = CreateText("点击任意位置退出星空模式", 10, FontWeights.Normal,
                Color.FromRgb(150, 170, 205), 0, 0);
            _hintText.HorizontalAlignment = HorizontalAlignment.Center;
            _hintText.VerticalAlignment = VerticalAlignment.Bottom;
            _hintText.Margin = new Thickness(0, 0, 0, 30);
            _hintText.Opacity = 0;
            content.Children.Add(_hintText);

            root.Children.Add(content);
            _clockPanel = BuildClockPanel();
            root.Children.Add(_clockPanel);
            Content = root;
        }

        private FrameworkElement BuildClockPanel()
        {
            StackPanel clock = new StackPanel();
            clock.HorizontalAlignment = HorizontalAlignment.Right;
            clock.VerticalAlignment = VerticalAlignment.Top;
            clock.Margin = new Thickness(0, 48, 72, 0);
            clock.Opacity = 0;

            Border line = new Border();
            line.Width = 44;
            line.Height = 2;
            line.HorizontalAlignment = HorizontalAlignment.Right;
            line.Margin = new Thickness(0, 0, 0, 9);
            LinearGradientBrush lineBrush = new LinearGradientBrush();
            lineBrush.StartPoint = new Point(0, 0);
            lineBrush.EndPoint = new Point(1, 0);
            lineBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, _accent1.R, _accent1.G, _accent1.B), 0));
            lineBrush.GradientStops.Add(new GradientStop(_accent1, 0.45));
            lineBrush.GradientStops.Add(new GradientStop(_accent2, 1));
            line.Background = lineBrush;
            clock.Children.Add(line);

            TextBlock label = CreateClockText("S Y S T E M   T I M E", 8.5, FontWeights.SemiBold,
                Lighten(_accent2, 0.25));
            label.HorizontalAlignment = HorizontalAlignment.Right;
            label.Opacity = 0.88;
            clock.Children.Add(label);

            StackPanel timeRow = new StackPanel();
            timeRow.Orientation = Orientation.Horizontal;
            timeRow.HorizontalAlignment = HorizontalAlignment.Right;
            timeRow.Margin = new Thickness(0, 2, 0, 0);

            string mainPlaceholder = "00:00";
            for (int i = 0; i < mainPlaceholder.Length; i++)
            {
                AddClockGlyph(timeRow, mainPlaceholder[i], 58, Color.FromRgb(245, 248, 255), false);
            }
            for (int i = 0; i < 2; i++)
            {
                AddClockGlyph(timeRow, '0', 32, Lighten(_accent2, 0.22), true);
            }
            clock.Children.Add(timeRow);

            StackPanel dateRow = new StackPanel();
            dateRow.Orientation = Orientation.Horizontal;
            dateRow.HorizontalAlignment = HorizontalAlignment.Right;
            dateRow.Margin = new Thickness(0, 3, 0, 0);
            _clockDate = CreateClockText("0000.00.00", 17, FontWeights.Normal,
                Color.FromRgb(180, 194, 218));
            _clockDate.FontFamily = CreatePinyonFont();
            _clockDate.VerticalAlignment = VerticalAlignment.Center;
            dateRow.Children.Add(_clockDate);
            _clockWeekday = CreateClockText("· 周五", 10, FontWeights.Normal,
                Color.FromRgb(150, 168, 195));
            _clockWeekday.Margin = new Thickness(7, 2, 0, 0);
            _clockWeekday.VerticalAlignment = VerticalAlignment.Bottom;
            dateRow.Children.Add(_clockWeekday);
            clock.Children.Add(dateRow);

            return clock;
        }

        private static FontFamily CreatePinyonFont()
        {
            // 安装包会把字体装到当前用户字体目录，启动时也会检查一次；
            // 这里优先使用系统已注册的字体族，避免 WPF 对 pack URI 的兼容差异。
            return new FontFamily("Pinyon Script");
        }

        private void AddClockGlyph(StackPanel row, char c, double size, Color color, bool seconds)
        {
            TextBlock block = CreateClockText(c.ToString(), size, FontWeights.Normal, color);
            block.FontFamily = CreatePinyonFont();
            if (seconds)
            {
                block.Margin = new Thickness(_clockGlyphs.Count >= 5 && _clockGlyphs.Count == 5
                    ? 8 : 1, 0, 0, 8);
                block.VerticalAlignment = VerticalAlignment.Bottom;
            }
            RectangleGeometry clip = new RectangleGeometry(new Rect(0, 0, 0, size * 1.7));
            block.Clip = clip;
            block.Opacity = 0;
            _clockGlyphs.Add(new ClockGlyph
            {
                Block = block,
                Clip = clip,
                Height = size * 1.7
            });
            row.Children.Add(block);
        }

        private void AnimateClockWriting()
        {
            if (_clockWritten || _clockGlyphs.Count == 0)
            {
                return;
            }
            _clockWritten = true;
            UpdateLayout();
            for (int i = 0; i < _clockGlyphs.Count; i++)
            {
                ClockGlyph glyph = _clockGlyphs[i];
                glyph.FullWidth = glyph.Block.ActualWidth > 1
                    ? glyph.Block.ActualWidth
                    : glyph.Block.FontSize * 0.52;
                glyph.Height = glyph.Block.ActualHeight + glyph.Block.FontSize * 0.3;
                glyph.Clip.Rect = new Rect(0, 0, 0, glyph.Height);
                glyph.Block.Opacity = 0;
            }

            for (int i = 0; i < _clockGlyphs.Count; i++)
            {
                ClockGlyph glyph = _clockGlyphs[i];
                TimeSpan begin = TimeSpan.FromMilliseconds(740 + i * 72);
                RectAnimation reveal = new RectAnimation(
                    new Rect(0, 0, 0, glyph.Height),
                    new Rect(0, 0, glyph.FullWidth, glyph.Height),
                    TimeSpan.FromMilliseconds(210));
                reveal.BeginTime = begin;
                reveal.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                reveal.FillBehavior = FillBehavior.HoldEnd;
                ClockGlyph captured = glyph;
                reveal.Completed += delegate
                {
                    captured.Clip.BeginAnimation(RectangleGeometry.RectProperty, null);
                    captured.Block.BeginAnimation(OpacityProperty, null);
                    captured.Block.Clip = null;
                    captured.Block.Opacity = 1;
                };
                glyph.Clip.BeginAnimation(RectangleGeometry.RectProperty, reveal);

                DoubleAnimation appear = new DoubleAnimation(0, 1,
                    TimeSpan.FromMilliseconds(120));
                appear.BeginTime = begin;
                glyph.Block.BeginAnimation(OpacityProperty, appear);
            }

            // 兜底：书写结束后彻底移除每个字符的裁剪，避免数字变宽时被旧裁剪宽度切掉。
            _clockRevealTimer = new DispatcherTimer();
            _clockRevealTimer.Interval = TimeSpan.FromMilliseconds(1900);
            _clockRevealTimer.Tick += delegate
            {
                _clockRevealTimer.Stop();
                for (int i = 0; i < _clockGlyphs.Count; i++)
                {
                    ClockGlyph item = _clockGlyphs[i];
                    item.Clip.BeginAnimation(RectangleGeometry.RectProperty, null);
                    item.Block.BeginAnimation(OpacityProperty, null);
                    item.Block.Clip = null;
                    item.Block.Opacity = 1;
                }
            };
            _clockRevealTimer.Start();
        }

        private static TextBlock CreateClockText(string text, double size, FontWeight weight,
            Color color)
        {
            TextBlock block = new TextBlock();
            block.Text = text;
            block.FontFamily = new FontFamily("Bahnschrift Light, Bahnschrift, Segoe UI Light");
            block.FontSize = size;
            block.FontWeight = weight;
            block.Foreground = new SolidColorBrush(color);
            TextOptions.SetTextFormattingMode(block, TextFormattingMode.Display);
            TextOptions.SetTextRenderingMode(block, TextRenderingMode.Grayscale);
            DropShadowEffect shadow = new DropShadowEffect();
            shadow.BlurRadius = 16;
            shadow.ShadowDepth = 2;
            shadow.Direction = 270;
            shadow.Color = Color.FromArgb(220, 0, 0, 0);
            shadow.Opacity = 0.85;
            block.Effect = shadow;
            return block;
        }

        private static Color Lighten(Color color, double amount)
        {
            int r = (int)Math.Min(255, color.R + (255 - color.R) * amount);
            int g = (int)Math.Min(255, color.G + (255 - color.G) * amount);
            int b = (int)Math.Min(255, color.B + (255 - color.B) * amount);
            return Color.FromRgb((byte)r, (byte)g, (byte)b);
        }

        private static TextBlock CreateText(string text, double size, FontWeight weight,
            Color color, double shadowBlur, double shadowDepth)
        {
            TextBlock block = new TextBlock();
            block.Text = text;
            block.FontFamily = new FontFamily("Segoe UI Variable Display, Segoe UI, Microsoft YaHei UI");
            block.FontSize = size;
            block.FontWeight = weight;
            block.Foreground = new SolidColorBrush(color);
            TextOptions.SetTextFormattingMode(block, TextFormattingMode.Display);
            TextOptions.SetTextRenderingMode(block, TextRenderingMode.Grayscale);
            if (shadowBlur > 0)
            {
                DropShadowEffect shadow = new DropShadowEffect();
                shadow.BlurRadius = shadowBlur;
                shadow.ShadowDepth = shadowDepth;
                shadow.Direction = 270;
                shadow.Color = Color.FromArgb(220, 0, 0, 0);
                shadow.Opacity = 0.85;
                block.Effect = shadow;
            }
            return block;
        }

        private TextBlock CreateColon()
        {
            TextBlock colon = CreateText(":", 30, FontWeights.Normal,
                Color.FromRgb(200, 214, 234), 7, 1);
            colon.Margin = new Thickness(5, 0, 5, 2);
            colon.VerticalAlignment = VerticalAlignment.Center;
            return colon;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            UpdateLayout();

            Point start = PointFromScreen(_ownerCenterScreen);
            Point center = new Point(ActualWidth / 2.0, ActualHeight / 2.0);
            _contentShift.X = start.X - center.X;
            _contentShift.Y = start.Y - center.Y;

            DoubleAnimation windowFade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(220));
            windowFade.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            BeginAnimation(OpacityProperty, windowFade);

            DoubleAnimation skyFade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(850));
            skyFade.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            _starfield.BeginAnimation(OpacityProperty, skyFade);

            DoubleAnimation skyScaleX = new DoubleAnimation(0.92, 1, TimeSpan.FromMilliseconds(950));
            skyScaleX.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            _skyScale.BeginAnimation(ScaleTransform.ScaleXProperty, skyScaleX);
            _skyScale.BeginAnimation(ScaleTransform.ScaleYProperty, skyScaleX);

            if (_galaxyRing != null)
            {
                DoubleAnimation ringFade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(1000));
                ringFade.BeginTime = TimeSpan.FromMilliseconds(180);
                ringFade.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                _galaxyRing.BeginAnimation(OpacityProperty, ringFade);

                DoubleAnimation ringScale = new DoubleAnimation(0.9, 1, TimeSpan.FromMilliseconds(1200));
                ringScale.BeginTime = TimeSpan.FromMilliseconds(120);
                ringScale.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                _galaxyScale.BeginAnimation(ScaleTransform.ScaleXProperty, ringScale);
                _galaxyScale.BeginAnimation(ScaleTransform.ScaleYProperty, ringScale);
            }

            DoubleAnimation clockFade = new DoubleAnimation(0, 0.96, TimeSpan.FromMilliseconds(650));
            clockFade.BeginTime = TimeSpan.FromMilliseconds(650);
            clockFade.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            _clockPanel.BeginAnimation(OpacityProperty, clockFade);
            _clockWriteTimer = new DispatcherTimer(DispatcherPriority.Background);
            _clockWriteTimer.Interval = TimeSpan.FromMilliseconds(620);
            _clockWriteTimer.Tick += delegate
            {
                _clockWriteTimer.Stop();
                AnimateClockWriting();
            };
            _clockWriteTimer.Start();

            DoubleAnimation contentFade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(700));
            contentFade.BeginTime = TimeSpan.FromMilliseconds(80);
            contentFade.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            _contentGrid.BeginAnimation(OpacityProperty, contentFade);

            DoubleAnimation moveX = new DoubleAnimation(_contentShift.X, 0,
                TimeSpan.FromMilliseconds(900));
            moveX.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            DoubleAnimation moveY = new DoubleAnimation(_contentShift.Y, 0,
                TimeSpan.FromMilliseconds(900));
            moveY.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            _contentShift.BeginAnimation(TranslateTransform.XProperty, moveX);
            _contentShift.BeginAnimation(TranslateTransform.YProperty, moveY);

            DoubleAnimation scaleX = new DoubleAnimation(0.92, 1, TimeSpan.FromMilliseconds(900));
            scaleX.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            _contentScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleX);
            _contentScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleX);

            DoubleAnimation hintFade = new DoubleAnimation(0, 0.7, TimeSpan.FromMilliseconds(500));
            hintFade.BeginTime = TimeSpan.FromMilliseconds(1100);
            _hintText.BeginAnimation(OpacityProperty, hintFade);

            _timer = new DispatcherTimer(DispatcherPriority.Background);
            _timer.Interval = TimeSpan.FromMilliseconds(250);
            _timer.Tick += delegate { UpdateCountdown(); };
            _timer.Start();
            UpdateCountdown();

            Activate();
            Focus();
        }

        private void UpdateCountdown()
        {
            DateTime target = _settings.GetTarget();
            TimeSpan remaining = target - DateTime.Now;
            bool ended = remaining.TotalSeconds <= 0;
            long totalSeconds = ended ? 0 : (long)Math.Floor(remaining.TotalSeconds);
            int days = (int)(totalSeconds / 86400);
            int hours = (int)((totalSeconds % 86400) / 3600);
            int minutes = (int)((totalSeconds % 3600) / 60);
            int seconds = (int)(totalSeconds % 60);

            _daysText.Text = days.ToString(CultureInfo.InvariantCulture);
            _hoursText.Text = hours.ToString("00", CultureInfo.InvariantCulture);
            _minutesText.Text = minutes.ToString("00", CultureInfo.InvariantCulture);
            _secondsText.Text = seconds.ToString("00", CultureInfo.InvariantCulture);
            _secondsGroup.Visibility = _settings.ShowSeconds ? Visibility.Visible : Visibility.Collapsed;
            _nameText.Text = _settings.Name;
            UpdateSystemClock();
        }

        private void UpdateSystemClock()
        {
            DateTime now = DateTime.Now;
            string main = now.ToString("HH:mm", CultureInfo.InvariantCulture);
            string seconds = now.ToString("ss", CultureInfo.InvariantCulture);
            string text = main + seconds;
            for (int i = 0; i < _clockGlyphs.Count && i < text.Length; i++)
            {
                if (_clockGlyphs[i].Block.Text != text[i].ToString())
                {
                    _clockGlyphs[i].Block.Text = text[i].ToString();
                }
            }
            _clockDate.Text = now.ToString("yyyy.MM.dd", CultureInfo.InvariantCulture);
            _clockWeekday.Text = "· " + WeekdayName(now.DayOfWeek);
        }

        private static string WeekdayName(DayOfWeek day)
        {
            switch (day)
            {
                case DayOfWeek.Monday: return "周一";
                case DayOfWeek.Tuesday: return "周二";
                case DayOfWeek.Wednesday: return "周三";
                case DayOfWeek.Thursday: return "周四";
                case DayOfWeek.Friday: return "周五";
                case DayOfWeek.Saturday: return "周六";
                default: return "周日";
            }
        }

        private void OnPreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            ExitStarMode();
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape || e.Key == Key.Space || e.Key == Key.Enter)
            {
                ExitStarMode();
                e.Handled = true;
            }
        }

        private void ExitStarMode()
        {
            if (_closed)
            {
                return;
            }
            _closed = true;
            if (_timer != null)
            {
                _timer.Stop();
            }
            DoubleAnimation fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(180));
            fade.Completed += delegate
            {
                try
                {
                    Close();
                }
                catch
                {
                }
            };
            BeginAnimation(OpacityProperty, fade);
        }

        private void OnClosed(object sender, EventArgs e)
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer = null;
            }
            if (_clockWriteTimer != null)
            {
                _clockWriteTimer.Stop();
            }
            if (_clockRevealTimer != null)
            {
                _clockRevealTimer.Stop();
            }
        }
    }
}
