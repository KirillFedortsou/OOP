using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using OOP6.Adapters;
using OOP6.Patterns;
using OOP6.PluginCore;
using OOP6;

namespace OOP6
{
    public partial class Form1 : Form
    {
        private ShapeList _shapeList = new ShapeList();
        private PluginManager _shapePluginManager;
        private DataProcessorPluginManager _processorPluginManager;

        private Point _startPoint;
        private Point _currentPoint;
        private bool _isDrawing = false;
        private string _currentShapeType = "Линия";
        private IShapePlugin _currentShapePlugin;
        private IDataProcessorPlugin _currentProcessor;

        // NEW: Паттерны
        private EventLogger _eventLogger;
        private ConfigurationManager _configManager;
        private ChecksumPluginAdapter _checksumAdapter;

        public Form1()
        {
            InitializeComponent();
            InitializePlugins();
            InitializeUI();
        }

        private void InitializePlugins()
        {
            // ========== ПАТТЕРН SINGLETON ==========
            // Инициализация единственного экземпляра конфигурации
            _configManager = ConfigurationManager.Instance;
            System.Diagnostics.Debug.WriteLine("[INIT] Singleton ConfigurationManager initialized");

            // ========== ПАТТЕРН OBSERVER ==========
            // Инициализация системы событий и подписка логгера
            string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app_events.log");
            _eventLogger = new EventLogger(logPath);
            EventNotifier.Instance.Subscribe(_eventLogger);
            System.Diagnostics.Debug.WriteLine("[INIT] Observer EventLogger subscribed");

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string shapePluginDir = Path.Combine(baseDir, "Plugins", "Shapes");
            string processorPluginDir = Path.Combine(baseDir, "Plugins", "Processors");

            // Load shape plugins
            _shapePluginManager = new PluginManager(shapePluginDir);
            int shapeCount = _shapePluginManager.LoadPlugins();
            _shapePluginManager.RegisterPlugins();

            // Load processor plugins
            _processorPluginManager = new DataProcessorPluginManager(processorPluginDir);
            int processorCount = _processorPluginManager.LoadPlugins();

            // ========== ПАТТЕРН ADAPTER ==========
            // Регистрация адаптера для плагина товарища
            RegisterChecksumAdapter();

            // Set default processor from Singleton config
            var processors = _processorPluginManager.GetAllProcessors();
            string lastUsed = _configManager.Config.LastUsedProcessor;

            foreach (var processor in processors)
            {
                if (processor.ProcessorName == lastUsed)
                {
                    _currentProcessor = processor;
                    break;
                }

                if (_currentProcessor == null)
                {
                    _currentProcessor = processor;
                }
            }

            // Notify via Observer
            EventNotifier.Instance.Notify(new AppEvent(
                EventType.PluginLoaded,
                $"Загружено плагинов: {shapeCount} фигур, {processorCount + (_checksumAdapter != null ? 1 : 0)} обработчиков"
            ));

            MessageBox.Show(
                $"✓ Загружено плагинов фигур: {shapeCount}\n" +
                $"✓ Загружено плагинов обработки: {processorCount}\n" +
                $"{(_checksumAdapter != null ? "✓ Адаптер Checksum зарегистрирован\n" : "")}\n" +
                $"Реализованные паттерны:\n\n" +
                $"1. ADAPTER - адаптация Checksum плагина товарища\n" +
                $"   • Расширяет функциональность базового плагина\n" +
                $"   • Добавляет логирование и валидацию\n\n" +
                $"2. SINGLETON - менеджер конфигурации\n" +
                $"   • Единая точка доступа к настройкам\n" +
                $"   • Сохранение последнего процессора\n\n" +
                $"3. OBSERVER - система событий\n" +
                $"   • Логирование всех действий\n" +
                $"   • Просмотр истории событий\n\n" +
                $"Лог событий: app_events.log",
                "Загрузка плагинов",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void RegisterChecksumAdapter()
        {
            try
            {
                // Ищем оригинальный ChecksumProcessor среди загруженных
                var checksumProcessor = _processorPluginManager.GetAllProcessors()
                    .FirstOrDefault(p => p.GetType().Name == "ChecksumProcessor");

                if (checksumProcessor != null)
                {
                    // Создаем адаптер для плагина товарища
                    _checksumAdapter = new ChecksumPluginAdapter(checksumProcessor);

                    // Регистрируем адаптер в системе
                    _processorPluginManager.RegisterProcessor(_checksumAdapter);

                    System.Diagnostics.Debug.WriteLine("[ADAPTER] ChecksumPluginAdapter registered successfully");
                    EventNotifier.Instance.NotifyPluginLoaded(_checksumAdapter.ProcessorName);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[ADAPTER] ChecksumProcessor not found, adapter not created");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ADAPTER] Error registering adapter: {ex.Message}");
            }
        }

        private void InitializeUI()
        {
            // Shape selector
            cmbShapeType.Items.Clear();
            foreach (string shapeName in ShapeFactory.GetAvailableShapes())
            {
                cmbShapeType.Items.Add(shapeName);
            }
            if (cmbShapeType.Items.Count > 0)
                cmbShapeType.SelectedIndex = 0;

            // Canvas setup
            pictureBox1.Paint += PictureBox1_Paint;
            pictureBox1.MouseDown += PictureBox1_MouseDown;
            pictureBox1.MouseMove += PictureBox1_MouseMove;
            pictureBox1.MouseUp += PictureBox1_MouseUp;

            UpdateShapeList();
        }

        private void cmbShapeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentShapeType = cmbShapeType.SelectedItem.ToString();
            _currentShapePlugin = _shapePluginManager.GetPlugin(_currentShapeType);
        }

        private void PictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _startPoint = e.Location;
                _isDrawing = true;
            }
        }

