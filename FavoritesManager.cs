using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace SimpleFileExplorer
{
    public static class FavoritesManager
    {
        private static readonly string filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SimpleFileExplorer",
            "favorites.json");

        private static HashSet<string> favorites = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static IEnumerable<string> Favorites => favorites;

        public static void Load()
        {
            try
            {
                var dir = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                if (File.Exists(filePath))
                {
                    var json = File.ReadAllText(filePath);
                    var list = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
                    favorites = new HashSet<string>(list.Where(s => !string.IsNullOrEmpty(s)), StringComparer.OrdinalIgnoreCase);
                }
            }
            catch { favorites = new HashSet<string>(StringComparer.OrdinalIgnoreCase); }
        }

        public static void Save()
        {
            try
            {
                var dir = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                var distinct = favorites.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                File.WriteAllText(filePath, JsonSerializer.Serialize(distinct, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch { }
        }

        public static bool Add(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            if (!File.Exists(path) && !Directory.Exists(path)) return false;
            var added = favorites.Add(path);
            if (added) Save();
            return added;
        }

        public static bool Remove(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            var removed = favorites.RemoveWhere(s => string.Equals(s, path, StringComparison.OrdinalIgnoreCase)) > 0;
            if (removed) Save();
            return removed;
        }

        public static bool Contains(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            return favorites.Contains(path);
        }
    }
}
