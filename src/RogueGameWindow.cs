using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Threading;

namespace SeptemberCountdown
{
    internal sealed class RogueGameWindow : Window
    {
        private readonly AppSettings _settings;
        private readonly Window _owner;
        private readonly RogueArena _arena;
        private readonly Grid _root;
        private readonly Grid _startOverlay;
        private readonly Grid _rewardOverlay;
        private readonly Grid _gameOverOverlay;
        private readonly Grid _pauseOverlay;
        private readonly Grid _hud;
        private readonly TextBlock _hpText;
        private readonly Border _hpFill;
        private readonly TextBlock _waveText;
        private readonly TextBlock _killsText;
        private readonly TextBlock _charText;
        private readonly TextBlock _statsText;
        private TextBlock _rewardTitle;
        private UniformGrid _rewardCards;
        private TextBlock _gameOverInfo;
        private readonly Dictionary<RogueSlot, TextBlock> _slotTexts =
            new Dictionary<RogueSlot, TextBlock>();
        private readonly Dictionary<RogueSlot, Border> _slotBorders =
            new Dictionary<RogueSlot, Border>();
        private readonly DispatcherTimer _hudTimer;
        private bool _dragging;
        private Point _dragOffset;

        internal RogueGameWindow(AppSettings settings, Window owner)
        {
            _settings = settings;
            _owner = owner;
            Title = "无尽试炼 - 九月倒计时";
            Width = 1060;
            Height = 740;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            Background = new SolidColorBrush(Color.FromRgb(4, 6, 12));
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ShowInTaskbar = false;
            Owner = owner;

            _root = new Grid();
            Content = _root;

            _arena = new RogueArena();
            _arena.Margin = new Thickness(12, 62, 12, 12);
            _root.Children.Add(_arena);
            _arena.WaveCleared += ShowReward;
            _arena.RunEnded += ShowGameOver;
            _arena.PreviewKeyDown += delegate { };
            _arena.Focusable = true;

            Grid header = BuildHeader();
            _root.Children.Add(header);

            _hud = new Grid();
            _hud.Margin = new Thickness(28, 82, 28, 32);
            _hud.IsHitTestVisible = false;
            _hud.Visibility = Visibility.Collapsed;

            Border statsPanel = new Border();
            statsPanel.HorizontalAlignment = HorizontalAlignment.Left;
            statsPanel.VerticalAlignment = VerticalAlignment.Top;
            statsPanel.Width = 300;
            statsPanel.Padding = new Thickness(14, 11, 14, 12);
            statsPanel.Background = new SolidColorBrush(Color.FromArgb(170, 4, 8, 14));
            statsPanel.BorderBrush = new SolidColorBrush(Color.FromArgb(95, 252, 238, 10));
            statsPanel.BorderThickness = new Thickness(1);
            StackPanel statsStack = new StackPanel();
            _charText = MakeText("RONIN // 赤刃", 12, FontWeights.Bold,
                Color.FromRgb(252, 238, 10));
            statsStack.Children.Add(_charText);
            Grid hpRow = new Grid();
            hpRow.Margin = new Thickness(0, 7, 0, 0);
            Border hpTrack = new Border();
            hpTrack.Height = 8;
            hpTrack.Background = new SolidColorBrush(Color.FromArgb(70, 255, 255, 255));
            hpRow.Children.Add(hpTrack);
            _hpFill = new Border();
            _hpFill.Height = 8;
            _hpFill.HorizontalAlignment = HorizontalAlignment.Left;
            _hpFill.Background = new LinearGradientBrush(
                Color.FromRgb(255, 42, 109), Color.FromRgb(252, 238, 10),
                new Point(0, 0), new Point(1, 0));
            hpRow.Children.Add(_hpFill);
            statsStack.Children.Add(hpRow);
            _hpText = MakeText("150 / 150", 9, FontWeights.Normal,
                Color.FromRgb(200, 215, 225));
            _hpText.Margin = new Thickness(0, 4, 0, 0);
            statsStack.Children.Add(_hpText);
            Grid waveRow = new Grid();
            waveRow.Margin = new Thickness(0, 7, 0, 0);
            _waveText = MakeText("WAVE 01", 11, FontWeights.Bold,
                Color.FromRgb(0, 240, 255));
            waveRow.Children.Add(_waveText);
            _killsText = MakeText("KILLS 0", 9, FontWeights.Normal,
                Color.FromRgb(175, 192, 205));
            _killsText.HorizontalAlignment = HorizontalAlignment.Right;
            waveRow.Children.Add(_killsText);
            statsStack.Children.Add(waveRow);
            statsPanel.Child = statsStack;
            _hud.Children.Add(statsPanel);

            Border loadoutPanel = new Border();
            loadoutPanel.HorizontalAlignment = HorizontalAlignment.Right;
            loadoutPanel.VerticalAlignment = VerticalAlignment.Top;
            loadoutPanel.Width = 300;
            loadoutPanel.Padding = new Thickness(14, 11, 14, 12);
            loadoutPanel.Background = new SolidColorBrush(Color.FromArgb(170, 4, 8, 14));
            loadoutPanel.BorderBrush = new SolidColorBrush(Color.FromArgb(95, 0, 240, 255));
            loadoutPanel.BorderThickness = new Thickness(1);
            StackPanel loadout = new StackPanel();
            loadout.Children.Add(MakeText("LOADOUT // 装备 · 旅伴 ×2", 10, FontWeights.Bold,
                Color.FromRgb(0, 240, 255)));
            AddSlot(loadout, RogueSlot.Weapon, "武器");
            AddSlot(loadout, RogueSlot.Armor, "护甲");
            AddSlot(loadout, RogueSlot.Relic, "义体");
            _statsText = MakeText("", 8.5, FontWeights.Normal,
                Color.FromRgb(168, 186, 200));
            _statsText.Margin = new Thickness(0, 7, 0, 0);
            _statsText.TextWrapping = TextWrapping.Wrap;
            loadout.Children.Add(_statsText);
            loadoutPanel.Child = loadout;
            _hud.Children.Add(loadoutPanel);

            TextBlock controls = MakeText("WASD / 方向键移动   ·   自动攻击   ·   ESC 暂停",
                9, FontWeights.Normal, Color.FromRgb(135, 155, 170));
            controls.HorizontalAlignment = HorizontalAlignment.Center;
            controls.VerticalAlignment = VerticalAlignment.Bottom;
            _hud.Children.Add(controls);
            _root.Children.Add(_hud);

            _startOverlay = BuildStartOverlay();
            _rewardOverlay = BuildRewardOverlay();
            _pauseOverlay = BuildPauseOverlay();
            _gameOverOverlay = BuildGameOverOverlay();
            _root.Children.Add(_startOverlay);
            _root.Children.Add(_rewardOverlay);
            _root.Children.Add(_pauseOverlay);
            _root.Children.Add(_gameOverOverlay);

            _hudTimer = new DispatcherTimer();
            _hudTimer.Interval = TimeSpan.FromMilliseconds(100);
            _hudTimer.Tick += delegate { UpdateHud(); };
            _hudTimer.Start();

            PreviewKeyDown += OnPreviewKeyDown;
            PreviewKeyUp += OnPreviewKeyUp;
            Closed += delegate
            {
                _hudTimer.Stop();
                _arena.Stop();
            };
        }

