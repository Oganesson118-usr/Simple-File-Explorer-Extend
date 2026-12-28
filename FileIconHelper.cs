using System;
using System.IO;
using System.Drawing;
using System.Runtime.InteropServices;

namespace SimpleFileExplorer
{
    public static class FileIconHelper
    {
        private const uint SHGFI_ICON = 0x100;
        private const uint SHGFI_LARGEICON = 0x0;
        private const uint SHGFI_SMALLICON = 0x1;

        [StructLayout(LayoutKind.Sequential)]
        private struct SHFILEINFO
        {
            public IntPtr hIcon;
            public int iIcon;
            public uint dwAttributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szDisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string szTypeName;
        }

        [DllImport("shell32.dll")]
        private static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, ref SHFILEINFO psfi, uint cbSizeFileInfo, uint uFlags);

        [DllImport("user32.dll")]
        private static extern int DestroyIcon(IntPtr hIcon);

        private static Icon cachedFolderIcon = null;
        private static readonly object cacheLock = new object();
        private static readonly System.Collections.Generic.Dictionary<string, Icon> cachedFileIcons = new System.Collections.Generic.Dictionary<string, Icon>(StringComparer.OrdinalIgnoreCase);

        public static Icon GetFolderIcon(bool large = true)
        {
            if (cachedFolderIcon != null)
                return cachedFolderIcon;

            SHFILEINFO shinfo = new SHFILEINFO();
            uint flags = SHGFI_ICON | (large ? SHGFI_LARGEICON : SHGFI_SMALLICON);
            SHGetFileInfo(@"C:\Windows", 0, ref shinfo, (uint)Marshal.SizeOf(shinfo), flags);

            if (shinfo.hIcon != IntPtr.Zero)
            {
                cachedFolderIcon = (Icon)Icon.FromHandle(shinfo.hIcon).Clone();
                DestroyIcon(shinfo.hIcon);
                return cachedFolderIcon;
            }
            return SystemIcons.WinLogo;
        }

        public static Icon GetFileIcon(string filePath, bool large = true)
        {
            string ext = Path.GetExtension(filePath ?? "").ToLowerInvariant();
            string key = (large ? "L_" : "S_") + (string.IsNullOrEmpty(ext) ? "__default" : ext);

            lock (cacheLock)
            {
                if (cachedFileIcons.TryGetValue(key, out var cached))
                {
                    return (Icon)cached.Clone();
                }
            }

            SHFILEINFO shinfo = new SHFILEINFO();
            uint flags = SHGFI_ICON | (large ? SHGFI_LARGEICON : SHGFI_SMALLICON);
            SHGetFileInfo(filePath, 0, ref shinfo, (uint)Marshal.SizeOf(shinfo), flags);

            if (shinfo.hIcon != IntPtr.Zero)
            {
                Icon icon = (Icon)Icon.FromHandle(shinfo.hIcon).Clone();
                DestroyIcon(shinfo.hIcon);
                lock (cacheLock)
                {
                    try { cachedFileIcons[key] = (Icon)icon.Clone(); } catch { }
                }
                return icon;
            }
            return SystemIcons.Application;
        }

        public static Icon GetDriveIcon(string driveRoot, bool large = true)
        {
            SHFILEINFO shinfo = new SHFILEINFO();
            uint flags = SHGFI_ICON | (large ? SHGFI_LARGEICON : SHGFI_SMALLICON);
            SHGetFileInfo(driveRoot, 0, ref shinfo, (uint)Marshal.SizeOf(shinfo), flags);
            if (shinfo.hIcon != IntPtr.Zero)
            {
                Icon icon = (Icon)Icon.FromHandle(shinfo.hIcon).Clone();
                DestroyIcon(shinfo.hIcon);
                return icon;
            }
            return SystemIcons.WinLogo;
        }

        public static void ReleaseCachedIcons()
        {
            if (cachedFolderIcon != null)
            {
                cachedFolderIcon.Dispose();
                cachedFolderIcon = null;
            }
            lock (cacheLock)
            {
                foreach (var kv in cachedFileIcons)
                {
                    try { kv.Value.Dispose(); } catch { }
                }
                cachedFileIcons.Clear();
            }
        }
    }
}
