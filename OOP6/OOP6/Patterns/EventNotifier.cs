using System;
using System.Collections.Generic;
using System.IO;

namespace OOP6.Patterns
{
    /// <summary>
    /// Паттерн OBSERVER
    /// Реализует механизм подписки на события приложения.
    /// 
    /// УМЕСТНОСТЬ:
    /// - Необходимо уведомлять множество объектов об изменениях
    /// - Избегаем жесткой связи между компонентами
    /// - Позволяет динамически добавлять/удалять наблюдателей
    /// - Централизованная система событий для всего приложения
    /// </summary>

    // Интерфейс наблюдателя
    public interface IEventObserver
    {
        void OnEvent(AppEvent appEvent);
    }

    // Типы событий
    public enum EventType
    {
        ShapeAdded,
        ShapeRemoved,
        FileSaved,
        FileLoaded,
        PluginLoaded,
        CanvasCleared,
        ProcessorChanged
    }

    // Данные события
    public class AppEvent
    {
        public EventType Type { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
        public DateTime Timestamp { get; set; }

        public AppEvent(EventType type, string message, object data = null)
        {
            Type = type;
            Message = message;
            Data = data;
            Timestamp = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{Timestamp:HH:mm:ss}] [{Type}] {Message}";
        }
    }

    // Субъект (издатель событий)
    public class EventNotifier
    {
        private static EventNotifier _instance;
        private static readonly object _lock = new object();

        private readonly List<IEventObserver> _observers = new List<IEventObserver>();
        private readonly List<AppEvent> _eventHistory = new List<AppEvent>();

        private EventNotifier()
        {
            System.Diagnostics.Debug.WriteLine("[OBSERVER] EventNotifier initialized");
        }

        public static EventNotifier Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new EventNotifier();
                        }
                    }
                }
                return _instance;
            }
        }

        // Подписка наблюдателя
        public void Subscribe(IEventObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
                System.Diagnostics.Debug.WriteLine($"[OBSERVER] Subscribed: {observer.GetType().Name}");
            }
        }

        // Отписка наблюдателя
        public void Unsubscribe(IEventObserver observer)
        {
            _observers.Remove(observer);
            System.Diagnostics.Debug.WriteLine($"[OBSERVER] Unsubscribed: {observer.GetType().Name}");
        }

        // Уведомление всех наблюдателей
        public void Notify(AppEvent appEvent)
        {
            _eventHistory.Add(appEvent);

            // Ограничиваем историю последними 100 событиями
            if (_eventHistory.Count > 100)
            {
                _eventHistory.RemoveAt(0);
            }

            System.Diagnostics.Debug.WriteLine($"[OBSERVER] Notifying {_observers.Count} observers: {appEvent}");

            foreach (var observer in _observers)
            {
                try
                {
                    observer.OnEvent(appEvent);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[OBSERVER] Error in observer: {ex.Message}");
                }
            }
        }

        // Удобные методы для отправки событий
        public void NotifyShapeAdded(string shapeName)
        {
            Notify(new AppEvent(EventType.ShapeAdded, $"Добавлена фигура: {shapeName}", shapeName));
        }

        public void NotifyFileSaved(string fileName)
        {
            Notify(new AppEvent(EventType.FileSaved, $"Файл сохранен: {fileName}", fileName));
        }

        public void NotifyFileLoaded(string fileName, int shapeCount)
        {
            Notify(new AppEvent(EventType.FileLoaded,
                $"Загружено {shapeCount} фигур из {fileName}", shapeCount));
        }

        public void NotifyPluginLoaded(string pluginName)
        {
            Notify(new AppEvent(EventType.PluginLoaded, $"Плагин загружен: {pluginName}", pluginName));
        }

        public void NotifyCanvasCleared()
        {
            Notify(new AppEvent(EventType.CanvasCleared, "Холст очищен"));
        }

        public void NotifyProcessorChanged(string processorName)
        {
            Notify(new AppEvent(EventType.ProcessorChanged,
                $"Процессор изменен: {processorName}", processorName));
        }

        public IReadOnlyList<AppEvent> GetEventHistory()
        {
            return _eventHistory.AsReadOnly();
        }

        public int ObserverCount => _observers.Count;
    }

    /// <summary>
    /// Конкретный наблюдатель - логгер событий в файл
    /// </summary>
    public class EventLogger : IEventObserver
    {
        private readonly string _logFilePath;

        public EventLogger(string logFilePath)
        {
            _logFilePath = logFilePath;

            // Создаем новый лог при запуске
            try
            {
                File.WriteAllText(_logFilePath,
                    $"=== Event Log Started at {DateTime.Now:yyyy-MM-dd HH:mm:ss} ==={Environment.NewLine}");
            }
            catch { }
        }

        public void OnEvent(AppEvent appEvent)
        {
            try
            {
                string logEntry = $"[{appEvent.Timestamp:yyyy-MM-dd HH:mm:ss}] " +
                                $"[{appEvent.Type}] {appEvent.Message}";

                File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[EventLogger] Logging error: {ex.Message}");
            }
        }
    }
}