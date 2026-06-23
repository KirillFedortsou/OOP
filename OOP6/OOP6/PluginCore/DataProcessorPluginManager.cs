using OOP6.PluginCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace OOP6.PluginCore
{
    /// <summary>
    /// Manages data processor plugins
    /// </summary>
    public class DataProcessorPluginManager
    {
        private readonly List<IDataProcessorPlugin> _loadedProcessors = new List<IDataProcessorPlugin>();
        private readonly string _pluginDirectory;

        public DataProcessorPluginManager(string pluginDirectory)
        {
            _pluginDirectory = pluginDirectory;

            // Subscribe to assembly resolve event
            AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;
        }

        /// <summary>
        /// Resolves missing assemblies from plugin directory
        /// </summary>
        private Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
        {
            try
            {
                string assemblyName = new AssemblyName(args.Name).Name;

                // Try to find in plugin directory
                string[] searchPaths = new[]
                {
                    _pluginDirectory,
                    AppDomain.CurrentDomain.BaseDirectory,
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins", "Processors")
                };

                foreach (string searchPath in searchPaths)
                {
                    if (!Directory.Exists(searchPath))
                        continue;

                    string assemblyPath = Path.Combine(searchPath, assemblyName + ".dll");
                    if (File.Exists(assemblyPath))
                    {
                        return Assembly.LoadFrom(assemblyPath);
                    }
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        /// Loads all data processor plugins from the directory
        public int LoadPlugins()
        {
            if (!Directory.Exists(_pluginDirectory))
            {
                Directory.CreateDirectory(_pluginDirectory);
                return 0;
            }

            string[] dllFiles = Directory.GetFiles(_pluginDirectory, "*.dll");

            foreach (string dllFile in dllFiles)
            {
                try
                {
                    // Skip if it's not a plugin assembly
                    string fileName = Path.GetFileName(dllFile).ToLower();
                    if (fileName.StartsWith("system.") ||
                        fileName.StartsWith("microsoft.") ||
                        fileName == "oop5.exe" ||
                        fileName == "oop5.dll")
                    {
                        continue;
                    }

                    LoadProcessorFromAssembly(dllFile);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка загрузки {Path.GetFileName(dllFile)}: {ex.Message}");
                    // Continue loading other plugins
                }
            }

            return _loadedProcessors.Count;
        }

        /// Loads a specific plugin file
        public bool LoadPluginFromFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Файл не найден!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Check if it's a DLL
                if (Path.GetExtension(filePath).ToLower() != ".dll")
                {
                    MessageBox.Show("Выбранный файл не является DLL!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                int before = _loadedProcessors.Count;
                LoadProcessorFromAssembly(filePath);

                if (_loadedProcessors.Count > before)
                {
                    return true;
                }
                else
                {
                    MessageBox.Show(
                        $"Файл {Path.GetFileName(filePath)} не содержит плагинов обработки данных.\n\n" +
                        "Плагин должен реализовывать интерфейс IDataProcessorPlugin.",
                        "Информация",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return false;
                }
            }
            catch (BadImageFormatException)
            {
                MessageBox.Show(
                    "Неверный формат DLL файла!\n\n" +
                    "Убедитесь, что файл скомпилирован для правильной платформы.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            catch (ReflectionTypeLoadException ex)
            {
                string errors = string.Join("\n",
                    ex.LoaderExceptions.Select(e => e?.Message ?? "Unknown error"));

                MessageBox.Show(
                    $"Ошибка загрузки типов из сборки:\n\n{errors}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки плагина:\n\n{ex.Message}\n\n{ex.GetType().Name}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private void LoadProcessorFromAssembly(string assemblyPath)
        {
            Assembly assembly = Assembly.LoadFrom(assemblyPath);
            Type processorType = typeof(IDataProcessorPlugin);
            Type[] types = assembly.GetTypes();

            bool found = false;

            foreach (Type type in types)
            {
                if (processorType.IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
                {
                    IDataProcessorPlugin processor = (IDataProcessorPlugin)Activator.CreateInstance(type);

                    // Avoid duplicates
                    if (!_loadedProcessors.Any(p => p.GetType().FullName == type.FullName))
                    {
                        _loadedProcessors.Add(processor);
                        found = true;
                        System.Diagnostics.Debug.WriteLine($"Loaded processor: {processor.ProcessorName}");
                    }
                }
            }

            if (!found)
            {
                System.Diagnostics.Debug.WriteLine($"No processors found in {Path.GetFileName(assemblyPath)}");
            }
        }

        /// Gets all loaded processors
        public IEnumerable<IDataProcessorPlugin> GetAllProcessors()
        {
            return _loadedProcessors.AsReadOnly();
        }

        /// Gets processor by name
        public IDataProcessorPlugin GetProcessor(string name)
        {
            return _loadedProcessors.FirstOrDefault(p => p.ProcessorName == name);
        }

        /// Gets processor that can handle the file
        public IDataProcessorPlugin GetProcessorForFile(string filePath)
        {
            return _loadedProcessors.FirstOrDefault(p => p.CanProcess(filePath));
        }

        public int ProcessorCount => _loadedProcessors.Count;

        /// Registers a processor manually (for adapters)
        public void RegisterProcessor(IDataProcessorPlugin processor)
        {
            if (processor == null)
            {
                throw new ArgumentNullException(nameof(processor));
            }

            if (!_loadedProcessors.Any(p => p.GetType().FullName == processor.GetType().FullName))
            {
                _loadedProcessors.Add(processor);
                System.Diagnostics.Debug.WriteLine($"[PluginManager] Registered processor: {processor.ProcessorName}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[PluginManager] Processor already registered: {processor.ProcessorName}");
            }
        }
    }
}