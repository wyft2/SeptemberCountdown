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
        internal double VX;
        internal double VY;
        internal double KnockTime;
        internal double Phase;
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

    internal sealed class RogueCompanion
    {
        internal double X;
        internal double Y;
        internal double Phase;
        internal double FireTimer;
        internal string Sprite;
        internal Color Color;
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
        private readonly List<RogueCompanion> _companions = new List<RogueCompanion>();
        private RogueCompanion _travelerA;
        private RogueCompanion _travelerB;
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
            if (_travelerA == null)
            {
                _travelerA = new RogueCompanion
                {
                    Sprite = "item_relic",
                    Color = Color.FromRgb(64, 255, 180),
                    Phase = 0.4
                };
                _travelerB = new RogueCompanion
                {
                    Sprite = "enemy_drone",
                    Color = Color.FromRgb(0, 240, 255),
                    Phase = 2.2
                };
                _companions.Add(_travelerA);
                _companions.Add(_travelerB);
            }
            _travelerA.X = _playerX - 48;
            _travelerA.Y = _playerY + 12;
            _travelerB.X = _playerX + 48;
            _travelerB.Y = _playerY + 12;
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
            enemy.Phase = _random.NextDouble() * Math.PI * 2;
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
            UpdateCompanions(dt);

            for (int i = 0; i < _enemies.Count; i++)
            {
                RogueEnemy enemy = _enemies[i];
                enemy.HitFlash = Math.Max(0, enemy.HitFlash - dt);
                if (enemy.KnockTime > 0)
                {
                    enemy.KnockTime -= dt;
                    enemy.X += enemy.VX * dt;
                    enemy.Y += enemy.VY * dt;
                    enemy.VX *= 0.88;
                    enemy.VY *= 0.88;
                }
                else
                {
                    double ex = _playerX - enemy.X;
                    double ey = _playerY - enemy.Y;
                    double chaseDist = Math.Sqrt(ex * ex + ey * ey);
                    if (chaseDist > 1)
                    {
                        enemy.X += ex / chaseDist * enemy.Speed * dt;
                        enemy.Y += ey / chaseDist * enemy.Speed * dt;
                    }
                }
                enemy.X = Math.Max(18, Math.Min(ActualWidth - 18, enemy.X));
                enemy.Y = Math.Max(30, Math.Min(ActualHeight - 12, enemy.Y));
                double ex2 = _playerX - enemy.X;
                double ey2 = _playerY - enemy.Y;
                double dist = Math.Sqrt(ex2 * ex2 + ey2 * ey2);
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
                        HitEnemy(enemy, _stats.Damage * (enemy == target ? 1.0 : 0.65), _playerX, _playerY);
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
                        HitEnemy(enemy, p.Damage, p.X, p.Y);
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
                                    HitEnemy(other, p.Damage * 0.45, p.X, p.Y);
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

        private void HitEnemy(RogueEnemy enemy, double damage, double sourceX, double sourceY)
        {
            enemy.Hp -= damage;
            enemy.HitFlash = 0.12;
            double kx = enemy.X - sourceX;
            double ky = enemy.Y - sourceY;
            double klen = Math.Sqrt(kx * kx + ky * ky);
            if (klen < 1) { kx = 0; ky = -1; klen = 1; }
            double force = enemy.Boss ? 36 : 210;
            enemy.VX += kx / klen * force;
            enemy.VY += ky / klen * force;
            enemy.KnockTime = enemy.Boss ? 0.10 : 0.24;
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

        private void UpdateCompanions(double dt)
        {
            for (int i = 0; i < _companions.Count; i++)
            {
                RogueCompanion traveler = _companions[i];
                double angle = _time * 0.65 + traveler.Phase;
                double targetX = _playerX + Math.Cos(angle) * 58;
                double targetY = _playerY + 20 + Math.Sin(angle) * 22;
                traveler.X += (targetX - traveler.X) * Math.Min(1, dt * 6.5);
                traveler.Y += (targetY - traveler.Y) * Math.Min(1, dt * 6.5);
                traveler.FireTimer -= dt;
                if (traveler.FireTimer <= 0)
                {
                    RogueEnemy target = NearestEnemy(520);
                    if (target != null)
                    {
                        traveler.FireTimer = i == 0 ? 1.25 : 0.95;
                        double a = Math.Atan2(target.Y - traveler.Y, target.X - traveler.X);
                        RogueProjectile p = new RogueProjectile();
                        p.X = traveler.X + Math.Cos(a) * 12;
                        p.Y = traveler.Y + Math.Sin(a) * 12;
                        p.PrevX = p.X;
                        p.PrevY = p.Y;
                        p.VX = Math.Cos(a) * 520;
                        p.VY = Math.Sin(a) * 520;
                        p.Damage = Math.Max(2, _stats.Damage * 0.22);
                        p.Life = 1.1;
                        p.Color = traveler.Color;
                        _projectiles.Add(p);
                    }
                    else
                    {
                        traveler.FireTimer = 0.25;
                    }
                }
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

            DrawStage(dc, width, height);
            DrawEffects(dc, width, height);

            List<RogueEnemy> sorted = new List<RogueEnemy>(_enemies);
            sorted.Sort(delegate(RogueEnemy a, RogueEnemy b) { return a.Y.CompareTo(b.Y); });
            bool playerDrawn = false;
            for (int i = 0; i < sorted.Count; i++)
            {
                RogueEnemy enemy = sorted[i];
                if (!playerDrawn && enemy.Y > _playerY)
                {
                    DrawPlayer(dc, width, height);
                    playerDrawn = true;
                }
                DrawEnemy(dc, enemy, width, height);
            }
            if (!playerDrawn)
            {
                DrawPlayer(dc, width, height);
            }

            DrawCompanions(dc, width, height);
            DrawProjectiles(dc, width, height);
        }

        private void DrawCompanions(DrawingContext dc, double width, double height)
        {
            for (int i = 0; i < _companions.Count; i++)
            {
                RogueCompanion traveler = _companions[i];
                double scale = DepthScale(traveler.Y, height);
                double size = (i == 0 ? 24 : 28) * scale;
                double bob = Math.Sin(_time * 4.5 + traveler.Phase) * 2.5;
                DrawShadow(dc, traveler.X, traveler.Y + 2, size);
                ImageSource sprite = RogueSprites.Get(traveler.Sprite);
                if (sprite != null)
                {
                    dc.DrawImage(sprite, new Rect(traveler.X - size / 2,
                        traveler.Y - size - bob, size, size));
                }
                Pen ring = new Pen(new SolidColorBrush(Color.FromArgb(160,
                    traveler.Color.R, traveler.Color.G, traveler.Color.B)), 1.2);
                ring.Freeze();
                dc.DrawEllipse(null, ring, new Point(traveler.X, traveler.Y + 1),
                    size * 0.38, size * 0.12);
            }
        }

        private static double DepthScale(double y, double height)
        {
            double d = Math.Max(0, Math.Min(1, y / Math.Max(1, height)));
            return 0.68 + d * 0.62;
        }

        private void DrawStage(DrawingContext dc, double width, double height)
        {
            LinearGradientBrush bg = new LinearGradientBrush();
            bg.StartPoint = new Point(0, 0);
            bg.EndPoint = new Point(0, 1);
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(8, 6, 20), 0));
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(19, 11, 34), 0.42));
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(7, 25, 30), 0.72));
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(3, 7, 13), 1));
            bg.Freeze();
            dc.DrawRectangle(bg, null, new Rect(0, 0, width, height));

            // 两侧幕布
            for (int side = 0; side < 2; side++)
            {
                double x = side == 0 ? -width * 0.02 : width * 0.84;
                LinearGradientBrush curtain = new LinearGradientBrush();
                curtain.StartPoint = new Point(0, 0);
                curtain.EndPoint = new Point(1, 0);
                curtain.GradientStops.Add(new GradientStop(Color.FromArgb(150, 48, 12, 63), 0));
                curtain.GradientStops.Add(new GradientStop(Color.FromArgb(95, 102, 30, 112), 1));
                curtain.Freeze();
                dc.DrawRectangle(curtain, null, new Rect(x, 0, width * 0.18, height * 0.78));
            }

            // 顶部串灯
            Pen wire = new Pen(new SolidColorBrush(Color.FromArgb(120, 200, 230, 255)), 1);
            wire.Freeze();
            dc.DrawLine(wire, new Point(0, height * 0.035), new Point(width, height * 0.12));
            for (int i = 0; i < 13; i++)
            {
                double t = i / 12.0;
                double x = width * t;
                double y = height * (0.035 + 0.085 * t) + Math.Sin(t * Math.PI) * 13;
                Color bulb = i % 3 == 0 ? Color.FromRgb(252, 238, 10)
                    : (i % 3 == 1 ? Color.FromRgb(255, 42, 109) : Color.FromRgb(0, 240, 255));
                SolidColorBrush glow = new SolidColorBrush(Color.FromArgb(55, bulb.R, bulb.G, bulb.B));
                glow.Freeze();
                dc.DrawEllipse(glow, null, new Point(x, y + 4), 8, 8);
                dc.DrawEllipse(new SolidColorBrush(bulb), null, new Point(x, y + 4), 2.2, 3.4);
            }

            // 展台阴影
            SolidColorBrush stageShadow = new SolidColorBrush(Color.FromArgb(130, 0, 0, 0));
            stageShadow.Freeze();
            dc.DrawEllipse(stageShadow, null, new Point(width * 0.5, height * 0.97),
                width * 0.5, height * 0.045);

            // 2.5D 玩具展台：上窄下宽
            double top = height * 0.20;
            double bottom = height * 0.965;
            Point topLeft = new Point(width * 0.17, top);
            Point topRight = new Point(width * 0.83, top);
            Point bottomRight = new Point(width * 0.995, bottom);
            Point bottomLeft = new Point(width * 0.005, bottom);
            StreamGeometry board = new StreamGeometry();
            using (StreamGeometryContext g = board.Open())
            {
                g.BeginFigure(topLeft, true, true);
                g.LineTo(topRight, true, false);
                g.LineTo(bottomRight, true, false);
                g.LineTo(bottomLeft, true, false);
            }
            board.Freeze();
            LinearGradientBrush floor = new LinearGradientBrush();
            floor.StartPoint = new Point(0, 0);
            floor.EndPoint = new Point(0, 1);
            floor.GradientStops.Add(new GradientStop(Color.FromRgb(18, 44, 48), 0));
            floor.GradientStops.Add(new GradientStop(Color.FromRgb(16, 27, 47), 0.55));
            floor.GradientStops.Add(new GradientStop(Color.FromRgb(28, 14, 36), 1));
            floor.Freeze();
            dc.DrawGeometry(floor, null, board);

            Pen rim = new Pen(new SolidColorBrush(Color.FromRgb(252, 238, 10)), 4);
            Pen rimShadow = new Pen(new SolidColorBrush(Color.FromRgb(255, 42, 109)), 7);
            rim.Freeze();
            rimShadow.Freeze();
            dc.DrawGeometry(null, rimShadow, board);
            dc.DrawGeometry(null, rim, board);

            dc.PushClip(board);
            // 透视网格
            Pen gridCyan = new Pen(new SolidColorBrush(Color.FromArgb(46, 0, 240, 255)), 1);
            Pen gridPink = new Pen(new SolidColorBrush(Color.FromArgb(38, 255, 42, 109)), 1);
            gridCyan.Freeze();
            gridPink.Freeze();
            for (int i = -7; i <= 7; i++)
            {
                dc.DrawLine(i % 2 == 0 ? gridCyan : gridPink,
                    new Point(width * 0.5 + i * width * 0.012, top),
                    new Point(width * 0.5 + i * width * 0.14, bottom));
            }
            for (int i = 1; i <= 11; i++)
            {
                double t = i / 11.0;
                double y = top + (bottom - top) * t * t;
                dc.DrawLine(gridCyan, new Point(0, y), new Point(width, y));
            }

            // 后方玩具树与蘑菇
            DrawToyTree(dc, width * 0.24, top + 10, 1.0);
            DrawToyTree(dc, width * 0.78, top + 2, 0.82);
            DrawMushroom(dc, width * 0.67, top + 30, 0.9);
            DrawMushroom(dc, width * 0.34, top + 44, 0.7);

            // 彩色纸屑
            for (int i = 0; i < 18; i++)
            {
                double t = _time * 0.18 + i * 0.7;
                double x = width * (0.08 + ((i * 37) % 100) / 115.0) + Math.Sin(t) * 18;
                double y = top + ((i * 61) % 100) / 100.0 * (bottom - top);
                Color confetti = i % 3 == 0 ? Color.FromRgb(252, 238, 10)
                    : (i % 3 == 1 ? Color.FromRgb(255, 42, 109) : Color.FromRgb(0, 240, 255));
                dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(120, confetti.R,
                    confetti.G, confetti.B)), null, new Rect(x, y, 2.2, 4.2));
            }
            dc.Pop();

            Pen border = new Pen(new SolidColorBrush(Color.FromArgb(45, 255, 255, 255)), 1);
            border.Freeze();
            dc.DrawRectangle(null, border, new Rect(1, 1, width - 2, height - 2));

            RogueEnemy target = NearestEnemy(2000);
            if (target != null && _character != null)
            {
                Pen aim = new Pen(new SolidColorBrush(Color.FromArgb(40, _character.Color.R,
                    _character.Color.G, _character.Color.B)), 1);
                aim.Freeze();
                dc.DrawLine(aim, new Point(_playerX, _playerY - 16),
                    new Point(target.X, target.Y - 14));
            }
        }

        private static void DrawToyTree(DrawingContext dc, double x, double y, double scale)
        {
            SolidColorBrush trunk = new SolidColorBrush(Color.FromRgb(96, 53, 44));
            trunk.Freeze();
            dc.DrawRectangle(trunk, null, new Rect(x - 3 * scale, y - 18 * scale,
                6 * scale, 22 * scale));
            dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(32, 138, 100)), null,
                new Point(x, y - 30 * scale), 18 * scale, 16 * scale);
            dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(65, 220, 150)), null,
                new Point(x - 7 * scale, y - 36 * scale), 9 * scale, 8 * scale);
            dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(255, 196, 90)), null,
                new Point(x + 8 * scale, y - 28 * scale), 2.2 * scale, 2.2 * scale);
        }

        private static void DrawMushroom(DrawingContext dc, double x, double y, double scale)
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(230, 224, 210)), null,
                new Rect(x - 2.2 * scale, y - 10 * scale, 4.4 * scale, 12 * scale));
            dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(255, 68, 120)), null,
                new Point(x, y - 12 * scale), 10 * scale, 6.5 * scale);
            dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(255, 240, 200)), null,
                new Point(x - 3 * scale, y - 14 * scale), 1.5 * scale, 1.5 * scale);
        }

        private void DrawPlayer(DrawingContext dc, double width, double height)
        {
            if (_character == null) return;
            double scale = DepthScale(_playerY, height);
            double size = 46 * scale;
            DrawShadow(dc, _playerX, _playerY, size);
            ImageSource hero = RogueSprites.Get(_character.Sprite);
            if (hero != null)
            {
                dc.DrawImage(hero, new Rect(_playerX - size / 2, _playerY - size,
                    size, size));
            }
            else
            {
                SolidColorBrush body = new SolidColorBrush(_hitFlash > 0
                    ? Colors.White : Color.FromRgb(240, 250, 255));
                body.Freeze();
                Pen ring = new Pen(new SolidColorBrush(_character.Color), 2.2);
                ring.Freeze();
                dc.DrawEllipse(body, ring, new Point(_playerX, _playerY - size / 2),
                    13 * scale, 13 * scale);
            }
            Pen footRing = new Pen(new SolidColorBrush(Color.FromArgb(170,
                _character.Color.R, _character.Color.G, _character.Color.B)), 1.4);
            footRing.Freeze();
            dc.DrawEllipse(null, footRing, new Point(_playerX, _playerY + 2),
                size * 0.35, size * 0.12);
            if (_hitFlash > 0)
            {
                Pen hit = new Pen(new SolidColorBrush(Color.FromArgb(220, 255, 255, 255)), 2);
                hit.Freeze();
                dc.DrawEllipse(null, hit, new Point(_playerX, _playerY - size / 2),
                    size * 0.45, size * 0.45);
            }
        }

        private void DrawEnemy(DrawingContext dc, RogueEnemy enemy, double width, double height)
        {
            double scale = DepthScale(enemy.Y, height);
            double baseSize = enemy.Boss ? 76 : (enemy.Radius > 14 ? 48 : 34);
            double size = baseSize * scale;
            DrawShadow(dc, enemy.X, enemy.Y, size);
            Color color = enemy.HitFlash > 0 ? Colors.White : enemy.Color;
            ImageSource sprite = RogueSprites.Get(enemy.Sprite);
            if (sprite != null)
            {
                dc.DrawImage(sprite, new Rect(enemy.X - size / 2, enemy.Y - size,
                    size, size));
            }
            else
            {
                SolidColorBrush body = new SolidColorBrush(Color.FromArgb(220,
                    color.R, color.G, color.B));
                body.Freeze();
                dc.DrawEllipse(body, null, new Point(enemy.X, enemy.Y - size / 2),
                    enemy.Radius * scale, enemy.Radius * scale);
            }
            if (enemy.Hp < enemy.MaxHp)
            {
                double w = size * 0.72;
                double y = enemy.Y - size - 7;
                dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(170, 0, 0, 0)), null,
                    new Rect(enemy.X - w / 2, y, w, 3));
                dc.DrawRectangle(new SolidColorBrush(color), null,
                    new Rect(enemy.X - w / 2, y,
                        w * Math.Max(0, enemy.Hp / enemy.MaxHp), 3));
            }
        }

        private static void DrawShadow(DrawingContext dc, double x, double y, double size)
        {
            SolidColorBrush shadow = new SolidColorBrush(Color.FromArgb(100, 0, 0, 0));
            shadow.Freeze();
            dc.DrawEllipse(shadow, null, new Point(x, y + 3), size * 0.38, size * 0.11);
        }

        private void DrawEffects(DrawingContext dc, double width, double height)
        {
            for (int i = 0; i < _effects.Count; i++)
            {
                RogueEffect effect = _effects[i];
                double alpha = Math.Max(0, effect.Life / effect.MaxLife);
                double scale = DepthScale(effect.Y, height);
                double radius = effect.Radius * (0.75 + scale * 0.35);
                Pen pen = new Pen(new SolidColorBrush(Color.FromArgb((byte)(alpha * 180),
                    effect.Color.R, effect.Color.G, effect.Color.B)), effect.Slash ? 3 : 1.5);
                pen.Freeze();
                dc.DrawEllipse(null, pen, new Point(effect.X, effect.Y - 4),
                    radius, radius * 0.45);
            }
        }

        private void DrawProjectiles(DrawingContext dc, double width, double height)
        {
            for (int i = 0; i < _projectiles.Count; i++)
            {
                RogueProjectile p = _projectiles[i];
                double scale = DepthScale(p.Y, height);
                SolidColorBrush trail = new SolidColorBrush(Color.FromArgb(190,
                    p.Color.R, p.Color.G, p.Color.B));
                trail.Freeze();
                Pen pen = new Pen(trail, (p.Crit ? 3 : 2) * scale);
                pen.Freeze();
                Point from = new Point(p.PrevX, p.PrevY - 10 * scale);
                Point to = new Point(p.X, p.Y - 10 * scale);
                dc.DrawLine(pen, from, to);
                SolidColorBrush core = new SolidColorBrush(Colors.White);
                core.Freeze();
                dc.DrawEllipse(core, null, to, (p.Crit ? 3 : 2) * scale,
                    (p.Crit ? 3 : 2) * scale);
            }
        }
    }
}
