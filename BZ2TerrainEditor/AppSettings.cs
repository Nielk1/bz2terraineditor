using System;
using System.IO;
using System.Text.Json;

namespace BZ2TerrainEditor
{
    /// <summary>
    /// Lightweight application settings stored as JSON in %LOCALAPPDATA%.
    /// Replaces the legacy System.Configuration / Properties.Settings approach.
    /// </summary>
    internal sealed class AppSettings
    {
        private static readonly object _lock = new();
        private static AppSettings _instance;

        public string OpenFileInitialDirectory { get; set; }
        public string SaveFileInitialDirectory { get; set; }

        private static string SettingsPath =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BZCCTerrainEditor",
                "settings.json");

        public static AppSettings Default
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = Load();
                    }
                }
                return _instance;
            }
        }

        private static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    string json = File.ReadAllText(SettingsPath);
                    AppSettings loaded = JsonSerializer.Deserialize<AppSettings>(json);
                    if (loaded != null)
                        return loaded;
                }
            }
            catch
            {
                // Corrupt or unreadable settings – fall back to defaults
            }

            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                string dir = Path.GetDirectoryName(SettingsPath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsPath, json);
            }
            catch
            {
                // Best-effort – settings persistence should never crash the app
            }
        }
    }
}