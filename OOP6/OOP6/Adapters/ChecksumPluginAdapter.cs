using System;
using System.Collections.Generic;
using System.Diagnostics;
using OOP6.PluginCore;
using OOP6;

namespace OOP6.Adapters
{
    /// Паттерн ADAPTER
     
    public class ChecksumPluginAdapter : IDataProcessorPlugin
    {
        private readonly IDataProcessorPlugin _adaptee;
        private bool _autoValidate;
        private int _saveCount = 0;
        private int _loadCount = 0;

        public ChecksumPluginAdapter(IDataProcessorPlugin checksumProcessor)
        {
            _adaptee = checksumProcessor ?? throw new ArgumentNullException(nameof(checksumProcessor));
            _autoValidate = true;
            Debug.WriteLine("[ADAPTER] ChecksumPluginAdapter created");
        }

        public string ProcessorName => $"{_adaptee.ProcessorName} (Адаптированный)";

        public string Description =>
            $"{_adaptee.Description}\n\n" +
            $"[АДАПТЕР] Расширенная версия:\n" +
            $"• Автоматическая валидация контрольной суммы\n" +
            $"• Улучшенная обработка ошибок\n" +
            $"• Подробное логирование операций\n" +
            $"• Статистика сохранений/загрузок";

        public string FileExtension => _adaptee.FileExtension;

        public bool CanProcess(string filePath)
        {
            return _adaptee.CanProcess(filePath);
        }

        public string ProcessBeforeSave(List<Shape> shapes)
        {
            try
            {
                Debug.WriteLine($"[ADAPTER] ========== НАЧАЛО СОХРАНЕНИЯ ==========");
                Debug.WriteLine($"[ADAPTER] Процессор: {_adaptee.ProcessorName}");
                Debug.WriteLine($"[ADAPTER] Количество фигур: {shapes.Count}");
                Debug.WriteLine($"[ADAPTER] Формат файла: {FileExtension}");

                // Валидация входных данных
                if (shapes == null || shapes.Count == 0)
                {
                    throw new InvalidOperationException("Список фигур пуст!");
                }

                // Вызываем оригинальный метод
                string result = _adaptee.ProcessBeforeSave(shapes);

                _saveCount++;

                Debug.WriteLine($"[ADAPTER] Данные успешно обработаны");
                Debug.WriteLine($"[ADAPTER] Размер данных: {result.Length} символов");
                Debug.WriteLine($"[ADAPTER] Всего сохранений: {_saveCount}");
                Debug.WriteLine($"[ADAPTER] ========== КОНЕЦ СОХРАНЕНИЯ ==========");

                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ADAPTER] ОШИБКА при сохранении: {ex.Message}");
                throw new Exception($"[ADAPTER] Ошибка адаптации при сохранении: {ex.Message}", ex);
            }
        }

        public List<Shape> ProcessAfterLoad(string data)
        {
            try
            {
                Debug.WriteLine($"[ADAPTER] ========== НАЧАЛО ЗАГРУЗКИ ==========");
                Debug.WriteLine($"[ADAPTER] Процессор: {_adaptee.ProcessorName}");
                Debug.WriteLine($"[ADAPTER] Размер данных: {data.Length} символов");
                Debug.WriteLine($"[ADAPTER] Авто-валидация: {(_autoValidate ? "ВКЛ" : "ВЫКЛ")}");

                // Валидация входных данных
                if (string.IsNullOrWhiteSpace(data))
                {
                    throw new InvalidOperationException("Данные файла пусты!");
                }

                // Вызываем оригинальный метод (он проверит контрольную сумму)
                List<Shape> shapes = _adaptee.ProcessAfterLoad(data);

                _loadCount++;

                if (_autoValidate)
                {
                    Debug.WriteLine($"[ADAPTER] ✓ Контрольная сумма проверена успешно");
                    Debug.WriteLine($"[ADAPTER] ✓ Данные не повреждены");
                }

                Debug.WriteLine($"[ADAPTER] Загружено фигур: {shapes.Count}");
                Debug.WriteLine($"[ADAPTER] Всего загрузок: {_loadCount}");

                // Дополнительная статистика
                var shapeTypes = new Dictionary<string, int>();
                foreach (var shape in shapes)
                {
                    string type = shape.GetName();
                    if (shapeTypes.ContainsKey(type))
                        shapeTypes[type]++;
                    else
                        shapeTypes[type] = 1;
                }

                Debug.WriteLine($"[ADAPTER] Статистика по типам:");
                foreach (var kvp in shapeTypes)
                {
                    Debug.WriteLine($"[ADAPTER]   - {kvp.Key}: {kvp.Value}");
                }

                Debug.WriteLine($"[ADAPTER] ========== КОНЕЦ ЗАГРУЗКИ ==========");

                return shapes;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ADAPTER] ОШИБКА при загрузке: {ex.Message}");
                throw new Exception($"[ADAPTER] Ошибка адаптации при загрузке: {ex.Message}", ex);
            }
        }

        // Дополнительные методы адаптера
        public void SetAutoValidate(bool enable)
        {
            _autoValidate = enable;
            Debug.WriteLine($"[ADAPTER] Auto-validate set to: {enable}");
        }

        public bool GetAutoValidate()
        {
            return _autoValidate;
        }

        public string GetStatistics()
        {
            return $"Сохранений: {_saveCount}, Загрузок: {_loadCount}";
        }

        public void ResetStatistics()
        {
            _saveCount = 0;
            _loadCount = 0;
            Debug.WriteLine("[ADAPTER] Statistics reset");
        }
    }
}