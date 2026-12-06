using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace SeptemberCountdown
{
    internal sealed class RogueEnemy
    {
        internal double X;
        internal double Y;
        internal double Hp;
        internal double MaxHp;
        internal double Speed;
        internal double Damage;
        internal double Radius;
        internal Color Color;
        internal bool Boss;
        internal double HitFlash;
        internal string Sprite;
    }

    internal sealed class RogueProjectile
    {
        internal double X;
        internal double Y;
        internal double PrevX;
        internal double PrevY;
        internal double VX;
        internal double VY;
        internal double Damage;
        internal double Life;
        internal int Pierce;
        internal double Aoe;
        internal Color Color;
        internal bool Crit;
        internal List<RogueEnemy> Hit = new List<RogueEnemy>();
    }

    internal sealed class RogueEffect
    {
        internal double X;
        internal double Y;
        internal double Life;
        internal double MaxLife;
        internal Color Color;
        internal double Radius;
        internal bool Slash;
    }

    internal sealed class RogueArena : FrameworkElement
    {
        private readonly Random _random = new Random();
        private readonly List<RogueEnemy> _enemies = new List<RogueEnemy>();
        private readonly List<RogueProjectile> _projectiles = new List<RogueProjectile>();
        private readonly List<RogueEffect> _effects = new List<RogueEffect>();
        private readonly HashSet<Key> _keys = new HashSet<Key>();
        private readonly Dictionary<RogueSlot, RogueItem> _equipment =
            new Dictionary<RogueSlot, RogueItem>();
        private DispatcherTimer _timer;
        private RogueCharacterDef _character;
        private RogueStats _stats;
        private double _playerX;
        private double _playerY;
        private double _hp;
        private double _attackTimer;
        private double _invuln;
        private double _time;
        private double _hitFlash;
        private int _wave;
        private int _kills;
        private bool _running;
        private bool _paused;
        private bool _gameOver;
        private bool _rewardPending;
        private bool _needsCenter;

        internal event Action<int, List<RogueItem>> WaveCleared;
        internal event Action<int, int> RunEnded;

        internal RogueArena()
        {
            Focusable = true;
            ClipToBounds = true;
            SnapsToDevicePixels = false;
            RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.NearestNeighbor);
            Loaded += delegate
            {
                _timer = new DispatcherTimer(DispatcherPriority.Render);
                _timer.Interval = TimeSpan.FromMilliseconds(33);
                _timer.Tick += delegate { Tick(0.033); };
                _timer.Start();
            };
            Unloaded += delegate
            {
                if (_timer != null)
                {
                    _timer.Stop();
                    _timer = null;
                }
            };
            SizeChanged += delegate
            {
                if (_needsCenter && ActualWidth > 20 && ActualHeight > 20)
                {
                    _playerX = ActualWidth / 2.0;
                    _playerY = ActualHeight / 2.0;
                    _needsCenter = false;
                }
            };
        }

        internal RogueCharacterDef Character
        {
            get { return _character; }
        }

        internal RogueStats Stats
        {
            get { return _stats; }
        }

        internal Dictionary<RogueSlot, RogueItem> Equipment
        {
            get { return _equipment; }
        }

        internal double PlayerHp
        {
            get { return _hp; }
        }

        internal double PlayerMaxHp
        {
            get { return _stats == null ? 1 : _stats.MaxHp; }
        }

        internal int Wave
        {
            get { return _wave; }
        }

        internal int Kills
        {
            get { return _kills; }
        }

        internal bool IsPaused
        {
            get { return _paused; }
        }

        internal bool IsRunning
        {
            get { return _running; }
        }

        internal void StartRun(RogueCharacterDef character)
        {
            _character = character;
            _equipment.Clear();
            _enemies.Clear();
            _projectiles.Clear();
            _effects.Clear();
            _keys.Clear();
            _stats = RogueContent.BuildStats(character, _equipment);
            _hp = _stats.MaxHp;
            double startWidth = ActualWidth > 20 ? ActualWidth : 900;
            double startHeight = ActualHeight > 20 ? ActualHeight : 600;
            _playerX = startWidth / 2.0;
            _playerY = startHeight / 2.0;
            _needsCenter = ActualWidth <= 20 || ActualHeight <= 20;
            _attackTimer = 0;
            _invuln = 1.0;
            _time = 0;
            _hitFlash = 0;
            _wave = 0;
            _kills = 0;
            _gameOver = false;
            _paused = false;
            _rewardPending = false;
            _running = true;
            NextWave();
            InvalidateVisual();
        }

        internal void Stop()
        {
            _running = false;
            _paused = false;
            if (_timer != null)
            {
                _timer.Stop();
                _timer = null;
            }
        }

        internal void SetKey(Key key, bool down)
        {
            if (down)
            {
                _keys.Add(key);
            }
            else
            {
                _keys.Remove(key);
            }
        }

        internal void ClearKeys()
        {
            _keys.Clear();
        }

        internal void TogglePause()
        {
            if (_character == null || _gameOver)
            {
                return;
            }
            _paused = !_paused;
            if (_paused)
            {
                _keys.Clear();
            }
        }

        internal void Resume()
        {
            _paused = false;
        }

        internal void ApplyReward(RogueItem item)
        {
            if (item != null)
            {
                _equipment[item.Slot] = item;
            }
            _stats = RogueContent.BuildStats(_character, _equipment);
            _hp = Math.Min(_stats.MaxHp, _hp + _stats.MaxHp * 0.2);
            _rewardPending = false;
            _running = true;
            NextWave();
            InvalidateVisual();
        }

        internal void SkipReward()
        {
            _rewardPending = false;
            _running = true;
            NextWave();
        }

        private void NextWave()
        {
            _wave++;
            _paused = false;
            _running = true;
            _attackTimer = 0;
            SpawnWave();
        }

        private void SpawnWave()
        {
            int count = Math.Min(42, 4 + _wave * 2);
            bool boss = _wave % 5 == 0;
            if (boss)
            {
                count = Math.Max(7, count / 2);
            }
            for (int i = 0; i < count; i++)
            {
                bool isBoss = boss && i == 0;
                SpawnEnemy(isBoss);
            }
        }

        private void SpawnEnemy(bool boss)
        {
            double width = ActualWidth > 20 ? ActualWidth : 900;
            double height = ActualHeight > 20 ? ActualHeight : 600;
            double x;
            double y;
            int side = _random.Next(4);
            if (side == 0) { x = _random.NextDouble() * width; y = -24; }
            else if (side == 1) { x = width + 24; y = _random.NextDouble() * height; }
            else if (side == 2) { x = _random.NextDouble() * width; y = height + 24; }
            else { x = -24; y = _random.NextDouble() * height; }

            RogueEnemy enemy = new RogueEnemy();
            enemy.X = x;
            enemy.Y = y;
            if (boss)
            {
                enemy.Boss = true;
                enemy.Radius = 34;
                enemy.MaxHp = 240 * (1 + (_wave - 1) * 0.32);
                enemy.Speed = 38 + Math.Min(32, _wave * 1.2);
                enemy.Damage = 18 + _wave * 1.2;
                enemy.Color = Color.FromRgb(252, 238, 10);
            }
            else
            {
                int kind = _random.Next(3);
                if (kind == 0)
                {
                    enemy.Radius = 11;
                    enemy.MaxHp = 22 * (1 + (_wave - 1) * 0.28);
                    enemy.Speed = 82 + Math.Min(50, _wave * 1.8);
                    enemy.Damage = 6 + _wave * 0.5;
                    enemy.Color = Color.FromRgb(0, 240, 255);
                }
                else if (kind == 1)
                {
                    enemy.Radius = 17;
                    enemy.MaxHp = 58 * (1 + (_wave - 1) * 0.30);
                    enemy.Speed = 48 + Math.Min(32, _wave * 1.2);
                    enemy.Damage = 12 + _wave * 0.7;
                    enemy.Color = Color.FromRgb(255, 42, 109);
                }
                else
                {
                    enemy.Radius = 10;
                    enemy.MaxHp = 30 * (1 + (_wave - 1) * 0.28);
                    enemy.Speed = 115 + Math.Min(45, _wave * 2.0);
                    enemy.Damage = 8 + _wave * 0.6;
                    enemy.Color = Color.FromRgb(160, 90, 255);
                }
            }
            enemy.Hp = enemy.MaxHp;
            if (enemy.Boss) enemy.Sprite = "enemy_boss";
            else
            {
                // 与上面的 kind 对应：蝙蝠 / 龟甲 / 蜘蛛
                enemy.Sprite = enemy.Radius > 14 ? "enemy_brute"
                    : (enemy.Speed > 100 ? "enemy_stalker" : "enemy_drone");
            }
            _enemies.Add(enemy);
        }

        private void Tick(double dt)
        {
            if (_timer == null)
            {
                _timer = new DispatcherTimer(DispatcherPriority.Render);
                _timer.Interval = TimeSpan.FromMilliseconds(33);
                _timer.Tick += delegate { Tick(0.033); };
                _timer.Start();
            }
            if (!_running || _paused || _gameOver || _character == null)
            {
                return;
            }

            _time += dt;
            _attackTimer -= dt;
            _invuln = Math.Max(0, _invuln - dt);
            _hitFlash = Math.Max(0, _hitFlash - dt);
            if (_stats.Regen > 0)
            {
                _hp = Math.Min(_stats.MaxHp, _hp + _stats.Regen * dt);
            }

            double dx = 0;
            double dy = 0;
            if (_keys.Contains(Key.A) || _keys.Contains(Key.Left)) dx -= 1;
            if (_keys.Contains(Key.D) || _keys.Contains(Key.Right)) dx += 1;
            if (_keys.Contains(Key.W) || _keys.Contains(Key.Up)) dy -= 1;
            if (_keys.Contains(Key.S) || _keys.Contains(Key.Down)) dy += 1;
            if (dx != 0 || dy != 0)
            {
                double len = Math.Sqrt(dx * dx + dy * dy);
                dx /= len;
                dy /= len;
                _playerX += dx * _stats.Speed * dt;
                _playerY += dy * _stats.Speed * dt;
            }
            _playerX = Math.Max(25, Math.Min(ActualWidth - 25, _playerX));
            _playerY = Math.Max(25, Math.Min(ActualHeight - 25, _playerY));

            for (int i = 0; i < _enemies.Count; i++)
            {
                RogueEnemy enemy = _enemies[i];
                enemy.HitFlash = Math.Max(0, enemy.HitFlash - dt);
                double ex = _playerX - enemy.X;
                double ey = _playerY - enemy.Y;
                double dist = Math.Sqrt(ex * ex + ey * ey);
                if (dist > 1)
                {
                    enemy.X += ex / dist * enemy.Speed * dt;
                    enemy.Y += ey / dist * enemy.Speed * dt;
                }
                if (dist < enemy.Radius + 15 && _invuln <= 0)
                {
                    double damage = Math.Max(1, enemy.Damage - _stats.Armor * 0.7);
                    _hp -= damage;
                    _invuln = 0.62;
                    _hitFlash = 0.18;
                    AddEffect(_playerX, _playerY, Color.FromRgb(255, 42, 109), 34, false);
                    if (_hp <= 0)
                    {
                        _hp = 0;
                        _running = false;
                        _gameOver = true;
                        InvalidateVisual();
                        Action<int, int> ended = RunEnded;
                        if (ended != null) ended(_wave, _kills);
                        return;
                    }
                }
            }

            if (_attackTimer <= 0 && _stats != null)
            {
                RogueEnemy target = NearestEnemy(_stats.Range);
                if (target != null)
                {
                    Attack(target);
                    _attackTimer = _stats.Interval;
                }
            }

            UpdateProjectiles(dt);
            UpdateEffects(dt);

            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                if (_enemies[i].Hp <= 0)
                {
                    _enemies.RemoveAt(i);
                }
            }

            if (_enemies.Count == 0 && !_rewardPending && _running)
            {
                _running = false;
                _rewardPending = true;
                _hp = Math.Min(_stats.MaxHp, _hp + _stats.MaxHp * 0.08);
                List<RogueItem> choices = RogueContent.RollRewards(_random, _wave, 3);
                Action<int, List<RogueItem>> cleared = WaveCleared;
                if (cleared != null) cleared(_wave, choices);
            }
            InvalidateVisual();
        }

        private RogueEnemy NearestEnemy(double range)
        {
            RogueEnemy best = null;
            double bestDist = range * range;
            for (int i = 0; i < _enemies.Count; i++)
            {
                RogueEnemy enemy = _enemies[i];
                if (enemy.Hp <= 0) continue;
                double dx = enemy.X - _playerX;
                double dy = enemy.Y - _playerY;
                double d = dx * dx + dy * dy;
                if (d <= bestDist)
                {
                    bestDist = d;
                    best = enemy;
                }
            }
            return best;
        }

        private void Attack(RogueEnemy target)
        {
            double angle = Math.Atan2(target.Y - _playerY, target.X - _playerX);
            if (_character.Melee)
            {
                AddEffect(_playerX, _playerY, _character.Color, _stats.Range, true);
                for (int i = 0; i < _enemies.Count; i++)
                {
                    RogueEnemy enemy = _enemies[i];
                    double dx = enemy.X - _playerX;
                    double dy = enemy.Y - _playerY;
                    if (dx * dx + dy * dy <= _stats.Range * _stats.Range)
                    {
                        HitEnemy(enemy, _stats.Damage * (enemy == target ? 1.0 : 0.65));
                    }
                }
                return;
            }

            int shots = Math.Max(1, _stats.Projectiles);
            for (int i = 0; i < shots; i++)
            {
                double spread = shots == 1 ? 0 : (i - (shots - 1) / 2.0) * 0.11;
                double a = angle + spread;
                bool crit = _random.NextDouble() <= _stats.Crit;
                double damage = _stats.Damage * (crit ? 1.8 : 1.0);
                RogueProjectile projectile = new RogueProjectile();
                projectile.X = _playerX + Math.Cos(a) * 18;
                projectile.Y = _playerY + Math.Sin(a) * 18;
                projectile.PrevX = projectile.X;
                projectile.PrevY = projectile.Y;
                projectile.VX = Math.Cos(a) * 650;
                projectile.VY = Math.Sin(a) * 650;
                projectile.Damage = damage;
                projectile.Life = 1.25;
                projectile.Pierce = _stats.Pierce;
                projectile.Aoe = _stats.Aoe;
                projectile.Color = crit ? Color.FromRgb(252, 238, 10) : _character.Color;
                projectile.Crit = crit;
                _projectiles.Add(projectile);
            }
        }

        private void UpdateProjectiles(double dt)
        {
            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                RogueProjectile p = _projectiles[i];
                p.Life -= dt;
                p.PrevX = p.X;
                p.PrevY = p.Y;
                p.X += p.VX * dt;
                p.Y += p.VY * dt;
                if (p.Life <= 0 || p.X < -40 || p.Y < -40 || p.X > ActualWidth + 40 || p.Y > ActualHeight + 40)
                {
                    _projectiles.RemoveAt(i);
                    continue;
                }
                bool removed = false;
                for (int j = 0; j < _enemies.Count; j++)
                {
                    RogueEnemy enemy = _enemies[j];
                    if (enemy.Hp <= 0 || p.Hit.Contains(enemy)) continue;
                    double dx = enemy.X - p.X;
                    double dy = enemy.Y - p.Y;
                    if (dx * dx + dy * dy <= (enemy.Radius + 5) * (enemy.Radius + 5))
                    {
                        p.Hit.Add(enemy);
                        HitEnemy(enemy, p.Damage);
                        if (p.Aoe > 0)
                        {
                            AddEffect(p.X, p.Y, p.Color, p.Aoe, false);
                            for (int k = 0; k < _enemies.Count; k++)
                            {
                                RogueEnemy other = _enemies[k];
                                if (other == enemy || other.Hp <= 0) continue;
                                double ox = other.X - p.X;
                                double oy = other.Y - p.Y;
                                if (ox * ox + oy * oy <= p.Aoe * p.Aoe)
                                {
                                    HitEnemy(other, p.Damage * 0.45);
                                }
                            }
                        }
                        if (p.Pierce > 0)
                        {
                            p.Pierce--;
                        }
                        else
                        {
                            _projectiles.RemoveAt(i);
                            removed = true;
                        }
                        break;
                    }
                }
                if (removed) continue;
            }
        }

        private void HitEnemy(RogueEnemy enemy, double damage)
        {
            enemy.Hp -= damage;
            enemy.HitFlash = 0.12;
            AddEffect(enemy.X, enemy.Y, enemy.Color, enemy.Radius + 10, false);
            if (_stats.Lifesteal > 0)
            {
                _hp = Math.Min(_stats.MaxHp, _hp + damage * _stats.Lifesteal);
            }
            if (enemy.Hp <= 0)
            {
                _kills++;
                AddEffect(enemy.X, enemy.Y, enemy.Color, enemy.Radius * 2.2, false);
            }
        }

        private void AddEffect(double x, double y, Color color, double radius, bool slash)
        {
            RogueEffect effect = new RogueEffect();
            effect.X = x;
            effect.Y = y;
            effect.Life = slash ? 0.22 : 0.32;
            effect.MaxLife = effect.Life;
            effect.Color = color;
            effect.Radius = radius;
            effect.Slash = slash;
            _effects.Add(effect);
        }

        private void UpdateEffects(double dt)
        {
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                _effects[i].Life -= dt;
                if (_effects[i].Life <= 0) _effects.RemoveAt(i);
            }
        }

        private static void contextDrawSprite(DrawingContext dc, ImageSource sprite,
            double x, double y, double size)
        {
            dc.DrawImage(sprite, new Rect(x - size / 2, y - size / 2, size, size));
        }

        protected override void OnRender(DrawingContext dc)
        {
            double width = ActualWidth;
            double height = ActualHeight;
            if (width < 20 || height < 20) return;

            LinearGradientBrush bg = new LinearGradientBrush();
            bg.StartPoint = new Point(0, 0);
            bg.EndPoint = new Point(1, 1);
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(4, 6, 12), 0));
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(14, 7, 23), 0.55));
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(3, 12, 15), 1));
            bg.Freeze();
            dc.DrawRectangle(bg, null, new Rect(0, 0, width, height));

            Pen grid = new Pen(new SolidColorBrush(Color.FromArgb(18, 0, 240, 255)), 1);
            grid.Freeze();
            for (double x = 0; x < width; x += 42)
                dc.DrawLine(grid, new Point(x, 0), new Point(x, height));
            for (double y = 0; y < height; y += 42)
                dc.DrawLine(grid, new Point(0, y), new Point(width, y));

            Pen border = new Pen(new SolidColorBrush(Color.FromArgb(70, 252, 238, 10)), 1.5);
            border.Freeze();
            dc.DrawRectangle(null, border, new Rect(1, 1, width - 2, height - 2));

            // 目标指示线
            RogueEnemy target = NearestEnemy(2000);
            if (target != null && _character != null)
            {
                Pen aim = new Pen(new SolidColorBrush(Color.FromArgb(38, _character.Color.R,
                    _character.Color.G, _character.Color.B)), 1);
                aim.Freeze();
                dc.DrawLine(aim, new Point(_playerX, _playerY), new Point(target.X, target.Y));
            }

            for (int i = 0; i < _effects.Count; i++)
            {
                RogueEffect effect = _effects[i];
                double alpha = Math.Max(0, effect.Life / effect.MaxLife);
                double radius = effect.Slash ? effect.Radius : effect.Radius * (1.4 - alpha * 0.4);
                Pen pen = new Pen(new SolidColorBrush(Color.FromArgb((byte)(alpha * 180),
                    effect.Color.R, effect.Color.G, effect.Color.B)), effect.Slash ? 3 : 1.5);
                pen.Freeze();
                if (effect.Slash)
                {
                    dc.DrawEllipse(null, pen, new Point(effect.X, effect.Y), radius, radius);
                }
                else
                {
                    dc.DrawEllipse(null, pen, new Point(effect.X, effect.Y), radius, radius);
                }
            }

            for (int i = 0; i < _enemies.Count; i++)
            {
                RogueEnemy enemy = _enemies[i];
                Color color = enemy.HitFlash > 0 ? Colors.White : enemy.Color;
                SolidColorBrush glow = new SolidColorBrush(Color.FromArgb(35, color.R, color.G, color.B));
                glow.Freeze();
                dc.DrawEllipse(glow, null, new Point(enemy.X, enemy.Y), enemy.Radius * 2.4, enemy.Radius * 2.4);
                ImageSource enemySprite = RogueSprites.Get(enemy.Sprite);
                if (enemySprite != null)
                {
                    double size = enemy.Boss ? 76 : (enemy.Radius > 14 ? 46 : 30);
                    contextDrawSprite(dc, enemySprite, enemy.X, enemy.Y, size);
                }
                else
                {
                    SolidColorBrush body = new SolidColorBrush(Color.FromArgb(220, color.R, color.G, color.B));
                    body.Freeze();
                    dc.DrawEllipse(body, null, new Point(enemy.X, enemy.Y), enemy.Radius, enemy.Radius);
                }
                if (enemy.Hp < enemy.MaxHp)
                {
                    double w = enemy.Radius * 2.2;
                    dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(160, 0, 0, 0)), null,
                        new Rect(enemy.X - w / 2, enemy.Y - enemy.Radius - 10, w, 3));
                    dc.DrawRectangle(new SolidColorBrush(color), null,
                        new Rect(enemy.X - w / 2, enemy.Y - enemy.Radius - 10,
                            w * Math.Max(0, enemy.Hp / enemy.MaxHp), 3));
                }
            }

            for (int i = 0; i < _projectiles.Count; i++)
            {
                RogueProjectile p = _projectiles[i];
                SolidColorBrush trail = new SolidColorBrush(Color.FromArgb(180, p.Color.R, p.Color.G, p.Color.B));
                trail.Freeze();
                Pen pen = new Pen(trail, p.Crit ? 3 : 2);
                pen.Freeze();
                dc.DrawLine(pen, new Point(p.PrevX, p.PrevY), new Point(p.X, p.Y));
                SolidColorBrush core = new SolidColorBrush(Colors.White);
                core.Freeze();
                dc.DrawEllipse(core, null, new Point(p.X, p.Y), p.Crit ? 3 : 2, p.Crit ? 3 : 2);
            }

            if (_character != null)
            {
                Color c = _character.Color;
                SolidColorBrush aura = new SolidColorBrush(Color.FromArgb(35, c.R, c.G, c.B));
                aura.Freeze();
                dc.DrawEllipse(aura, null, new Point(_playerX, _playerY), 34, 34);
                ImageSource hero = RogueSprites.Get(_character.Sprite);
                if (hero != null)
                {
                    contextDrawSprite(dc, hero, _playerX, _playerY, 44);
                }
                else
                {
                    SolidColorBrush body = new SolidColorBrush(_hitFlash > 0
                        ? Colors.White : Color.FromRgb(240, 250, 255));
                    body.Freeze();
                    Pen ring = new Pen(new SolidColorBrush(c), 2.2);
                    ring.Freeze();
                    dc.DrawEllipse(body, ring, new Point(_playerX, _playerY), 13, 13);
                }
                if (target != null)
                {
                    double angle = Math.Atan2(target.Y - _playerY, target.X - _playerX);
                    Point p1 = new Point(_playerX + Math.Cos(angle) * 12,
                        _playerY + Math.Sin(angle) * 12);
                    Point p2 = new Point(_playerX + Math.Cos(angle) * 24,
                        _playerY + Math.Sin(angle) * 24);
                    Pen aim = new Pen(new SolidColorBrush(c), 2);
                    aim.Freeze();
                    dc.DrawLine(aim, p1, p2);
                }
            }
        }
    }
}
