using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace SeptemberCountdown
{
    internal sealed class NebulaProfile
    {
        public string Name;
        public Color[] Colors;
        public int Arms;
        public double Twist;
        public double Core;
        public double Dust;
        public int Seed;

        // 3D Volumetric Raymarching parameters
        public double RotX;
        public double RotY;
        public double LightX;
        public double LightY;
        public double LightZ;
        public double StretchX;
        public double StretchY;
        public double StretchZ;
        public double Scale;
        public double Warp;
        public double Cavity;
        public double Density;
        public double RidgeMix;
        public double[] HdrCore;
        public double[] HdrMid;
        public double[] HdrOuter;
        public double[] HdrDust;

        private static readonly NebulaProfile[] Presets = BuildPresets();

        private static NebulaProfile[] BuildPresets()
        {
            return new NebulaProfile[]
            {
                // 0: 猎户座大星云 M42 (粉红/洋红核心 + 蓝白外围 + 暗尘埃带)
                MakePreset("猎户座", 42,
                    new Color[] { Color.FromRgb(255, 240, 246), Color.FromRgb(250, 115, 150), Color.FromRgb(195, 130, 195), Color.FromRgb(115, 160, 235), Color.FromRgb(28, 36, 72) },
                    0.26, -0.34, 0.04, 0.08, -0.10, 1.05, 0.94, 1.08, 1.72, 1.42, 0.42, 1.24, 0.38,
                    new double[] { 1.05, 0.40, 0.56 }, new double[] { 0.86, 0.52, 0.74 },
                    new double[] { 0.46, 0.65, 0.96 }, new double[] { 0.28, 0.15, 0.14 }),

                // 1: 玫瑰星云 (炽红玫瑰 + 金橙核心 + 深红暗尘)
                MakePreset("玫瑰星云", 137,
                    new Color[] { Color.FromRgb(255, 242, 236), Color.FromRgb(255, 175, 95), Color.FromRgb(244, 63, 94), Color.FromRgb(170, 24, 64), Color.FromRgb(56, 8, 24) },
                    -0.22, 0.40, 0.0, 0.0, 0.0, 1.0, 1.0, 1.0, 1.88, 1.22, 0.72, 1.18, 0.42,
                    new double[] { 1.05, 0.68, 0.36 }, new double[] { 0.96, 0.26, 0.40 },
                    new double[] { 0.60, 0.14, 0.30 }, new double[] { 0.22, 0.08, 0.10 }),

                // 2: 船底座星云 (琥珀金核心 + 橙红气柱 + 深蓝外围)
                MakePreset("船底座", 314,
                    new Color[] { Color.FromRgb(255, 247, 232), Color.FromRgb(253, 196, 98), Color.FromRgb(235, 112, 62), Color.FromRgb(64, 140, 224), Color.FromRgb(22, 34, 68) },
                    0.35, 0.25, -0.12, 0.12, -0.10, 0.92, 1.14, 1.0, 1.75, 1.52, 0.26, 1.25, 0.45,
                    new double[] { 1.05, 0.78, 0.38 }, new double[] { 0.92, 0.44, 0.24 },
                    new double[] { 0.26, 0.56, 0.90 }, new double[] { 0.25, 0.15, 0.10 }),

                // 3: 面纱星云 (青绿核心 + 钴蓝丝带 + 洋红边缘)
                MakePreset("面纱星云", 777,
                    new Color[] { Color.FromRgb(236, 254, 255), Color.FromRgb(94, 234, 212), Color.FromRgb(72, 152, 248), Color.FromRgb(225, 82, 175), Color.FromRgb(26, 24, 66) },
                    -0.30, -0.20, 0.08, -0.08, 0.0, 1.15, 0.86, 1.05, 2.12, 1.65, 0.64, 1.12, 0.55,
                    new double[] { 0.38, 0.96, 0.92 }, new double[] { 0.30, 0.60, 0.98 },
                    new double[] { 0.88, 0.32, 0.68 }, new double[] { 0.12, 0.14, 0.24 }),

                // 4: 礁湖星云 (亮白粉紫核心 + 靛青外围)
                MakePreset("礁湖星云", 521,
                    new Color[] { Color.FromRgb(255, 240, 250), Color.FromRgb(244, 114, 182), Color.FromRgb(168, 85, 247), Color.FromRgb(56, 130, 246), Color.FromRgb(24, 24, 72) },
                    0.18, 0.55, 0.06, -0.06, -0.08, 1.08, 0.92, 1.02, 1.80, 1.48, 0.35, 1.22, 0.40,
                    new double[] { 1.02, 0.48, 0.78 }, new double[] { 0.72, 0.36, 0.96 },
                    new double[] { 0.24, 0.52, 0.94 }, new double[] { 0.20, 0.12, 0.22 }),

                // 5: 蟹状星云 (苍蓝脉冲星核心 + 橙红丝状外鞘)
                MakePreset("蟹状星云", 883,
                    new Color[] { Color.FromRgb(236, 250, 255), Color.FromRgb(125, 211, 252), Color.FromRgb(251, 146, 60), Color.FromRgb(220, 68, 55), Color.FromRgb(36, 18, 30) },
                    -0.42, 0.15, 0.0, 0.0, 0.0, 0.96, 1.08, 0.96, 2.05, 1.55, 0.30, 1.20, 0.58,
                    new double[] { 0.55, 0.86, 1.05 }, new double[] { 0.98, 0.56, 0.28 },
                    new double[] { 0.86, 0.28, 0.24 }, new double[] { 0.22, 0.12, 0.10 }),

                // 6: 鹰状星云 (翠绿/青金核心 + 暖金尘柱 + 深空蓝)
                MakePreset("鹰状星云", 649,
                    new Color[] { Color.FromRgb(242, 255, 246), Color.FromRgb(110, 231, 183), Color.FromRgb(245, 185, 80), Color.FromRgb(38, 118, 182), Color.FromRgb(16, 26, 48) },
                    0.28, -0.45, -0.05, 0.14, -0.05, 0.94, 1.12, 1.0, 1.82, 1.44, 0.28, 1.22, 0.46,
                    new double[] { 0.45, 0.94, 0.72 }, new double[] { 0.94, 0.72, 0.34 },
                    new double[] { 0.22, 0.48, 0.78 }, new double[] { 0.20, 0.16, 0.10 }),

                // 7: 环状/猫眼星云 (碧青内环 + 紫罗兰 + 赤红外环)
                MakePreset("猫眼星云", 951,
                    new Color[] { Color.FromRgb(236, 255, 254), Color.FromRgb(45, 212, 191), Color.FromRgb(139, 92, 246), Color.FromRgb(244, 86, 128), Color.FromRgb(28, 18, 56) },
                    -0.15, -0.28, 0.0, 0.0, 0.0, 1.0, 1.0, 1.0, 1.95, 1.18, 0.78, 1.16, 0.48,
                    new double[] { 0.32, 0.96, 0.88 }, new double[] { 0.56, 0.42, 0.96 },
                    new double[] { 0.94, 0.34, 0.52 }, new double[] { 0.14, 0.10, 0.20 }),

                // 8: 女巫星云 (幽蓝反射星云 + 银白丝缕)
                MakePreset("女巫星云", 1023,
                    new Color[] { Color.FromRgb(240, 246, 255), Color.FromRgb(147, 197, 253), Color.FromRgb(99, 102, 241), Color.FromRgb(67, 56, 202), Color.FromRgb(17, 24, 52) },
                    0.40, 0.32, 0.10, 0.06, -0.12, 1.12, 0.90, 1.06, 1.78, 1.58, 0.32, 1.18, 0.50,
                    new double[] { 0.78, 0.90, 1.06 }, new double[] { 0.46, 0.66, 1.00 },
                    new double[] { 0.34, 0.32, 0.84 }, new double[] { 0.12, 0.14, 0.22 })
            };
        }

        private static NebulaProfile MakePreset(
            string name, int seed, Color[] colors,
            double rotX, double rotY, double lx, double ly, double lz,
            double sx, double sy, double sz, double scale, double warp,
            double cavity, double density, double ridgeMix,
            double[] hdrCore, double[] hdrMid, double[] hdrOuter, double[] hdrDust)
        {
            NebulaProfile p = new NebulaProfile();
            p.Name = name;
            p.Seed = seed;
            p.Colors = colors;
            p.Arms = 2;
            p.Twist = 4.2;
            p.Core = 0.12;
            p.Dust = 0.48;
            p.RotX = rotX;
            p.RotY = rotY;
            p.LightX = lx;
            p.LightY = ly;
            p.LightZ = lz;
            p.StretchX = sx;
            p.StretchY = sy;
            p.StretchZ = sz;
            p.Scale = scale;
            p.Warp = warp;
            p.Cavity = cavity;
            p.Density = density;
            p.RidgeMix = ridgeMix;
            p.HdrCore = hdrCore;
            p.HdrMid = hdrMid;
            p.HdrOuter = hdrOuter;
            p.HdrDust = hdrDust;
            return p;
        }

        public static NebulaProfile[] GetAllPresets()
        {
            return Presets;
        }

        public static NebulaProfile CreateRandom(Random random)
        {
            int index = random.Next(Presets.Length);
            NebulaProfile src = Presets[index];
            NebulaProfile copy = MakePreset(
                src.Name,
                src.Seed + random.Next(0, 500),
                src.Colors,
                src.RotX + (random.NextDouble() - 0.5) * 0.25,
                src.RotY + (random.NextDouble() - 0.5) * 0.25,
                src.LightX, src.LightY, src.LightZ,
                src.StretchX, src.StretchY, src.StretchZ,
                src.Scale, src.Warp, src.Cavity, src.Density, src.RidgeMix,
                src.HdrCore, src.HdrMid, src.HdrOuter, src.HdrDust);
            copy.Arms = random.Next(100) < 35 ? 3 : 2;
            copy.Twist = 3.8 + random.NextDouble() * 2.6;
            copy.Core = 0.10 + random.NextDouble() * 0.06;
            copy.Dust = 0.38 + random.NextDouble() * 0.28;
            return copy;
        }
    }

    internal sealed class GalaxyRing : FrameworkElement
    {
        private const int TextureSize = 448;
        private const double HoldDuration = 12.0;
        private const double FadeDuration = 3.8;
        private const double CycleDuration = HoldDuration + FadeDuration;

        private sealed class ArmStar
        {
            public int Arm;
            public double T;
            public double Jitter;
            public double Radial;
            public double Size;
            public double Alpha;
            public double Phase;
            public double Speed;
            public double ColorShift;
            public bool Bright;
        }

        private sealed class Knot
        {
            public int Arm;
            public double T;
            public double Jitter;
            public double Radial;
            public double Size;
            public double Alpha;
        }

        private sealed class FieldStar
        {
            public double Angle;
            public double Radius;
            public double Size;
            public double Alpha;
            public double Phase;
            public double Speed;
        }

        private readonly Random _random = new Random();
        private readonly ArmStar[] _armStars = new ArmStar[420];
        private readonly Knot[] _knots = new Knot[18];
        private readonly FieldStar[] _fieldStars = new FieldStar[110];
        private readonly List<NebulaProfile> _profiles = new List<NebulaProfile>();
        private readonly BitmapSource[] _cachedTextures;
        private readonly bool[] _renderingSlot;
        private readonly object _cacheLock = new object();

        private int _currentIndex;
        private int _nextIndex;
        private double _cycleElapsed;
        private bool _transitioning;

        private readonly int _armCount;
        private readonly int _activeArmStars;
        private readonly int _activeKnots;
        private readonly int _activeFieldStars;
        private readonly int _textureSize;
        private readonly int _raySteps;
        private readonly int _frameMs;
        private DispatcherTimer _timer;
        private Stopwatch _stopwatch;
        private double _lastTimestamp;
        private double _time;
        private double _spin;
        private double _textureFade;

        internal GalaxyRing(NebulaProfile profile = null, string quality = "balanced", int fps = 30)
        {
            NebulaProfile[] presets = NebulaProfile.GetAllPresets();
            if (profile != null)
            {
                _profiles.Add(profile);
                for (int i = 0; i < presets.Length; i++)
                {
                    if (presets[i].Name != profile.Name)
                    {
                        _profiles.Add(presets[i]);
                    }
                }
            }
            else
            {
                // 默认优先展示猎户座大星云 M42 效果，随后随机过渡到其他星云
                for (int i = 0; i < presets.Length; i++)
                {
                    _profiles.Add(presets[i]);
                }
            }

            _cachedTextures = new BitmapSource[_profiles.Count];
            _renderingSlot = new bool[_profiles.Count];
            _currentIndex = 0;
            _nextIndex = _profiles.Count > 1 ? PickRandomOtherIndex(0) : 0;

            _armCount = profile != null ? profile.Arms : 2;
            if (quality == "performance")
            {
                _textureSize = 256;
                _raySteps = 20;
                _activeArmStars = 180;
                _activeKnots = 8;
                _activeFieldStars = 50;
            }
            else if (quality == "high")
            {
                _textureSize = 448;
                _raySteps = 32;
                _activeArmStars = 420;
                _activeKnots = 18;
                _activeFieldStars = 110;
            }
            else
            {
                _textureSize = 352;
                _raySteps = 26;
                _activeArmStars = 300;
                _activeKnots = 12;
                _activeFieldStars = 75;
            }
            _frameMs = fps >= 60 ? 16 : (fps <= 20 ? 50 : 33);
            IsHitTestVisible = false;
            RenderOptions.SetBitmapScalingMode(this, quality == "high" ? BitmapScalingMode.HighQuality : BitmapScalingMode.LowQuality);

            for (int i = 0; i < _activeArmStars; i++)
            {
                ArmStar star = new ArmStar();
                star.Arm = i % _armCount;
                double seed = _random.NextDouble();
                star.T = seed * seed;
                star.Jitter = (_random.NextDouble() - 0.5) * 0.24;
                star.Radial = 0.94 + _random.NextDouble() * 0.12;
                star.Size = 0.4 + _random.NextDouble() * 1.9;
                star.Alpha = 0.18 + _random.NextDouble() * 0.65;
                star.Phase = _random.NextDouble() * Math.PI * 2;
                star.Speed = 0.3 + _random.NextDouble() * 1.5;
                star.ColorShift = (_random.NextDouble() - 0.5) * 0.16;
                star.Bright = _random.Next(100) < 7;
                _armStars[i] = star;
            }

            int knotsPerArm = (_activeKnots + _armCount - 1) / _armCount;
            for (int i = 0; i < _activeKnots; i++)
            {
                Knot knot = new Knot();
                knot.Arm = i % _armCount;
                int index = i / _armCount;
                knot.T = (index + 0.4) / knotsPerArm;
                knot.Jitter = (_random.NextDouble() - 0.5) * 0.08;
                knot.Radial = 0.98 + _random.NextDouble() * 0.04;
                knot.Size = 0.004 + _random.NextDouble() * 0.0055;
                knot.Alpha = 0.34 + _random.NextDouble() * 0.22;
                _knots[i] = knot;
            }

            for (int i = 0; i < _activeFieldStars; i++)
            {
                FieldStar star = new FieldStar();
                star.Angle = _random.NextDouble() * Math.PI * 2;
                star.Radius = _random.NextDouble();
                star.Size = 0.3 + _random.NextDouble() * 1.2;
                star.Alpha = 0.10 + _random.NextDouble() * 0.42;
                star.Phase = _random.NextDouble() * Math.PI * 2;
                star.Speed = 0.2 + _random.NextDouble() * 1.1;
                _fieldStars[i] = star;
            }

            // 异步预生成首个星云与下一个随机星云的 3D 体积纹理
            EnsureTextureAsync(_currentIndex);
            if (_nextIndex != _currentIndex)
            {
                EnsureTextureAsync(_nextIndex);
            }

            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private int PickRandomOtherIndex(int excludeIndex)
        {
            if (_profiles.Count <= 1)
            {
                return 0;
            }
            int pick = _random.Next(_profiles.Count - 1);
            if (pick >= excludeIndex)
            {
                pick++;
            }
            return pick;
        }

        private void EnsureTextureAsync(int index)
        {
            if (index < 0 || index >= _profiles.Count)
            {
                return;
            }
            lock (_cacheLock)
            {
                if (_cachedTextures[index] != null || _renderingSlot[index])
                {
                    return;
                }
                _renderingSlot[index] = true;
            }

            NebulaProfile targetProfile = _profiles[index];
            Task.Run(() =>
            {
                BitmapSource bmp = BuildVolumetricNebula(targetProfile);
                lock (_cacheLock)
                {
                    _cachedTextures[index] = bmp;
                    _renderingSlot[index] = false;
                }
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    InvalidateVisual();
                }));
            });
        }

        private BitmapSource BuildVolumetricNebula(NebulaProfile p)
        {
            int size = _textureSize;
            int steps = _raySteps;
            const double tStart = 1.25;
            const double tEnd = 4.95;
            double dt = (tEnd - tStart) / steps;

            double[] hdrR = new double[size * size];
            double[] hdrG = new double[size * size];
            double[] hdrB = new double[size * size];
            double[] alphaMask = new double[size * size];

            double cy = Math.Cos(p.RotY);
            double sy = Math.Sin(p.RotY);
            double cx = Math.Cos(p.RotX);
            double sx = Math.Sin(p.RotX);

            // 旋转相机原点 (0, 0, -3.1)
            double roY1 = 0.0 * cx - (-3.1) * sx;
            double roZ1 = 0.0 * sx + (-3.1) * cx;
            double roX = 0.0 * cy + roZ1 * sy;
            double roY = roY1;
            double roZ = -0.0 * sy + roZ1 * cy;

            int seed = p.Seed;
            double scale = p.Scale;
            double warpAmt = p.Warp;
            double cavity = p.Cavity;
            double densityMul = p.Density;
            double ridgeMix = p.RidgeMix;
            double lx = p.LightX;
            double ly = p.LightY;
            double lz = p.LightZ;
            double stX = p.StretchX;
            double stY = p.StretchY;
            double stZ = p.StretchZ;

            double cCoreR = p.HdrCore[0], cCoreG = p.HdrCore[1], cCoreB = p.HdrCore[2];
            double cMidR = p.HdrMid[0], cMidG = p.HdrMid[1], cMidB = p.HdrMid[2];
            double cOutR = p.HdrOuter[0], cOutG = p.HdrOuter[1], cOutB = p.HdrOuter[2];
            double cDustR = p.HdrDust[0], cDustG = p.HdrDust[1], cDustB = p.HdrDust[2];

            Parallel.For(0, size, y =>
            {
                double v = (y + 0.5) / size * 2.0 - 1.0;
                int rowOffset = y * size;

                for (int x = 0; x < size; x++)
                {
                    double u = (x + 0.5) / size * 2.0 - 1.0;
                    double rad2 = u * u + v * v;
                    if (rad2 >= 1.05)
                    {
                        continue;
                    }

                    double rdLen = Math.Sqrt(u * u + v * v + 1.45 * 1.45);
                    double dx0 = u / rdLen;
                    double dy0 = v / rdLen;
                    double dz0 = 1.45 / rdLen;

                    double dy1 = dy0 * cx - dz0 * sx;
                    double dz1 = dy0 * sx + dz0 * cx;
                    double rdX = dx0 * cy + dz1 * sy;
                    double rdY = dy1;
                    double rdZ = -dx0 * sy + dz1 * cy;

                    double accR = 0.0, accG = 0.0, accB = 0.0;
                    double trans = 1.0;

                    for (int s = 0; s < steps; s++)
                    {
                        double t = tStart + (s + 0.5) * dt;
                        double px = roX + rdX * t;
                        double py = roY + rdY * t;
                        double pz = roZ + rdZ * t;

                        double ex = px * stX;
                        double ey = py * stY;
                        double ez = pz * stZ;
                        double dist = Math.Sqrt(ex * ex + ey * ey + ez * ez);
                        if (dist > 1.85)
                        {
                            continue;
                        }

                        // Domain Warp 制造气旋丝状结构
                        double wx = Fbm3D(px * scale * 0.7, py * scale * 0.7, pz * scale * 0.7, seed + 101, 3) - 0.5;
                        double wy = Fbm3D(px * scale * 0.7 + 3.7, py * scale * 0.7 - 2.1, pz * scale * 0.7 + 1.4, seed + 202, 3) - 0.5;
                        double wz = Fbm3D(px * scale * 0.7 - 1.9, py * scale * 0.7 + 4.3, pz * scale * 0.7 - 3.2, seed + 303, 3) - 0.5;

                        double sxp = px * scale + wx * warpAmt;
                        double syp = py * scale + wy * warpAmt;
                        double szp = pz * scale + wz * warpAmt;

                        double nBase = Fbm3D(sxp, syp, szp, seed, 4);
                        double nRidge = 1.0 - Math.Abs(nBase * 2.0 - 1.0);
                        nRidge = nRidge * nRidge;
                        double n = nBase * (1.0 - ridgeMix) + nRidge * ridgeMix;

                        double falloff = SmoothStep(1.85, 0.22, dist);
                        double dShell = dist - 0.16;
                        double shell = 1.0 - cavity * Math.Exp(-(dShell * dShell) / 0.12);
                        double density = Math.Max(0.0, (n - 0.33) * 2.45) * falloff * shell * densityMul;

                        if (density <= 0.001)
                        {
                            continue;
                        }

                        // 暗色尘埃吸收带
                        double dustN = Fbm3D(px * scale * 1.48 + wx * 0.65 + 5.1, py * scale * 1.48 + wy * 0.65, pz * scale * 1.48 + wz * 0.65, seed + 404, 3);
                        double dust = SmoothStep(0.54, 0.78, dustN) * SmoothStep(1.75, 0.32, dist);

                        // 中心点光源 + Henyey-Greenstein 散射相位函数
                        double tlx = lx - px;
                        double tly = ly - py;
                        double tlz = lz - pz;
                        double ld2 = tlx * tlx + tly * tly + tlz * tlz + 0.12;
                        double ld = Math.Sqrt(ld2);
                        double cosTheta = (rdX * tlx + rdY * tly + rdZ * tlz) / ld;
                        double scatter = PhaseHG(cosTheta, 0.42) * (1.85 / ld2);

                        // 颜色插值：核心 -> 中层 -> 外围
                        double uCol = Math.Max(0.0, Math.Min(1.0, dist / 1.45));
                        double w1 = Math.Max(0.0, Math.Min(1.0, 1.0 - uCol * 2.0));
                        double w3 = Math.Max(0.0, Math.Min(1.0, (uCol - 0.45) / 0.55));
                        double w2 = Math.Max(0.0, Math.Min(1.0, 1.0 - w1 - w3));

                        double cr = cCoreR * w1 + cMidR * w2 + cOutR * w3;
                        double cg = cCoreG * w1 + cMidG * w2 + cOutG * w3;
                        double cb = cCoreB * w1 + cMidB * w2 + cOutB * w3;

                        double lightBoost = 0.58 + scatter * 1.38;
                        double dustDim = 1.0 - dust * 0.72;
                        double emR = (cr * lightBoost + cDustR * dust * 0.14) * density * dustDim;
                        double emG = (cg * lightBoost + cDustG * dust * 0.14) * density * dustDim;
                        double emB = (cb * lightBoost + cDustB * dust * 0.14) * density * dustDim;

                        double absorption = (density * 1.15 + dust * 2.25) * dt;
                        double stepTrans = Math.Exp(-absorption);

                        double factor = trans * dt * 2.15;
                        accR += emR * factor;
                        accG += emG * factor;
                        accB += emB * factor;
                        trans *= stepTrans;

                        if (trans < 0.025)
                        {
                            break;
                        }
                    }

                    int idx = rowOffset + x;
                    hdrR[idx] = accR;
                    hdrG[idx] = accG;
                    hdrB[idx] = accB;

                    double edgeAlpha = SmoothStep(0.98, 0.52, Math.Sqrt(rad2));
                    double cloudAlpha = Math.Min(1.0, (1.0 - trans) * 1.28);
                    alphaMask[idx] = edgeAlpha * cloudAlpha;
                }
            });

            // 嵌入星云内部亮星与柔和光晕（如 M42 下方亮星及中心星团）
            Random starRng = new Random(seed + 7919);
            for (int i = 0; i < 65; i++)
            {
                double sxPos = starRng.NextDouble() * 1.56 - 0.78;
                double syPos = starRng.NextDouble() * 1.56 - 0.78;
                bool isHaloStar = i < 3;
                double radiusLimit = isHaloStar ? 0.24 : 0.035;
                int minX = Math.Max(0, (int)((sxPos - radiusLimit + 1.0) * 0.5 * size));
                int maxX = Math.Min(size - 1, (int)((sxPos + radiusLimit + 1.0) * 0.5 * size));
                int minY = Math.Max(0, (int)((syPos - radiusLimit + 1.0) * 0.5 * size));
                int maxY = Math.Min(size - 1, (int)((syPos + radiusLimit + 1.0) * 0.5 * size));

                double haloScale = i == 0 ? 0.0034 : 0.0012;
                double haloWeight = i == 0 ? 1.55 : 0.85;
                double smallSize = 0.000005 + starRng.NextDouble() * 0.000016;
                double smallBright = 0.35 + starRng.NextDouble() * 1.1;
                int tint = starRng.Next(3);
                double tr = tint == 0 ? 0.85 : 1.0;
                double tg = tint == 0 ? 0.92 : (tint == 1 ? 0.92 : 1.0);
                double tb = tint == 1 ? 0.78 : 1.0;

                for (int y = minY; y <= maxY; y++)
                {
                    double v = (y + 0.5) / size * 2.0 - 1.0;
                    double dv = v - syPos;
                    int rowOffset = y * size;
                    for (int x = minX; x <= maxX; x++)
                    {
                        double u = (x + 0.5) / size * 2.0 - 1.0;
                        double du = u - sxPos;
                        double r2 = du * du + dv * dv;
                        int idx = rowOffset + x;

                        if (isHaloStar)
                        {
                            double halo = Math.Exp(-r2 / haloScale) * haloWeight;
                            double coreS = Math.Exp(-r2 / 0.000038) * 2.4;
                            hdrR[idx] += halo * 0.72 + coreS;
                            hdrG[idx] += halo * 0.85 + coreS;
                            hdrB[idx] += halo * 1.08 + coreS;
                            alphaMask[idx] = Math.Max(alphaMask[idx], Math.Min(1.0, halo * 0.85 + coreS));
                        }
                        else
                        {
                            double br = smallBright * Math.Exp(-r2 / smallSize);
                            if (br > 0.005)
                            {
                                hdrR[idx] += br * tr;
                                hdrG[idx] += br * tg;
                                hdrB[idx] += br * tb;
                                alphaMask[idx] = Math.Max(alphaMask[idx], Math.Min(1.0, br * 0.9));
                            }
                        }
                    }
                }
            }

            // HDR Bloom 通道（降采样盒式模糊叠加）
            int bSize = size / 4;
            double[] bR = new double[bSize * bSize];
            double[] bG = new double[bSize * bSize];
            double[] bB = new double[bSize * bSize];

            for (int by = 0; by < bSize; by++)
            {
                int sy0 = by * 4;
                for (int bx = 0; bx < bSize; bx++)
                {
                    int sx0 = bx * 4;
                    double sumR = 0, sumG = 0, sumB = 0;
                    for (int dy = 0; dy < 4; dy++)
                    {
                        int row = (sy0 + dy) * size + sx0;
                        for (int dx = 0; dx < 4; dx++)
                        {
                            int k = row + dx;
                            sumR += Math.Max(0.0, hdrR[k] - 0.65);
                            sumG += Math.Max(0.0, hdrG[k] - 0.65);
                            sumB += Math.Max(0.0, hdrB[k] - 0.65);
                        }
                    }
                    int bi = by * bSize + bx;
                    bR[bi] = sumR / 16.0;
                    bG[bi] = sumG / 16.0;
                    bB[bi] = sumB / 16.0;
                }
            }

            // 两遍 3x3 模糊
            double[] tmpR = new double[bSize * bSize];
            double[] tmpG = new double[bSize * bSize];
            double[] tmpB = new double[bSize * bSize];
            for (int pass = 0; pass < 2; pass++)
            {
                for (int by = 1; by < bSize - 1; by++)
                {
                    for (int bx = 1; bx < bSize - 1; bx++)
                    {
                        double sr = 0, sg = 0, sb = 0;
                        for (int ky = -1; ky <= 1; ky++)
                        {
                            int rOff = (by + ky) * bSize + bx;
                            for (int kx = -1; kx <= 1; kx++)
                            {
                                sr += bR[rOff + kx];
                                sg += bG[rOff + kx];
                                sb += bB[rOff + kx];
                            }
                        }
                        int bi = by * bSize + bx;
                        tmpR[bi] = sr / 9.0;
                        tmpG[bi] = sg / 9.0;
                        tmpB[bi] = sb / 9.0;
                    }
                }
                Array.Copy(tmpR, bR, bR.Length);
                Array.Copy(tmpG, bG, bG.Length);
                Array.Copy(tmpB, bB, bB.Length);
            }

            // ACES Tonemap + Gamma 2.2 输出 Pbgra32
            int[] pixels = new int[size * size];
            Parallel.For(0, size, y =>
            {
                double fy = (y + 0.5) / 4.0 - 0.5;
                int y0 = Math.Max(0, Math.Min(bSize - 1, (int)Math.Floor(fy)));
                int y1 = Math.Min(bSize - 1, y0 + 1);
                double wy = Math.Max(0.0, Math.Min(1.0, fy - y0));

                int rowOffset = y * size;
                for (int x = 0; x < size; x++)
                {
                    int idx = rowOffset + x;
                    double aVal = alphaMask[idx];
                    if (aVal < 0.004)
                    {
                        continue;
                    }

                    double fx = (x + 0.5) / 4.0 - 0.5;
                    int x0 = Math.Max(0, Math.Min(bSize - 1, (int)Math.Floor(fx)));
                    int x1 = Math.Min(bSize - 1, x0 + 1);
                    double wx = Math.Max(0.0, Math.Min(1.0, fx - x0));

                    int i00 = y0 * bSize + x0;
                    int i10 = y0 * bSize + x1;
                    int i01 = y1 * bSize + x0;
                    int i11 = y1 * bSize + x1;

                    double blR = LerpVal(LerpVal(bR[i00], bR[i10], wx), LerpVal(bR[i01], bR[i11], wx), wy);
                    double blG = LerpVal(LerpVal(bG[i00], bG[i10], wx), LerpVal(bG[i01], bG[i11], wx), wy);
                    double blB = LerpVal(LerpVal(bB[i00], bB[i10], wx), LerpVal(bB[i01], bB[i11], wx), wy);

                    double r = Math.Pow(AcesTonemap(hdrR[idx] + blR * 0.55), 1.0 / 2.2);
                    double g = Math.Pow(AcesTonemap(hdrG[idx] + blG * 0.55), 1.0 / 2.2);
                    double b = Math.Pow(AcesTonemap(hdrB[idx] + blB * 0.55), 1.0 / 2.2);

                    int aByte = Math.Max(0, Math.Min(255, (int)(aVal * 255.0)));
                    int rByte = Math.Max(0, Math.Min(255, (int)(r * aByte)));
                    int gByte = Math.Max(0, Math.Min(255, (int)(g * aByte)));
                    int bByte = Math.Max(0, Math.Min(255, (int)(b * aByte)));

                    pixels[idx] = (aByte << 24) | (rByte << 16) | (gByte << 8) | bByte;
                }
            });

            BitmapSource bitmap = BitmapSource.Create(size, size, 96, 96,
                PixelFormats.Pbgra32, null, pixels, size * 4);
            bitmap.Freeze();
            return bitmap;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (_stopwatch == null)
            {
                _stopwatch = Stopwatch.StartNew();
                _lastTimestamp = 0;
            }
            if (_timer == null)
            {
                _timer = new DispatcherTimer(DispatcherPriority.Render);
                _timer.Interval = TimeSpan.FromMilliseconds(_frameMs);
                _timer.Tick += OnTick;
            }
            _timer.Start();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_timer != null)
            {
                _timer.Stop();
            }
        }

        private void OnTick(object sender, EventArgs e)
        {
            double now = _stopwatch != null ? _stopwatch.Elapsed.TotalSeconds : _time + 0.033;
            double dt = Math.Max(0.001, Math.Min(0.1, now - _lastTimestamp));
            _lastTimestamp = now;

            _time += dt;
            _spin += dt * 0.055;

            BitmapSource currentTex;
            BitmapSource nextTex;
            lock (_cacheLock)
            {
                currentTex = _cachedTextures[_currentIndex];
                nextTex = _cachedTextures[_nextIndex];
            }

            if (currentTex != null && _textureFade < 1.0)
            {
                _textureFade = Math.Min(1.0, _textureFade + dt * 1.4);
            }

            if (_profiles.Count > 1 && currentTex != null)
            {
                _cycleElapsed += dt;
                if (!_transitioning && _cycleElapsed >= HoldDuration)
                {
                    if (nextTex != null)
                    {
                        _transitioning = true;
                    }
                    else
                    {
                        EnsureTextureAsync(_nextIndex);
                    }
                }

                if (_transitioning && _cycleElapsed >= CycleDuration)
                {
                    _currentIndex = _nextIndex;
                    _nextIndex = PickRandomOtherIndex(_currentIndex);
                    _cycleElapsed = 0.0;
                    _transitioning = false;
                    EnsureTextureAsync(_nextIndex);
                }
            }

            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext context)
        {
            double width = ActualWidth;
            double height = ActualHeight;
            if (width < 100 || height < 100)
            {
                return;
            }

            BitmapSource currentTex;
            BitmapSource nextTex;
            lock (_cacheLock)
            {
                currentTex = _cachedTextures[_currentIndex];
                nextTex = _cachedTextures[_nextIndex];
            }

            if (currentTex == null)
            {
                return;
            }

            context.PushOpacity(_textureFade);

            double unit = Math.Min(width, height);
            double cx = width / 2.0;
            double cy = height / 2.0;
            double outer = Math.Min(width * 0.48, Math.Max(760, unit * 0.78));
            double darkRadius = Math.Max(340, outer * 0.44);
            double inner = darkRadius * 0.98;
            const double ratio = 0.68;
            double turns = 2.55 + Math.Sin(_time * 0.06) * 0.12;

            double blend = 0.0;
            if (_transitioning && nextTex != null)
            {
                double t = (_cycleElapsed - HoldDuration) / FadeDuration;
                blend = SmoothStep(0.0, 1.0, t);
            }

            Color[] palette = CurrentPalette(blend);

            // 1:1 体积星云渲染层，带极其缓慢的呼吸与旋转
            double nebulaSize = Math.Max(width, height) * 0.92;
            double breath = 1.0 + Math.Sin(_time * 0.18) * 0.025;
            double drawDim = nebulaSize * breath;
            Rect nebulaRect = new Rect(cx - drawDim * 0.5, cy - drawDim * 0.5, drawDim, drawDim);

            context.PushTransform(new RotateTransform(_spin * 14.0, cx, cy));
            if (blend > 0.001 && nextTex != null)
            {
                context.PushOpacity(1.0 - blend);
                context.DrawImage(currentTex, nebulaRect);
                context.Pop();

                context.PushOpacity(blend);
                context.DrawImage(nextTex, nebulaRect);
                context.Pop();
            }
            else
            {
                context.DrawImage(currentTex, nebulaRect);
            }
            context.Pop();

            // 极轻微的中心柔光与可读性暗角（不遮挡 M42 星云核心）
            DrawCoreGlow(context, cx, cy, inner, ratio, palette);
            DrawCenterShade(context, cx, cy, darkRadius, ratio, palette);

            context.PushTransform(new RotateTransform(-18.0, cx, cy));
            DrawGalaxySheen(context, cx, cy, outer, ratio, palette);

            for (int i = 0; i < _activeFieldStars; i++)
            {
                FieldStar star = _fieldStars[i];
                double angle = star.Angle + _spin * 0.65;
                double radius = inner * 0.6 + (outer - inner * 0.6) * star.Radius;
                double x = cx + Math.Cos(angle) * radius;
                double y = cy + Math.Sin(angle) * radius * ratio;
                double twinkle = 0.5 + 0.5 * (0.5 + 0.5 * Math.Sin(_time * star.Speed + star.Phase));
                byte alpha = (byte)Math.Max(0, Math.Min(255, star.Alpha * twinkle * 255));
                Color color = ArmColor(star.Radius, palette);
                SolidColorBrush brush = new SolidColorBrush(WithAlpha(color, alpha));
                brush.Freeze();
                context.DrawEllipse(brush, null, new Point(x, y), star.Size, star.Size);
            }

            for (int i = 0; i < _activeArmStars; i++)
            {
                ArmStar star = _armStars[i];
                double x, y;
                ArmPoint(star.Arm, star.T, star.Jitter, star.Radial,
                    _spin, turns, inner * 0.65, outer, ratio, out x, out y);
                double twinkle = 0.55 + 0.45 * (0.5 + 0.5 * Math.Sin(_time * star.Speed + star.Phase));
                double armFactor = star.Arm == 0 ? 1.0 : 0.8;
                byte alpha = (byte)Math.Max(0, Math.Min(255,
                    star.Alpha * twinkle * armFactor * 255));
                Color color = ArmColor(star.T + star.ColorShift, palette);
                if (star.Bright)
                {
                    color = Lerp(color, palette[0], 0.45);
                }
                SolidColorBrush brush = new SolidColorBrush(WithAlpha(color, alpha));
                brush.Freeze();
                if (star.Bright)
                {
                    SolidColorBrush glow = new SolidColorBrush(WithAlpha(color, (byte)(alpha / 3)));
                    glow.Freeze();
                    context.DrawEllipse(glow, null, new Point(cx + x, cy + y),
                        star.Size * 4.2, star.Size * 4.2);
                }
                context.DrawEllipse(brush, null, new Point(cx + x, cy + y), star.Size, star.Size);
            }

            for (int i = 0; i < _activeKnots; i++)
            {
                Knot knot = _knots[i];
                double x, y;
                ArmPoint(knot.Arm, knot.T, knot.Jitter, knot.Radial,
                    _spin, turns, inner * 0.65, outer, ratio, out x, out y);
                double size = width * knot.Size;
                Color color = Lerp(palette[0], palette[1], 0.35);
                RadialGradientBrush brush = new RadialGradientBrush();
                brush.Center = new Point(0.5, 0.5);
                brush.GradientStops.Add(new GradientStop(
                    WithAlpha(color, (byte)(knot.Alpha * 255)), 0.0));
                brush.GradientStops.Add(new GradientStop(
                    WithAlpha(palette[1], (byte)(knot.Alpha * 60)), 0.55));
                brush.GradientStops.Add(new GradientStop(WithAlpha(color, 0), 1.0));
                brush.Freeze();
                context.DrawEllipse(brush, null, new Point(cx + x, cy + y), size, size);
                SolidColorBrush core = new SolidColorBrush(
                    WithAlpha(palette[0], (byte)(knot.Alpha * 220)));
                core.Freeze();
                context.DrawEllipse(core, null, new Point(cx + x, cy + y),
                    size * 0.25, size * 0.25);
            }

            context.Pop();
            context.Pop();
        }

        private void DrawGalaxySheen(DrawingContext context, double cx, double cy,
            double outer, double ratio, Color[] palette)
        {
            double angle = _time * 0.18;
            DrawSheen(context, cx, cy, outer, ratio, palette, angle, 24, 0.36);
            DrawSheen(context, cx, cy, outer, ratio, palette, angle + Math.PI, 12, 0.3);
        }

        private static void DrawSheen(DrawingContext context, double cx, double cy,
            double outer, double ratio, Color[] palette, double angle,
            byte alpha, double size)
        {
            double x = cx + Math.Cos(angle) * outer * 0.5;
            double y = cy + Math.Sin(angle) * outer * 0.5 * ratio;
            RadialGradientBrush brush = new RadialGradientBrush();
            brush.Center = new Point(0.5, 0.5);
            brush.GradientStops.Add(new GradientStop(
                Color.FromArgb(alpha, 255, 244, 252), 0.0));
            brush.GradientStops.Add(new GradientStop(
                WithAlpha(palette[0], (byte)(alpha / 2)), 0.4));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 255, 255, 255), 1.0));
            brush.Freeze();
            context.DrawEllipse(brush, null, new Point(x, y),
                outer * size, outer * size * ratio);
        }

        private static void DrawCenterShade(DrawingContext context, double cx, double cy,
            double darkRadius, double ratio, Color[] palette)
        {
            RadialGradientBrush shade = new RadialGradientBrush();
            shade.Center = new Point(0.5, 0.5);
            shade.GradientOrigin = new Point(0.5, 0.5);
            shade.RadiusX = 0.5;
            shade.RadiusY = 0.5;
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(52, 3, 4, 12), 0.0));
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(32, 3, 4, 12), 0.55));
            shade.GradientStops.Add(new GradientStop(WithAlpha(palette[1], 6), 0.82));
            shade.GradientStops.Add(new GradientStop(Color.FromArgb(0, 3, 4, 12), 1.0));
            shade.Freeze();
            context.DrawEllipse(shade, null, new Point(cx, cy),
                darkRadius * 0.85, darkRadius * 0.85 * ratio);
        }

        private static void DrawCoreGlow(DrawingContext context, double cx, double cy,
            double inner, double ratio, Color[] palette)
        {
            RadialGradientBrush halo = new RadialGradientBrush();
            halo.Center = new Point(0.5, 0.5);
            halo.GradientOrigin = new Point(0.5, 0.48);
            halo.RadiusX = 0.5;
            halo.RadiusY = 0.5;
            halo.GradientStops.Add(new GradientStop(WithAlpha(palette[0], 18), 0.0));
            halo.GradientStops.Add(new GradientStop(WithAlpha(palette[1], 12), 0.28));
            halo.GradientStops.Add(new GradientStop(WithAlpha(palette[2], 4), 0.55));
            halo.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 0.8));
            halo.Freeze();
            context.DrawEllipse(halo, null, new Point(cx, cy),
                inner * 1.35, inner * 1.35 * ratio);
        }

        private void ArmPoint(int arm, double t, double jitter, double radial,
            double spin, double turns, double inner, double outer, double ratio,
            out double x, out double y)
        {
            double radius = (inner + (outer - inner) * t) * radial;
            double angle = arm * (Math.PI * 2.0 / _armCount) + t * turns * Math.PI * 2 + jitter + spin;
            x = Math.Cos(angle) * radius;
            y = Math.Sin(angle) * radius * ratio;
        }

        private Color[] CurrentPalette(double blend)
        {
            Color[] cur = _profiles[_currentIndex].Colors;
            if (blend <= 0.001 || _nextIndex == _currentIndex)
            {
                return cur;
            }
            Color[] nxt = _profiles[_nextIndex].Colors;
            Color[] result = new Color[5];
            for (int i = 0; i < 5; i++)
            {
                result[i] = Lerp(cur[i], nxt[i], blend);
            }
            return result;
        }

        private static Color ArmColor(double t, Color[] palette)
        {
            double u = Math.Max(0, Math.Min(1, t));
            if (u < 0.12)
            {
                return Lerp(palette[1], palette[0], 1.0 - u / 0.12);
            }
            if (u < 0.42)
            {
                return Lerp(palette[1], palette[2], (u - 0.12) / 0.3);
            }
            if (u < 0.72)
            {
                return Lerp(palette[2], palette[3], (u - 0.42) / 0.3);
            }
            return Lerp(palette[3], palette[4], (u - 0.72) / 0.28);
        }

        private static double Fbm3D(double x, double y, double z, int seed, int octaves)
        {
            double val = 0.0;
            double amp = 0.5;
            double freq = 1.0;
            for (int i = 0; i < octaves; i++)
            {
                val += amp * Noise3D(x * freq, y * freq, z * freq, seed + i * 31);
                freq *= 2.05;
                amp *= 0.5;
            }
            return val;
        }

        private static double Noise3D(double x, double y, double z, int seed)
        {
            int ix = (int)Math.Floor(x);
            int iy = (int)Math.Floor(y);
            int iz = (int)Math.Floor(z);
            double fx = x - ix;
            double fy = y - iy;
            double fz = z - iz;
            double ux = fx * fx * (3.0 - 2.0 * fx);
            double uy = fy * fy * (3.0 - 2.0 * fy);
            double uz = fz * fz * (3.0 - 2.0 * fz);

            double c000 = Hash3(ix, iy, iz, seed);
            double c100 = Hash3(ix + 1, iy, iz, seed);
            double c010 = Hash3(ix, iy + 1, iz, seed);
            double c110 = Hash3(ix + 1, iy + 1, iz, seed);
            double c001 = Hash3(ix, iy, iz + 1, seed);
            double c101 = Hash3(ix + 1, iy, iz + 1, seed);
            double c011 = Hash3(ix, iy + 1, iz + 1, seed);
            double c111 = Hash3(ix + 1, iy + 1, iz + 1, seed);

            double x00 = c000 + (c100 - c000) * ux;
            double x10 = c010 + (c110 - c010) * ux;
            double x01 = c001 + (c101 - c001) * ux;
            double x11 = c011 + (c111 - c011) * ux;

            double y0 = x00 + (x10 - x00) * uy;
            double y1 = x01 + (x11 - x01) * uy;
            return y0 + (y1 - y0) * uz;
        }

        private static double Hash3(int x, int y, int z, int seed)
        {
            unchecked
            {
                int n = x * 374761393 + y * 668265263 + z * 1442695041 + seed * 1597334677;
                n = (n ^ (n >> 13)) * 1274126177;
                return ((n ^ (n >> 16)) & 0x7fffffff) / 2147483647.0;
            }
        }

        private static double PhaseHG(double cosTheta, double g)
        {
            double g2 = g * g;
            double denom = Math.Max(0.05, 1.0 + g2 - 2.0 * g * cosTheta);
            return (1.0 - g2) / (4.0 * Math.PI * denom * Math.Sqrt(denom));
        }

        private static double AcesTonemap(double x)
        {
            double v = (x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14);
            return v < 0.0 ? 0.0 : (v > 1.0 ? 1.0 : v);
        }

        private static double SmoothStep(double edge0, double edge1, double x)
        {
            double t = Math.Max(0, Math.Min(1, (x - edge0) / (edge1 - edge0)));
            return t * t * (3 - 2 * t);
        }

        private static double LerpVal(double a, double b, double t)
        {
            return a + (b - a) * t;
        }

        private static Color Lerp(Color a, Color b, double amount)
        {
            if (amount <= 0) return a;
            if (amount >= 1) return b;
            return Color.FromRgb(
                (byte)(a.R + (b.R - a.R) * amount),
                (byte)(a.G + (b.G - a.G) * amount),
                (byte)(a.B + (b.B - a.B) * amount));
        }

        private static Color WithAlpha(Color color, byte alpha)
        {
            return Color.FromArgb(alpha, color.R, color.G, color.B);
        }
    }
}
