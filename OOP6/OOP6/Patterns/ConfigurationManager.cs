using System;
using System.IO;
using System.Text.Json;

namespace OOP6.Patterns
{
    /// Паттерн SINGLETON
    /// Управляет глобальными настройками приложения.
    /// Гарантирует единственный экземпляр конфигурации в приложении.
    public sealed class ConfigurationManager
    {
        private static ConfigurationManager _instance;
        private static readonly object _lock = new object();

        private AppConfiguration _config;
        private readonly string _configFilePath;

        // Приватный конструктор предотвращает создание экземпляров извне
        private ConfigurationManager()
        {
            _configFilePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "app_config.json");
            LoadConfiguration();
        }

        // Глобальная точка доступа к единственному экземпляру
        // Thread-safe реализация (Double-Check Locking)
        public static ConfigurationManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new ConfigurationManager();
                        }
                    }
                }
                return _instance;
            }
        }

        public AppConfiguration Config => _config;

        private void LoadConfiguration()
        {
            try
            {
                if (File.Exists(_configFilePath))
                {
                    string json = File.ReadAllText(_configFilePath);
                    _config = JsonSerializer.Deserialize<AppConfiguration>(json);
                    System.Diagnostics.Debug.WriteLine("[SINGLETON] Configuration loaded from file");
                }
                else
                {
                    _config = new AppConfiguration();
                    SaveConfiguration();
                    System.Diagnostics.Debug.WriteLine("[SINGLETON] Created default configuration");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SINGLETON] Error loading config: {ex.Message}");
                _config = new AppConfiguration();
            }
        }

        public void SaveConfiguration()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_config, options);
                File.WriteAllText(_configFilePath, json);
                System.Diagnostics.Debug.WriteLine("[SINGLETON] Configuration saved to file");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SINGLETON] Error saving config: {ex.Message}");
            }
        }

        public void UpdateSetting(string key, object value)
        {
            switch (key)
            {
                case "LastUsedProcessor":
                    _config.LastUsedProcessor = value?.ToString();
                    break;
                case "AutoSaveEnabled":
                    _config.AutoSaveEnabled = (bool)value;
                    break;
                case "DefaultShapeColor":
                    _config.DefaultShapeColor = value?.ToString();
                    break;
                case "ShowGridOnCanvas":
                    _config.ShowGridOnCanvas = (bool)value;
                    break;
            }
            SaveConfiguration();
            System.Diagnostics.Debug.WriteLine($"[SINGLETON] Updated setting: {key} = {value}");
        }

        public string GetSetting(string key)
        {
            switch (key)
            {
                case "LastUsedProcessor":
                    return _config.LastUsedProcessor;
                case "DefaultShapeColor":
                    return _config.DefaultShapeColor;
                default:
                    return null;
            }
        }
    }

    /// Класс конфигурации приложения
    [Serializable]
    public class AppConfiguration
    {
        public string LastUsedProcessor { get; set; } = "JSON Processor";
        public bool AutoSaveEnabled { get; set; } = false;
        public string DefaultShapeColor { get; set; } = "Black";
        public int MaxRecentFiles { get; set; } = 5;
        public bool ShowGridOnCanvas { get; set; } = false;
    }
}