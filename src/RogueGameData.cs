using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace SeptemberCountdown
{
    internal enum RogueSlot
    {
        Weapon,
        Armor,
        Relic
    }

    internal enum RogueRarity
    {
        Common,
        Rare,
        Epic
    }

    internal enum RogueStat
    {
        Damage,
        AttackSpeed,
        MaxHp,
        Armor,
        Speed,
        Crit,
        Lifesteal,
        Projectiles,
        Range,
        Regen,
        Aoe,
        Pierce
    }

    internal sealed class RogueCharacterDef
    {
        internal string Name;
        internal string Code;
        internal string Description;
        internal string Passive;
        internal string Sprite;
        internal Color Color;
        internal double MaxHp;
        internal double Damage;
        internal double Interval;
        internal double Speed;
        internal double Range;
        internal int Projectiles;
        internal double Crit;
        internal double Armor;
        internal double Lifesteal;
        internal double Aoe;
        internal bool Melee;
    }

    internal sealed class RogueItem
    {
        internal string Name;
        internal RogueSlot Slot;
        internal RogueRarity Rarity;
        internal Dictionary<RogueStat, double> Mods =
            new Dictionary<RogueStat, double>();

        internal string SlotName
        {
            get
            {
                if (Slot == RogueSlot.Weapon) return "武器";
                if (Slot == RogueSlot.Armor) return "护甲";
                return "义体";
            }
        }

        internal string Icon
        {
            get
            {
                if (Slot == RogueSlot.Weapon) return "item_weapon";
                if (Slot == RogueSlot.Armor) return "item_armor";
                return "item_relic";
            }
        }

        internal string RarityName
        {
            get
            {
                if (Rarity == RogueRarity.Epic) return "史诗";
                if (Rarity == RogueRarity.Rare) return "稀有";
                return "普通";
            }
        }

        internal Color RarityColor
        {
            get
            {
                if (Rarity == RogueRarity.Epic) return Color.FromRgb(255, 42, 109);
                if (Rarity == RogueRarity.Rare) return Color.FromRgb(0, 240, 255);
                return Color.FromRgb(180, 195, 210);
            }
        }

        internal string Description
        {
            get
            {
                List<string> parts = new List<string>();
                foreach (KeyValuePair<RogueStat, double> pair in Mods)
                {
                    parts.Add(FormatMod(pair.Key, pair.Value));
                }
                return string.Join("  ", parts.ToArray());
            }
        }

        private static string FormatMod(RogueStat stat, double value)
        {
            switch (stat)
            {
                case RogueStat.Damage: return Signed(value, " 伤害");
                case RogueStat.AttackSpeed: return Signed(value * 100, "% 攻速");
                case RogueStat.MaxHp: return Signed(value, " 生命");
                case RogueStat.Armor: return Signed(value, " 护甲");
                case RogueStat.Speed: return Signed(value * 100, "% 移速");
                case RogueStat.Crit: return Signed(value * 100, "% 暴击");
                case RogueStat.Lifesteal: return Signed(value * 100, "% 吸血");
                case RogueStat.Projectiles: return Signed(value, " 弹道");
                case RogueStat.Range: return Signed(value, " 射程");
                case RogueStat.Regen: return Signed(value, " 再生");
                case RogueStat.Aoe: return Signed(value, " 范围");
                case RogueStat.Pierce: return Signed(value, " 穿透");
            }
            return "";
        }

        private static string Signed(double value, string suffix)
        {
            string sign = value >= 0 ? "+" : "";
            return sign + value.ToString("0.#") + suffix;
        }
    }

    internal sealed class RogueStats
    {
        internal double MaxHp;
        internal double Damage;
        internal double Interval;
        internal double Speed;
        internal double Range;
        internal int Projectiles;
        internal double Crit;
        internal double Armor;
        internal double Lifesteal;
        internal double Regen;
        internal double Aoe;
        internal int Pierce;
    }

    internal static class RogueContent
    {
        internal static readonly RogueCharacterDef[] Characters = BuildCharacters();
        internal static readonly RogueItem[] Items = BuildItems();

        private static RogueCharacterDef[] BuildCharacters()
        {
            return new RogueCharacterDef[]
            {
                new RogueCharacterDef
                {
                    Name = "赤刃",
                    Code = "RONIN",
                    Description = "高生命近战，贴脸横扫。",
                    Passive = "近战范围伤害，自带 2% 吸血。",
                    Sprite = "hero_ronin",
                    Color = Color.FromRgb(255, 42, 109),
                    MaxHp = 150, Damage = 16, Interval = 0.42, Speed = 225,
                    Range = 118, Projectiles = 0, Crit = 0.15, Armor = 2,
                    Lifesteal = 0.02, Aoe = 0, Melee = true
                },
                new RogueCharacterDef
                {
                    Name = "游侠",
                    Code = "RANGER",
                    Description = "高速远程，射程最远。",
                    Passive = "移动速度快，基础暴击 20%。",
                    Sprite = "hero_ranger",
                    Color = Color.FromRgb(0, 240, 255),
                    MaxHp = 105, Damage = 10, Interval = 0.22, Speed = 260,
                    Range = 440, Projectiles = 1, Crit = 0.20, Armor = 0,
                    Lifesteal = 0, Aoe = 0, Melee = false
                },
                new RogueCharacterDef
                {
                    Name = "术士",
                    Code = "NETRUNNER",
                    Description = "高频电弧，范围清场。",
                    Passive = "攻击附带小范围电弧，生命较低。",
                    Sprite = "hero_netrunner",
                    Color = Color.FromRgb(252, 238, 10),
                    MaxHp = 88, Damage = 7, Interval = 0.16, Speed = 215,
                    Range = 390, Projectiles = 1, Crit = 0.10, Armor = 1,
                    Lifesteal = 0, Aoe = 26, Melee = false
                }
            };
        }

        private static void Add(List<RogueItem> list, string name, RogueSlot slot,
            RogueRarity rarity, params object[] mods)
        {
            RogueItem item = new RogueItem();
            item.Name = name;
            item.Slot = slot;
            item.Rarity = rarity;
            for (int i = 0; i + 1 < mods.Length; i += 2)
            {
                item.Mods[(RogueStat)mods[i]] = Convert.ToDouble(mods[i + 1]);
            }
            list.Add(item);
        }

        private static RogueItem[] BuildItems()
        {
            List<RogueItem> list = new List<RogueItem>();
            Add(list, "军用突击枪", RogueSlot.Weapon, RogueRarity.Common,
                RogueStat.Damage, 4, RogueStat.Range, 35);
            Add(list, "智能手枪", RogueSlot.Weapon, RogueRarity.Rare,
                RogueStat.Damage, 3, RogueStat.AttackSpeed, 0.18, RogueStat.Projectiles, 1);
            Add(list, "等离子刃", RogueSlot.Weapon, RogueRarity.Rare,
                RogueStat.Damage, 9, RogueStat.Range, -20, RogueStat.Crit, 0.06);
            Add(list, "纳米霰弹", RogueSlot.Weapon, RogueRarity.Epic,
                RogueStat.Projectiles, 2, RogueStat.Damage, -2, RogueStat.Range, -45);
            Add(list, "磁轨炮", RogueSlot.Weapon, RogueRarity.Epic,
                RogueStat.Damage, 16, RogueStat.AttackSpeed, -0.12, RogueStat.Pierce, 1);
            Add(list, "连锁电弧", RogueSlot.Weapon, RogueRarity.Epic,
                RogueStat.Damage, 5, RogueStat.Aoe, 34, RogueStat.AttackSpeed, 0.10);

            Add(list, "防弹背心", RogueSlot.Armor, RogueRarity.Common,
                RogueStat.MaxHp, 30, RogueStat.Armor, 2);
            Add(list, "纳米纤维", RogueSlot.Armor, RogueRarity.Common,
                RogueStat.Speed, 0.08, RogueStat.MaxHp, 12);
            Add(list, "反应装甲", RogueSlot.Armor, RogueRarity.Rare,
                RogueStat.Armor, 4, RogueStat.Speed, -0.04, RogueStat.MaxHp, 20);
            Add(list, "再生皮肤", RogueSlot.Armor, RogueRarity.Rare,
                RogueStat.Regen, 1.2, RogueStat.MaxHp, 15);
            Add(list, "义体骨骼", RogueSlot.Armor, RogueRarity.Epic,
                RogueStat.MaxHp, 45, RogueStat.Armor, 3, RogueStat.Speed, -0.03);
            Add(list, "光学迷彩", RogueSlot.Armor, RogueRarity.Epic,
                RogueStat.Crit, 0.08, RogueStat.Speed, 0.10, RogueStat.Armor, 1);

            Add(list, "暴击芯片", RogueSlot.Relic, RogueRarity.Common,
                RogueStat.Crit, 0.06);
            Add(list, "吸血义体", RogueSlot.Relic, RogueRarity.Rare,
                RogueStat.Lifesteal, 0.04, RogueStat.Damage, 2);
            Add(list, "神经加速", RogueSlot.Relic, RogueRarity.Rare,
                RogueStat.Speed, 0.12);
            Add(list, "弹道处理器", RogueSlot.Relic, RogueRarity.Epic,
                RogueStat.Projectiles, 1, RogueStat.Range, 30);
            Add(list, "火力核心", RogueSlot.Relic, RogueRarity.Epic,
                RogueStat.Damage, 8, RogueStat.AttackSpeed, -0.05);
            Add(list, "瞄准辅助", RogueSlot.Relic, RogueRarity.Common,
                RogueStat.Range, 70, RogueStat.Crit, 0.03);
            Add(list, "战术目镜", RogueSlot.Relic, RogueRarity.Rare,
                RogueStat.Crit, 0.06, RogueStat.Range, 50);
            Add(list, "肾上腺素", RogueSlot.Relic, RogueRarity.Rare,
                RogueStat.AttackSpeed, 0.18, RogueStat.MaxHp, -10);
            Add(list, "纳米修复", RogueSlot.Relic, RogueRarity.Epic,
                RogueStat.Regen, 1.8, RogueStat.MaxHp, 20);
            Add(list, "收割协议", RogueSlot.Relic, RogueRarity.Epic,
                RogueStat.Lifesteal, 0.035, RogueStat.Damage, 4);
            Add(list, "超频芯片", RogueSlot.Relic, RogueRarity.Epic,
                RogueStat.AttackSpeed, 0.22, RogueStat.Armor, -1);
            Add(list, "力场发生器", RogueSlot.Relic, RogueRarity.Rare,
                RogueStat.Armor, 4, RogueStat.MaxHp, 18);

            return list.ToArray();
        }

        internal static RogueStats BuildStats(RogueCharacterDef ch,
            Dictionary<RogueSlot, RogueItem> equipment)
        {
            RogueStats s = new RogueStats();
            s.MaxHp = ch.MaxHp;
            s.Damage = ch.Damage;
            s.Interval = ch.Interval;
            s.Speed = ch.Speed;
            s.Range = ch.Range;
            s.Projectiles = ch.Projectiles;
            s.Crit = ch.Crit;
            s.Armor = ch.Armor;
            s.Lifesteal = ch.Lifesteal;
            s.Regen = 0;
            s.Aoe = ch.Aoe;
            s.Pierce = 0;

            double attackSpeed = 0;
            double speedBonus = 0;
            if (equipment != null)
            {
                foreach (RogueItem item in equipment.Values)
                {
                    foreach (KeyValuePair<RogueStat, double> pair in item.Mods)
                    {
                        switch (pair.Key)
                        {
                            case RogueStat.Damage: s.Damage += pair.Value; break;
                            case RogueStat.AttackSpeed: attackSpeed += pair.Value; break;
                            case RogueStat.MaxHp: s.MaxHp += pair.Value; break;
                            case RogueStat.Armor: s.Armor += pair.Value; break;
                            case RogueStat.Speed: speedBonus += pair.Value; break;
                            case RogueStat.Crit: s.Crit += pair.Value; break;
                            case RogueStat.Lifesteal: s.Lifesteal += pair.Value; break;
                            case RogueStat.Projectiles: s.Projectiles += (int)Math.Round(pair.Value); break;
                            case RogueStat.Range: s.Range += pair.Value; break;
                            case RogueStat.Regen: s.Regen += pair.Value; break;
                            case RogueStat.Aoe: s.Aoe += pair.Value; break;
                            case RogueStat.Pierce: s.Pierce += (int)Math.Round(pair.Value); break;
                        }
                    }
                }
            }

            s.Interval = Math.Max(0.07, ch.Interval / (1 + attackSpeed));
            s.Speed = Math.Max(90, ch.Speed * (1 + speedBonus));
            s.MaxHp = Math.Max(30, s.MaxHp);
            s.Damage = Math.Max(2, s.Damage);
            s.Crit = Math.Max(0, Math.Min(0.75, s.Crit));
            s.Lifesteal = Math.Max(0, Math.Min(0.35, s.Lifesteal));
            s.Armor = Math.Max(0, s.Armor);
            s.Range = Math.Max(80, s.Range);
            s.Aoe = Math.Max(0, s.Aoe);
            s.Projectiles = Math.Max(ch.Melee ? 0 : 1, s.Projectiles);
            return s;
        }

        internal static List<RogueItem> RollRewards(Random random, int wave, int count)
        {
            List<RogueItem> picked = new List<RogueItem>();
            List<RogueItem> pool = new List<RogueItem>();
            for (int i = 0; i < Items.Length; i++)
            {
                RogueItem item = Items[i];
                double weight = item.Rarity == RogueRarity.Common ? 1.0
                    : (item.Rarity == RogueRarity.Rare ? (wave >= 2 ? 1.25 : 0.2)
                        : (wave >= 4 ? 0.8 : 0.05));
                if (random.NextDouble() <= weight)
                {
                    pool.Add(item);
                }
            }
            if (pool.Count < count)
            {
                pool.Clear();
                pool.AddRange(Items);
            }
            while (picked.Count < count && pool.Count > 0)
            {
                int index = random.Next(pool.Count);
                picked.Add(pool[index]);
                pool.RemoveAt(index);
            }
            return picked;
        }
    }
}