        private Grid BuildHeader()
        {
            Grid header = new Grid();
            header.Height = 56;
            header.VerticalAlignment = VerticalAlignment.Top;
            header.Background = new SolidColorBrush(Color.FromRgb(7, 10, 18));
            header.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ChangedButton == MouseButton.Left)
                {
                    _dragging = true;
                    _dragOffset = e.GetPosition(this);
                    CaptureMouse();
                }
            };
            header.MouseMove += delegate(object s, MouseEventArgs e)
            {
                if (_dragging && e.LeftButton == MouseButtonState.Pressed)
                {
                    Point p = e.GetPosition(this);
                    Left += p.X - _dragOffset.X;
                    Top += p.Y - _dragOffset.Y;
                }
            };
            header.MouseLeftButtonUp += delegate
            {
                _dragging = false;
                ReleaseMouseCapture();
            };

            TextBlock title = MakeText("无尽试炼  //  ROGUE PROTOCOL", 13, FontWeights.Bold,
                Color.FromRgb(252, 238, 10));
            title.Margin = new Thickness(22, 0, 0, 0);
            title.VerticalAlignment = VerticalAlignment.Center;
            header.Children.Add(title);

            Border close = new Border();
            close.Width = 32;
            close.Height = 28;
            close.HorizontalAlignment = HorizontalAlignment.Right;
            close.VerticalAlignment = VerticalAlignment.Center;
            close.Margin = new Thickness(0, 0, 18, 0);
            close.Cursor = Cursors.Hand;
            close.Background = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255));
            close.Child = MakeText("×", 17, FontWeights.Normal, Colors.White);
            ((TextBlock)close.Child).HorizontalAlignment = HorizontalAlignment.Center;
            ((TextBlock)close.Child).VerticalAlignment = VerticalAlignment.Center;
            close.MouseLeftButtonUp += delegate { Close(); };
            header.Children.Add(close);
            return header;
        }

        private void AddSlot(StackPanel loadout, RogueSlot slot, string label)
        {
            Border border = new Border();
            border.Margin = new Thickness(0, 6, 0, 0);
            border.Padding = new Thickness(8, 5, 8, 5);
            border.Background = new SolidColorBrush(Color.FromArgb(45, 255, 255, 255));
            border.BorderThickness = new Thickness(1);
            border.BorderBrush = new SolidColorBrush(Color.FromArgb(35, 255, 255, 255));
            TextBlock text = MakeText(label + " // 空", 9, FontWeights.Normal,
                Color.FromRgb(150, 170, 185));
            border.Child = text;
            loadout.Children.Add(border);
            _slotTexts[slot] = text;
            _slotBorders[slot] = border;
        }

        private Grid BuildStartOverlay()
        {
            Grid overlay = new Grid();
            overlay.Background = new SolidColorBrush(Color.FromArgb(242, 3, 5, 10));
            Border panel = new Border();
            panel.Width = 930;
            panel.Padding = new Thickness(30, 24, 30, 28);
            panel.Background = new SolidColorBrush(Color.FromArgb(235, 6, 9, 16));
            panel.BorderBrush = new SolidColorBrush(Color.FromArgb(110, 252, 238, 10));
            panel.BorderThickness = new Thickness(1);
            panel.HorizontalAlignment = HorizontalAlignment.Center;
            panel.VerticalAlignment = VerticalAlignment.Center;
            panel.Effect = new DropShadowEffect
            {
                BlurRadius = 30, ShadowDepth = 0, Opacity = 0.8,
                Color = Colors.Black
            };
            StackPanel stack = new StackPanel();
            TextBlock title = MakeText("无尽试炼", 30, FontWeights.Bold,
                Color.FromRgb(252, 238, 10));
            title.HorizontalAlignment = HorizontalAlignment.Center;
            stack.Children.Add(title);
            TextBlock subtitle = MakeText("ENDLESS TRIAL // 选择角色，旅伴会跟随你进入无尽波次", 10,
                FontWeights.Normal, Color.FromRgb(0, 240, 255));
            subtitle.HorizontalAlignment = HorizontalAlignment.Center;
            subtitle.Margin = new Thickness(0, 7, 0, 0);
            stack.Children.Add(subtitle);
            TextBlock best = MakeText("最高波次  " + Math.Max(0, _settings.RogueBestWave),
                9, FontWeights.Normal, Color.FromRgb(165, 185, 200));
            best.HorizontalAlignment = HorizontalAlignment.Center;
            best.Margin = new Thickness(0, 5, 0, 0);
            stack.Children.Add(best);

            UniformGrid cards = new UniformGrid();
            cards.Columns = 3;
            cards.Margin = new Thickness(0, 22, 0, 0);
            for (int i = 0; i < RogueContent.Characters.Length; i++)
            {
                RogueCharacterDef ch = RogueContent.Characters[i];
                cards.Children.Add(CreateCharacterCard(ch));
            }
            stack.Children.Add(cards);
            TextBlock hint = MakeText("WASD / 方向键移动，自动攻击最近敌人   ·   ESC 退出", 9,
                FontWeights.Normal, Color.FromRgb(135, 155, 170));
            hint.HorizontalAlignment = HorizontalAlignment.Center;
            hint.Margin = new Thickness(0, 18, 0, 0);
            stack.Children.Add(hint);
            panel.Child = stack;
            overlay.Children.Add(panel);

            Border close = new Border();
            close.Width = 32;
            close.Height = 28;
            close.HorizontalAlignment = HorizontalAlignment.Right;
            close.VerticalAlignment = VerticalAlignment.Top;
            close.Margin = new Thickness(0, 14, 18, 0);
            close.Background = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255));
            close.Cursor = Cursors.Hand;
            TextBlock closeText = MakeText("×", 17, FontWeights.Normal, Colors.White);
            closeText.HorizontalAlignment = HorizontalAlignment.Center;
            closeText.VerticalAlignment = VerticalAlignment.Center;
            close.Child = closeText;
            close.MouseLeftButtonUp += delegate { Close(); };
            overlay.Children.Add(close);
            return overlay;
        }

        private Border CreateCharacterCard(RogueCharacterDef ch)
        {
            Border card = new Border();
            card.Margin = new Thickness(7, 0, 7, 0);
            card.Padding = new Thickness(14, 14, 14, 14);
            card.Background = new SolidColorBrush(Color.FromArgb(160, 6, 10, 18));
            card.BorderBrush = new SolidColorBrush(Color.FromArgb(150, ch.Color.R,
                ch.Color.G, ch.Color.B));
            card.BorderThickness = new Thickness(1);
            card.Cursor = Cursors.Hand;
            StackPanel stack = new StackPanel();
            stack.Children.Add(MakeText(ch.Code, 9, FontWeights.Bold, ch.Color));
            Image portrait = CreateSprite(ch.Sprite, 64);
            portrait.HorizontalAlignment = HorizontalAlignment.Left;
            portrait.Margin = new Thickness(0, 7, 0, 0);
            stack.Children.Add(portrait);
            stack.Children.Add(MakeText(ch.Name, 23, FontWeights.Bold, Colors.White));
            TextBlock desc = MakeText(ch.Description, 9, FontWeights.Normal,
                Color.FromRgb(170, 190, 205));
            desc.Margin = new Thickness(0, 7, 0, 0);
            desc.TextWrapping = TextWrapping.Wrap;
            stack.Children.Add(desc);
            TextBlock stats = MakeText(
                "HP " + ch.MaxHp.ToString("0") + "  //  DMG " + ch.Damage.ToString("0.#") +
                "\nRATE " + ch.Interval.ToString("0.00") + "s  //  RANGE " +
                ch.Range.ToString("0"), 9, FontWeights.Normal,
                Color.FromRgb(220, 230, 235));
            stats.Margin = new Thickness(0, 11, 0, 0);
            stack.Children.Add(stats);
            TextBlock passive = MakeText(ch.Passive, 8.5, FontWeights.Normal,
                Color.FromRgb(150, 165, 180));
            passive.TextWrapping = TextWrapping.Wrap;
            passive.Margin = new Thickness(0, 9, 0, 0);
            stack.Children.Add(passive);
            TextBlock enter = MakeText("ENTER // 开始", 8.5, FontWeights.Bold,
                Color.FromRgb(252, 238, 10));
            enter.Margin = new Thickness(0, 14, 0, 0);
            stack.Children.Add(enter);
            card.Child = stack;
            card.MouseLeftButtonUp += delegate { StartCharacter(ch); };
            return card;
        }

        private Grid BuildRewardOverlay()
        {
            Grid overlay = new Grid();
            overlay.Background = new SolidColorBrush(Color.FromArgb(235, 3, 5, 10));
            overlay.Visibility = Visibility.Collapsed;
            Border panel = new Border();
            panel.Width = 880;
            panel.Padding = new Thickness(26, 22, 26, 24);
            panel.Background = new SolidColorBrush(Color.FromArgb(240, 6, 9, 16));
            panel.BorderBrush = new SolidColorBrush(Color.FromArgb(110, 0, 240, 255));
            panel.BorderThickness = new Thickness(1);
            panel.HorizontalAlignment = HorizontalAlignment.Center;
            panel.VerticalAlignment = VerticalAlignment.Center;
            StackPanel stack = new StackPanel();
            _rewardTitle = MakeText("WAVE CLEARED", 24, FontWeights.Bold,
                Color.FromRgb(252, 238, 10));
            _rewardTitle.HorizontalAlignment = HorizontalAlignment.Center;
            stack.Children.Add(_rewardTitle);
            TextBlock sub = MakeText("选择一件装备；同栏位会替换", 9,
                FontWeights.Normal, Color.FromRgb(0, 240, 255));
            sub.HorizontalAlignment = HorizontalAlignment.Center;
            sub.Margin = new Thickness(0, 5, 0, 0);
            stack.Children.Add(sub);
            _rewardCards = new UniformGrid();
            _rewardCards.Columns = 3;
            _rewardCards.Margin = new Thickness(0, 20, 0, 0);
            stack.Children.Add(_rewardCards);
            Border skip = CreateButton("跳过奖励", Color.FromRgb(150, 170, 185));
            skip.HorizontalAlignment = HorizontalAlignment.Center;
            skip.Margin = new Thickness(0, 18, 0, 0);
            skip.MouseLeftButtonUp += delegate
            {
                _rewardOverlay.Visibility = Visibility.Collapsed;
                _arena.SkipReward();
                _hud.Visibility = Visibility.Visible;
            };
            stack.Children.Add(skip);
            panel.Child = stack;
            overlay.Children.Add(panel);
            return overlay;
        }

        private Grid BuildPauseOverlay()
        {
            Grid overlay = new Grid();
            overlay.Background = new SolidColorBrush(Color.FromArgb(210, 3, 5, 10));
            overlay.Visibility = Visibility.Collapsed;
            Border panel = new Border();
            panel.Width = 360;
            panel.Padding = new Thickness(26, 22, 26, 24);
            panel.Background = new SolidColorBrush(Color.FromArgb(245, 6, 9, 16));
            panel.BorderBrush = new SolidColorBrush(Color.FromArgb(110, 252, 238, 10));
            panel.BorderThickness = new Thickness(1);
            panel.HorizontalAlignment = HorizontalAlignment.Center;
            panel.VerticalAlignment = VerticalAlignment.Center;
            StackPanel stack = new StackPanel();
            TextBlock title = MakeText("PAUSED // 已暂停", 19, FontWeights.Bold,
                Color.FromRgb(252, 238, 10));
            title.HorizontalAlignment = HorizontalAlignment.Center;
            stack.Children.Add(title);
            Border resume = CreateButton("继续", Color.FromRgb(0, 240, 255));
            resume.Margin = new Thickness(0, 18, 0, 0);
            resume.MouseLeftButtonUp += delegate
            {
                _pauseOverlay.Visibility = Visibility.Collapsed;
                _arena.Resume();
            };
            stack.Children.Add(resume);
            Border exit = CreateButton("退出试炼", Color.FromRgb(255, 42, 109));
            exit.Margin = new Thickness(0, 8, 0, 0);
            exit.MouseLeftButtonUp += delegate { Close(); };
            stack.Children.Add(exit);
            panel.Child = stack;
            overlay.Children.Add(panel);
            return overlay;
        }

        private Grid BuildGameOverOverlay()
        {
            Grid overlay = new Grid();
            overlay.Background = new SolidColorBrush(Color.FromArgb(240, 3, 5, 10));
            overlay.Visibility = Visibility.Collapsed;
            Border panel = new Border();
            panel.Width = 480;
            panel.Padding = new Thickness(28, 24, 28, 26);
            panel.Background = new SolidColorBrush(Color.FromArgb(245, 6, 9, 16));
            panel.BorderBrush = new SolidColorBrush(Color.FromArgb(120, 255, 42, 109));
            panel.BorderThickness = new Thickness(1);
            panel.HorizontalAlignment = HorizontalAlignment.Center;
            panel.VerticalAlignment = VerticalAlignment.Center;
            StackPanel stack = new StackPanel();
            TextBlock title = MakeText("RUN ENDED", 26, FontWeights.Bold,
                Color.FromRgb(255, 42, 109));
            title.HorizontalAlignment = HorizontalAlignment.Center;
            stack.Children.Add(title);
            _gameOverInfo = MakeText("", 11, FontWeights.Normal, Colors.White);
            _gameOverInfo.HorizontalAlignment = HorizontalAlignment.Center;
            _gameOverInfo.Margin = new Thickness(0, 14, 0, 0);
            _gameOverInfo.TextAlignment = TextAlignment.Center;
            stack.Children.Add(_gameOverInfo);
            Border restart = CreateButton("再来一局", Color.FromRgb(0, 240, 255));
            restart.Margin = new Thickness(0, 20, 0, 0);
            restart.MouseLeftButtonUp += delegate { ShowStart(); };
            stack.Children.Add(restart);
            Border exit = CreateButton("退出试炼", Color.FromRgb(252, 238, 10));
            exit.Margin = new Thickness(0, 8, 0, 0);
            exit.MouseLeftButtonUp += delegate { Close(); };
            stack.Children.Add(exit);
            panel.Child = stack;
            overlay.Children.Add(panel);
            return overlay;
        }

        private Border CreateButton(string text, Color color)
        {
            Border border = new Border();
            border.Width = 200;
            border.Padding = new Thickness(12, 9, 12, 9);
            border.HorizontalAlignment = HorizontalAlignment.Center;
            border.Background = new SolidColorBrush(Color.FromArgb(35, color.R, color.G, color.B));
            border.BorderBrush = new SolidColorBrush(Color.FromArgb(180, color.R, color.G, color.B));
            border.BorderThickness = new Thickness(1);
            border.Cursor = Cursors.Hand;
            TextBlock label = MakeText(text, 10.5, FontWeights.Bold, color);
            label.HorizontalAlignment = HorizontalAlignment.Center;
            border.Child = label;
            return border;
        }

        private static Image CreateSprite(string name, double size)
        {
            Image image = new Image();
            image.Source = RogueSprites.Get(name);
            image.Width = size;
            image.Height = size;
            image.Stretch = Stretch.Uniform;
            RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.NearestNeighbor);
            return image;
        }

        private static TextBlock MakeText(string text, double size, FontWeight weight, Color color)
        {
            TextBlock block = new TextBlock();
            block.Text = text;
            block.FontFamily = new FontFamily("Microsoft YaHei UI, Segoe UI");
            block.FontSize = size;
            block.FontWeight = weight;
            block.Foreground = new SolidColorBrush(color);
            return block;
        }

        private void StartCharacter(RogueCharacterDef ch)
        {
            _startOverlay.Visibility = Visibility.Collapsed;
            _rewardOverlay.Visibility = Visibility.Collapsed;
            _gameOverOverlay.Visibility = Visibility.Collapsed;
            _pauseOverlay.Visibility = Visibility.Collapsed;
            _hud.Visibility = Visibility.Visible;
            _arena.UpdateLayout();
            _arena.StartRun(ch);
            _arena.Focus();
            Focus();
        }

        private void ShowStart()
        {
            _arena.Stop();
            _startOverlay.Visibility = Visibility.Visible;
            _rewardOverlay.Visibility = Visibility.Collapsed;
            _gameOverOverlay.Visibility = Visibility.Collapsed;
            _pauseOverlay.Visibility = Visibility.Collapsed;
            _hud.Visibility = Visibility.Collapsed;
            _arena.ClearKeys();
        }

        private void ShowReward(int wave, List<RogueItem> items)
        {
            _hud.Visibility = Visibility.Visible;
            _rewardTitle.Text = "WAVE " + wave.ToString("00") + " CLEARED";
            _rewardCards.Children.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                RogueItem item = items[i];
                _rewardCards.Children.Add(CreateRewardCard(item));
            }
            _rewardOverlay.Visibility = Visibility.Visible;
        }

        private Border CreateRewardCard(RogueItem item)
        {
            Border card = new Border();
            card.Margin = new Thickness(7, 0, 7, 0);
            card.Padding = new Thickness(13, 13, 13, 14);
            card.Background = new SolidColorBrush(Color.FromArgb(170, 6, 10, 18));
            card.BorderBrush = new SolidColorBrush(item.RarityColor);
            card.BorderThickness = new Thickness(1.5);
            card.Cursor = Cursors.Hand;
            StackPanel stack = new StackPanel();
            stack.Children.Add(MakeText(item.RarityName + " // " + item.SlotName,
                8.5, FontWeights.Bold, item.RarityColor));
            Image icon = CreateSprite(item.Icon, 35);
            icon.HorizontalAlignment = HorizontalAlignment.Left;
            icon.Margin = new Thickness(0, 7, 0, 0);
            stack.Children.Add(icon);
            TextBlock name = MakeText(item.Name, 15, FontWeights.Bold, Colors.White);
            name.Margin = new Thickness(0, 7, 0, 0);
            stack.Children.Add(name);
            TextBlock desc = MakeText(item.Description, 9, FontWeights.Normal,
                Color.FromRgb(190, 208, 218));
            desc.TextWrapping = TextWrapping.Wrap;
            desc.Margin = new Thickness(0, 9, 0, 0);
            stack.Children.Add(desc);
            stack.Children.Add(MakeText("点击装备", 8.5, FontWeights.Normal,
                Color.FromRgb(140, 160, 175)));
            card.Child = stack;
            card.MouseLeftButtonUp += delegate
            {
                _rewardOverlay.Visibility = Visibility.Collapsed;
                _arena.ApplyReward(item);
                _hud.Visibility = Visibility.Visible;
            };
            return card;
        }

        private void ShowGameOver(int wave, int kills)
        {
            if (wave > _settings.RogueBestWave)
            {
                _settings.RogueBestWave = wave;
                _settings.Save();
            }
            _gameOverInfo.Text = "WAVE " + wave.ToString("00") + "  //  KILLS " +
                kills.ToString("00") + "\nBEST WAVE " +
                _settings.RogueBestWave.ToString("00");
            _gameOverOverlay.Visibility = Visibility.Visible;
            _hud.Visibility = Visibility.Collapsed;
        }

        private void UpdateHud()
        {
            if (_arena == null || _arena.Stats == null)
            {
                return;
            }
            RogueStats stats = _arena.Stats;
            double ratio = Math.Max(0, Math.Min(1, _arena.PlayerHp / Math.Max(1, stats.MaxHp)));
            _hpFill.Width = 258 * ratio;
            _hpText.Text = Math.Ceiling(_arena.PlayerHp) + " / " + Math.Round(stats.MaxHp) +
                "   //   ARMOR " + stats.Armor.ToString("0.#");
            _waveText.Text = "WAVE " + _arena.Wave.ToString("00");
            _killsText.Text = "KILLS " + _arena.Kills.ToString("00");
            _charText.Text = _arena.Character.Code + " // " + _arena.Character.Name;
            _statsText.Text = "DMG " + stats.Damage.ToString("0.#") + "  //  RATE " +
                stats.Interval.ToString("0.00") + "s\nCRIT " + (stats.Crit * 100).ToString("0") +
                "%  //  SPEED " + stats.Speed.ToString("0") + "\nPROJ " + stats.Projectiles +
                "  //  LIFESTEAL " + (stats.Lifesteal * 100).ToString("0") + "%";

            for (int i = 0; i < 3; i++)
            {
                RogueSlot slot = (RogueSlot)i;
                RogueItem item;
                if (_arena.Equipment.TryGetValue(slot, out item) && item != null)
                {
                    _slotTexts[slot].Text = item.SlotName + " // " + item.Name;
                    _slotTexts[slot].Foreground = new SolidColorBrush(item.RarityColor);
                    _slotBorders[slot].BorderBrush = new SolidColorBrush(item.RarityColor);
                }
                else
                {
                    _slotTexts[slot].Text = (slot == RogueSlot.Weapon ? "武器" :
                        (slot == RogueSlot.Armor ? "护甲" : "义体")) + " // 空";
                    _slotTexts[slot].Foreground = new SolidColorBrush(Color.FromRgb(150, 170, 185));
                    _slotBorders[slot].BorderBrush = new SolidColorBrush(Color.FromArgb(35, 255, 255, 255));
                }
            }
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                if (_startOverlay.Visibility == Visibility.Visible ||
                    _gameOverOverlay.Visibility == Visibility.Visible)
                {
                    Close();
                    e.Handled = true;
                    return;
                }
                if (_rewardOverlay.Visibility == Visibility.Visible)
                {
                    e.Handled = true;
                    return;
                }
                if (_pauseOverlay.Visibility == Visibility.Visible)
                {
                    _pauseOverlay.Visibility = Visibility.Collapsed;
                    _arena.Resume();
                }
                else
                {
                    _arena.TogglePause();
                    _pauseOverlay.Visibility = _arena.IsPaused
                        ? Visibility.Visible : Visibility.Collapsed;
                }
                e.Handled = true;
                return;
            }
            if (_hud.Visibility == Visibility.Visible &&
                _startOverlay.Visibility != Visibility.Visible &&
                _rewardOverlay.Visibility != Visibility.Visible &&
                _pauseOverlay.Visibility != Visibility.Visible &&
                _gameOverOverlay.Visibility != Visibility.Visible)
            {
                _arena.SetKey(e.Key, true);
            }
        }

        private void OnPreviewKeyUp(object sender, KeyEventArgs e)
        {
            _arena.SetKey(e.Key, false);
        }
    }
}
