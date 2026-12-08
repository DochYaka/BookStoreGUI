using BookStoreGUI.Models;
using System.IO;
using System.Text.Json;

namespace BookStoreGUI.Services.Themes
{
    public class AppSettings
    {
        public bool IsDarkTheme { get; set; } = true;
        public bool IsCompact { get; set; } = false;

        public double FontScale { get; set; } = 1.0;

        public List<HotkeySetting> Hotkeys { get; set; } = new();

        private static readonly string FilePath = "settings.json";

        public static List<HotkeySetting> DefaultHotkeys() => new()
        {
            new() { Action = "Run",    Gesture = "F5" },
            new() { Action = "Export", Gesture = "Ctrl+E" },
            new() { Action = "Search", Gesture = "Ctrl+F" },
            new() { Action = "Save",   Gesture = "Ctrl+S" }
        };

        public static AppSettings Load()
        {
            if (!File.Exists(FilePath))
            {
                var fresh = new AppSettings { Hotkeys = DefaultHotkeys() };
                return fresh;
            }

            try
            {
                string json = File.ReadAllText(FilePath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();

                if (settings.Hotkeys == null || settings.Hotkeys.Count == 0)
                    settings.Hotkeys = DefaultHotkeys();

                return settings;
            }
            catch
            {
                return new AppSettings { Hotkeys = DefaultHotkeys() };
            }

        }

        public void Save()
        {
            try
            {
                string json = JsonSerializer.Serialize(this);
                File.WriteAllText(FilePath, json);
            }
            catch { }
        }
    }
}