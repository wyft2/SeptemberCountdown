using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace SeptemberCountdown
{
    internal sealed class SettingsWindow : Window
    {
        private readonly Window _ownerWindow;
        private readonly Grid _root;
        private readonly Border _panel;
        private readonly FrameworkElement _eggOverlay;
        private readonly Action _onCancelOrClose;
        private readonly Action _onEscapeEgg;
        private bool _allowRealClose;
        private bool _fadingOut;

        internal SettingsWindow(
            Window owner,
            ResourceDictionary resources,
            Border settingsPanel,
            FrameworkElement eggToast,
            FrameworkElement eggOverlay,
            Action onCancelOrClose,
            Action onEscapeEgg)
        {
            _ownerWindow = owner;
            _panel = settingsPanel;
            _eggOverlay = eggOverlay;
            _onCancelOrClose = onCancelOrClose;
            _onEscapeEgg = onEscapeEgg;

            Title = "设置 - 九月倒计时";
            Width = 736;
            Height = 680;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            WindowStartupLocation = WindowStartupLocation.Manual;

            _root = new Grid();
            _root.Margin = new Thickness(18);
            if (resources != null)
            {
                _root.Resources = resources;
            }

            SettingsBackdrop backdrop = new SettingsBackdrop();
            _root.Children.Add(backdrop);

            if (_panel != null)
            {
                _panel.Width = double.NaN;
                _panel.HorizontalAlignment = HorizontalAlignment.Stretch;
                _panel.CornerRadius = new CornerRadius(24);
                _panel.BorderThickness = new Thickness(1);
                LinearGradientBrush panelBorder = new LinearGradientBrush(
                    Color.FromArgb(105, 167, 139, 250), Color.FromArgb(55, 34, 211, 238),
                    new Point(0, 0), new Point(1, 1));
                panelBorder.Freeze();
                _panel.BorderBrush = panelBorder;

                DropShadowEffect shadow = new DropShadowEffect();
                shadow.BlurRadius = 24;
                shadow.ShadowDepth = 4;
                shadow.Direction = 270;
                shadow.Color = Color.FromRgb(0, 0, 0);
                shadow.Opacity = 0.65;
                _panel.Effect = shadow;

                Grid innerGrid = _panel.Child as Grid;
                if (innerGrid != null)
                {
                    // 顶部星轨是第 0 个元素，不能再按 Children[0] 找标题栏；
                    // 必须找 Row=0 的 Grid，否则拖动事件会落在 2px 星轨上。
                    Grid headerGrid = null;
                    for (int i = 0; i < innerGrid.Children.Count; i++)
                    {
                        Grid candidate = innerGrid.Children[i] as Grid;
                        if (candidate != null && Grid.GetRow(candidate) == 0)
                        {
                            headerGrid = candidate;
                            break;
                        }
                    }
                    if (headerGrid != null)
                    {
                        headerGrid.MouseLeftButtonDown += OnHeaderMouseLeftButtonDown;
                        headerGrid.Background = Brushes.Transparent;
                        headerGrid.Cursor = Cursors.SizeAll;
                    }
                }
                if (innerGrid != null)
                {
                    SettingsBackdrop innerBackdrop = new SettingsBackdrop();
                    innerBackdrop.Opacity = 0.48;
                    Grid.SetRowSpan(innerBackdrop, 3);
                    Panel.SetZIndex(innerBackdrop, -1);
                    innerGrid.Children.Insert(0, innerBackdrop);
                }

                _root.Children.Add(_panel);
            }

            if (eggToast != null)
            {
                _root.Children.Add(eggToast);
            }

            if (_eggOverlay != null)
            {
                Border eggClip = new Border();
                eggClip.CornerRadius = new CornerRadius(24);
                eggClip.ClipToBounds = true;
                eggClip.Child = _eggOverlay;
                _root.Children.Add(eggClip);
            }

            Content = _root;
            Opacity = 0;

            SourceInitialized += OnSourceInitialized;
            PreviewKeyDown += OnPreviewKeyDown;
            Closing += OnClosing;
        }

        private void OnSourceInitialized(object sender, EventArgs e)
        {
            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            NativeMethods.ClearWindowBorder(hwnd);
            if (_ownerWindow != null)
            {
                Topmost = _ownerWindow.Topmost;
                NativeMethods.SetTopmost(hwnd, _ownerWindow.Topmost);
            }
        }

        private void OnHeaderMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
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

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                if (_eggOverlay != null && _eggOverlay.Visibility == Visibility.Visible)
                {
                    if (_onEscapeEgg != null)
                    {
                        _onEscapeEgg();
                    }
                }
                else if (_onCancelOrClose != null)
                {
                    _onCancelOrClose();
                }
                e.Handled = true;
            }
        }

        private void OnClosing(object sender, CancelEventArgs e)
        {
            if (_allowRealClose)
            {
                return;
            }
            e.Cancel = true;
            if (_onCancelOrClose != null)
            {
                _onCancelOrClose();
            }
        }

        internal void PlaceNearOwner(Window owner)
        {
            if (owner == null)
            {
                return;
            }

            Rect workArea = SystemParameters.WorkArea;
            double ownerRight = owner.Left + owner.ActualWidth;
            double ownerLeft = owner.Left;
            double ownerCenterY = owner.Top + owner.ActualHeight / 2.0;

            double targetLeft;
            if (ownerRight + 16 + Width <= workArea.Right)
            {
                targetLeft = ownerRight + 16;
            }
            else if (ownerLeft - 16 - Width >= workArea.Left)
            {
                targetLeft = ownerLeft - 16 - Width;
            }
            else
            {
                targetLeft = owner.Left + (owner.ActualWidth - Width) / 2.0;
            }

            double targetTop = ownerCenterY - Height / 2.0;
            Left = Math.Max(workArea.Left + 8, Math.Min(targetLeft, workArea.Right - Width - 8));
            Top = Math.Max(workArea.Top + 8, Math.Min(targetTop, workArea.Bottom - Height - 8));

            Topmost = owner.Topmost;
            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd != IntPtr.Zero)
            {
                NativeMethods.SetTopmost(hwnd, owner.Topmost);
            }
        }

        private void EnsureOwner()
        {
            if (Owner == null && _ownerWindow != null && _ownerWindow.IsVisible)
            {
                try
                {
                    Owner = _ownerWindow;
                }
                catch
                {
                }
            }
        }

        internal void FadeIn()
        {
            EnsureOwner();
            _fadingOut = false;
            BeginAnimation(OpacityProperty, null);
            Opacity = 0;
            Show();
            Activate();
            DoubleAnimation fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180));
            fade.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            BeginAnimation(OpacityProperty, fade);
        }

        internal void FadeOut()
        {
            if (_fadingOut || !IsVisible)
            {
                return;
            }
            _fadingOut = true;
            DoubleAnimation fade = new DoubleAnimation(Opacity, 0, TimeSpan.FromMilliseconds(140));
            fade.Completed += delegate
            {
                _fadingOut = false;
                BeginAnimation(OpacityProperty, null);
                Hide();
            };
            BeginAnimation(OpacityProperty, fade);
        }

        internal void ForceClose()
        {
            _allowRealClose = true;
            try
            {
                Close();
            }
            catch
            {
            }
        }
    }
}
