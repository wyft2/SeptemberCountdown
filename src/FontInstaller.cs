using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace SeptemberCountdown
{
    internal static class FontInstaller
    {
        private const string FontFileName = "PinyonScript-Regular.ttf";
        private const string FontRegistryName = "Pinyon Script (TrueType)";
        private const uint WM_FONTCHANGE = 0x001D;
        private static readonly IntPtr HWND_BROADCAST = new IntPtr(0xffff);

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int AddFontResourceEx(string fileName, uint flags, IntPtr reserved);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        internal static void EnsureInstalled()
        {
            try
            {
                string targetDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Microsoft", "Windows", "Fonts");
                Directory.CreateDirectory(targetDir);
                string target = Path.Combine(targetDir, FontFileName);
                bool copied = false;

                if (!File.Exists(target))
                {
                    using (Stream source = Assembly.GetExecutingAssembly()
                        .GetManifestResourceStream("SeptemberCountdown.Assets.PinyonScript-Regular.ttf"))
                    {
                        if (source == null)
                        {
                            return;
                        }
                        using (FileStream output = File.Create(target))
                        {
                            source.CopyTo(output);
                        }
                        copied = true;
                    }
                }

                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(
                    @"Software\Microsoft\Windows NT\CurrentVersion\Fonts"))
                {
                    if (key != null)
                    {
                        object current = key.GetValue(FontRegistryName);
                        if (current == null || !string.Equals(current.ToString(), target,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            key.SetValue(FontRegistryName, target, RegistryValueKind.String);
                            copied = true;
                        }
                    }
                }

                AddFontResourceEx(target, 0, IntPtr.Zero);
                if (copied)
                {
                    PostMessage(HWND_BROADCAST, WM_FONTCHANGE, IntPtr.Zero, IntPtr.Zero);
                }
            }
            catch
            {
            }
        }
    }
}
