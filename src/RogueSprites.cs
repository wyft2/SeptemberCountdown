using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SeptemberCountdown
{
    /// <summary>
    /// 内嵌的 Kenney Micro Roguelike（CC0）像素素材。
    /// </summary>
    internal static class RogueSprites
    {
        private static readonly Dictionary<string, ImageSource> Cache =
            new Dictionary<string, ImageSource>();

        internal static ImageSource Get(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }
            ImageSource image;
            if (Cache.TryGetValue(name, out image))
            {
                return image;
            }
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                using (System.IO.Stream stream = assembly.GetManifestResourceStream(
                    "SeptemberCountdown.Assets.Rogue." + name + ".png"))
                {
                    if (stream == null)
                    {
                        Cache[name] = null;
                        return null;
                    }
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                    bitmap.Freeze();
                    Cache[name] = bitmap;
                    return bitmap;
                }
            }
            catch
            {
                Cache[name] = null;
                return null;
            }
        }
    }
}