        private void PictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDrawing)
            {
                _currentPoint = e.Location;
                pictureBox1.Invalidate();
            }
        }

        private void PictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (_isDrawing && e.Button == MouseButtons.Left)
            {
                _isDrawing = false;
                Point endPoint = e.Location;

                try
                {
                    Shape newShape;

                    if (_currentShapePlugin != null)
                    {
                        int[] parameters = _currentShapePlugin.CalculateParameters(_startPoint, endPoint);
                        newShape = _currentShapePlugin.CreateShape(parameters);
                    }
                    else
                    {
                        int[] parameters = CalculateStandardParameters(_startPoint, endPoint);
                        newShape = ShapeFactory.CreateShape(_currentShapeType, parameters);
                    }

                    _shapeList.AddShape(newShape);
                    UpdateShapeList();
                    pictureBox1.Invalidate();

                    // OBSERVER: уведомление о добавлении фигуры
                    EventNotifier.Instance.NotifyShapeAdded(newShape.GetName());
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка создания фигуры: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private int[] CalculateStandardParameters(Point start, Point end)
        {
            int x = Math.Min(start.X, end.X);
            int y = Math.Min(start.Y, end.Y);
            int width = Math.Abs(end.X - start.X);
            int height = Math.Abs(end.Y - start.Y);

            switch (_currentShapeType)
            {
                case "Линия":
                    return new[] { start.X, start.Y, end.X, end.Y };
                case "Квадрат":
                case "Круг":
                    int size = Math.Max(width, height);
                    return new[] { x, y, size };
                default:
                    return new[] { x, y, width, height };
            }
        }

        private void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Draw all shapes
            _shapeList.DrawAll(g);

            // Draw preview
            if (_isDrawing)
            {
                if (_currentShapePlugin != null)
                {
                    _currentShapePlugin.DrawPreview(g, _startPoint, _currentPoint);
                }
                else
                {
                    DrawStandardPreview(g, _startPoint, _currentPoint);
                }
            }
        }

        private void DrawStandardPreview(Graphics g, Point start, Point end)
        {
            using (Pen pen = new Pen(Color.Gray, 1))
            {
                pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;

                int x = Math.Min(start.X, end.X);
                int y = Math.Min(start.Y, end.Y);
                int width = Math.Abs(end.X - start.X);
                int height = Math.Abs(end.Y - start.Y);

                switch (_currentShapeType)
                {
                    case "Линия":
                        g.DrawLine(pen, start, end);
                        break;
                    case "Прямоугольник":
                    case "Квадрат":
                        if (_currentShapeType == "Квадрат")
                        {
                            int size = Math.Max(width, height);
                            g.DrawRectangle(pen, x, y, size, size);
                        }
                        else
                        {
                            g.DrawRectangle(pen, x, y, width, height);
                        }
                        break;
                    case "Эллипс":
                    case "Круг":
                        if (_currentShapeType == "Круг")
                        {
                            int size = Math.Max(width, height);
                            g.DrawEllipse(pen, x, y, size, size);
                        }
                        else
                        {
                            g.DrawEllipse(pen, x, y, width, height);
                        }
                        break;
                    case "Треугольник":
                        Point[] trianglePoints = new Point[]
                        {
                            new Point(start.X, start.Y),
                            new Point(end.X, start.Y),
                            new Point((start.X + end.X) / 2, end.Y)
                        };
                        g.DrawPolygon(pen, trianglePoints);
                        break;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите очистить все фигуры?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _shapeList.Clear();
                UpdateShapeList();
                pictureBox1.Invalidate();

                // OBSERVER: уведомление об очистке
                EventNotifier.Instance.NotifyCanvasCleared();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_currentProcessor == null)
            {
                MessageBox.Show("Плагин обработки данных не выбран!\nОткройте настройки и выберите процессор.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_shapeList.Count == 0)
            {
                MessageBox.Show("Нет фигур для сохранения!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = $"{_currentProcessor.ProcessorName}|*{_currentProcessor.FileExtension}|Все файлы|*.*",
                DefaultExt = _currentProcessor.FileExtension,
                Title = "Сохранить фигуры",
                FileName = $"shapes_{DateTime.Now:yyyyMMdd_HHmmss}{_currentProcessor.FileExtension}"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    List<Shape> shapes = _shapeList.GetAllShapes();
                    string data = _currentProcessor.ProcessBeforeSave(shapes);
                    File.WriteAllText(saveDialog.FileName, data);

                    // SINGLETON: сохранение настроек
                    _configManager.UpdateSetting("LastUsedProcessor", _currentProcessor.ProcessorName);

                    // OBSERVER: уведомление о сохранении
                    EventNotifier.Instance.NotifyFileSaved(Path.GetFileName(saveDialog.FileName));

                    string adapterInfo = "";
                    if (_currentProcessor is ChecksumPluginAdapter adapter)
                    {
                        adapterInfo = $"\n\n[ADAPTER] Статистика: {adapter.GetStatistics()}";
                    }

                    MessageBox.Show(
                        $"Файл сохранен успешно!\n\n" +
                        $"Путь: {saveDialog.FileName}\n" +
                        $"Формат: {_currentProcessor.ProcessorName}\n" +
                        $"Фигур: {shapes.Count}" +
                        adapterInfo,
                        "Сохранение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "XML файлы|*.xml|JSON файлы|*.json|Checksum файлы|*.chk|Все файлы|*.*",
                Title = "Загрузить фигуры"
            };

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string data = File.ReadAllText(openDialog.FileName);

                    // Find appropriate processor
                    IDataProcessorPlugin processor = _processorPluginManager.GetProcessorForFile(openDialog.FileName);

                    if (processor == null)
                    {
                        processor = _currentProcessor;
                    }

                    if (processor == null)
                    {
                        MessageBox.Show("Не найден подходящий плагин для загрузки файла!\nОткройте настройки и выберите процессор.",
                            "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    List<Shape> loadedShapes = processor.ProcessAfterLoad(data);

                    if (loadedShapes.Count > 0)
                    {
                        if (_shapeList.Count > 0)
                        {
                            DialogResult result = MessageBox.Show(
                                "На холсте уже есть фигуры. Заменить их загруженными?",
                                "Подтверждение",
                                MessageBoxButtons.YesNoCancel,
                                MessageBoxIcon.Question);

                            if (result == DialogResult.Cancel)
                                return;

                            if (result == DialogResult.Yes)
                            {
                                _shapeList.Clear();
                            }
                        }

                        foreach (var shape in loadedShapes)
                        {
                            _shapeList.AddShape(shape);
                        }

                        UpdateShapeList();
                        pictureBox1.Invalidate();

                        // OBSERVER: уведомление о загрузке
                        EventNotifier.Instance.NotifyFileLoaded(
                            Path.GetFileName(openDialog.FileName),
                            loadedShapes.Count);

                        string adapterInfo = "";
                        if (processor is ChecksumPluginAdapter adapter)
                        {
                            adapterInfo = $"\n\n[ADAPTER] Контрольная сумма проверена!\n[ADAPTER] {adapter.GetStatistics()}";
                        }

                        MessageBox.Show(
                            $"Загрузка завершена!\n\n" +
                            $"Файл: {Path.GetFileName(openDialog.FileName)}\n" +
                            $"Фигур загружено: {loadedShapes.Count}\n" +
                            $"Процессор: {processor.ProcessorName}" +
                            adapterInfo,
                            "Загрузка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Файл не содержит фигур!", "Предупреждение",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки: {ex.Message}\n\nПроверьте формат файла и наличие необходимых плагинов.",
                        "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm settingsForm = new SettingsForm(_processorPluginManager, _currentProcessor);

            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                _currentProcessor = settingsForm.SelectedProcessor;

                if (_currentProcessor != null)
                {
                    // SINGLETON: сохранение выбранного процессора
                    _configManager.UpdateSetting("LastUsedProcessor", _currentProcessor.ProcessorName);

                    // OBSERVER: уведомление о смене процессора
                    EventNotifier.Instance.NotifyProcessorChanged(_currentProcessor.ProcessorName);

                    MessageBox.Show(
                        $"Выбран процессор:\n\n{_currentProcessor.ProcessorName}\n\n{_currentProcessor.Description}\nРасширение: {_currentProcessor.FileExtension}",
                        "Настройки",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void btnLoadPlugin_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "DLL файлы|*.dll|Все файлы|*.*",
                Title = "Выберите файл плагина",
                InitialDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins")
            };

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                bool loaded = false;

                // Try as processor plugin
                if (_processorPluginManager.LoadPluginFromFile(openDialog.FileName))
                {
                    MessageBox.Show($"Плагин обработки данных загружен успешно!\n\nФайл: {Path.GetFileName(openDialog.FileName)}\n\nТеперь его можно выбрать в настройках.",
                        "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loaded = true;
                }

                if (!loaded)
                {
                    MessageBox.Show($"Не удалось загрузить плагин!\n\nФайл: {Path.GetFileName(openDialog.FileName)}\n\nУбедитесь, что файл является корректным плагином обработки данных.",
                        "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateShapeList()
        {
            lstShapes.Items.Clear();
            foreach (string description in _shapeList.GetAllDescriptions())
            {
                lstShapes.Items.Add(description);
            }
            lblCount.Text = $"Всего фигур: {_shapeList.Count}";
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            string message = "Графический редактор фигур\n\n" +
                           "Версия: 6.0 (с паттернами проектирования)\n\n" +
                           "Возможности:\n" +
                           "• Рисование различных фигур\n" +
                           "• Поддержка плагинов фигур\n" +
                           "• Сохранение/загрузка в XML, JSON и CHK\n" +
                           "• Динамическая загрузка плагинов\n\n" +
                           "Паттерны проектирования:\n" +
                           "• Adapter - адаптация плагина товарища\n" +
                           "• Singleton - менеджер конфигурации\n" +
                           "• Observer - система событий\n\n" +
                           $"Загружено плагинов фигур: {_shapePluginManager.PluginCount}\n" +
                           $"Загружено плагинов обработки: {_processorPluginManager.ProcessorCount}\n" +
                           $"Наблюдателей событий: {EventNotifier.Instance.ObserverCount}\n\n" +
                           "© 2024";

            MessageBox.Show(message, "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lstShapes_DoubleClick(object sender, EventArgs e)
        {
            if (lstShapes.SelectedIndex >= 0)
            {
                string shapeInfo = lstShapes.SelectedItem.ToString();
                MessageBox.Show($"Информация о фигуре:\n\n{shapeInfo}", "Детали фигуры",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            EventHistoryForm eventForm = new EventHistoryForm();
            eventForm.ShowDialog();
        }
    }
}