using OOP4.PluginCore;
using OOP4;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace OOP4.PluginCore
{
    /// Manages the loading and registration of shape plugins.
    /// Scans a specified directory for DLL files and loads all valid plugins.
    public class PluginManager
    {
        private readonly List<IShapePlugin> _loadedPlugins = new List<IShapePlugin>();
        private readonly string _pluginDirectory;

        /// Initializes a new instance of the PluginManager.
        public PluginManager(string pluginDirectory)
        {
            _pluginDirectory = pluginDirectory;
        }

        /// Loads all plugins from the plugin directory.
        /// Each DLL is scanned for classes implementing IShapePlugin.
        public int LoadPlugins()
        {
            // Create plugin directory if it doesn't exist
            if (!Directory.Exists(_pluginDirectory))
            {
                Directory.CreateDirectory(_pluginDirectory);
                return 0;
            }

            // Get all DLL files in the plugin directory
            string[] dllFiles = Directory.GetFiles(_pluginDirectory, "*.dll");

            foreach (string dllFile in dllFiles)
            {
                try
                {
                    LoadPluginFromAssembly(dllFile);
                }
                catch (Exception ex)
                {
                    // Log error but continue loading other plugins
                    MessageBox.Show($"Ошибка загрузки плагина {Path.GetFileName(dllFile)}: {ex.Message}",
                        "Ошибка плагина", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            return _loadedPlugins.Count;
        }

        /// Loads plugin from a specific assembly file.
        private void LoadPluginFromAssembly(string assemblyPath)
        {
            // Load the assembly
            Assembly assembly = Assembly.LoadFrom(assemblyPath);

            // Find all types that implement IShapePlugin
            Type pluginType = typeof(IShapePlugin);
            Type[] types = assembly.GetTypes();

            foreach (Type type in types)
            {
                // Check if type implements IShapePlugin and is not abstract
                if (pluginType.IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
                {
                    // Create an instance of the plugin
                    IShapePlugin plugin = (IShapePlugin)Activator.CreateInstance(type);
                    _loadedPlugins.Add(plugin);
                }
            }
        }

        /// Registers all loaded plugins with the ShapeFactory and DrawerFactory.
        public void RegisterPlugins()
        {
            foreach (IShapePlugin plugin in _loadedPlugins)
            {
                try
                {
                    // Register the shape creator in ShapeFactory
                    ShapeFactory.RegisterShape(plugin.ShapeName, plugin.CreateShape);

                    // Register the drawer in DrawerFactory
                    DrawerFactory.RegisterDrawer(plugin.ShapeType, plugin.CreateDrawer());
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка регистрации плагина {plugin.ShapeName}: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// Gets a plugin by its shape name.
        public IShapePlugin GetPlugin(string shapeName)
        {
            return _loadedPlugins.FirstOrDefault(p => p.ShapeName == shapeName);
        }

        /// Gets all loaded plugins.
        public IEnumerable<IShapePlugin> GetAllPlugins()
        {
            return _loadedPlugins.AsReadOnly();
        }

        /// Gets the count of loaded plugins.
        public int PluginCount => _loadedPlugins.Count;
    }
}