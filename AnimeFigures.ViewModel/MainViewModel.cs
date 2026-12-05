using System.ComponentModel;
using System.Text;
using AnimeFigures.Logic;
using AnimeFigures.Model;
using AnimeFigures.Shared;

namespace AnimeFigures.ViewModel
{
    /// <summary>
    /// ViewModel главного окна. Работает с DTO-объектами и бизнес-логикой через интерфейс IFigureLogic.
    /// Предоставляет свойства и команды для привязки в XAML, не зная о конкретных элементах интерфейса.
    /// </summary>
    public class MainViewModel : ViewModelBase, IDisposable
    {
        private readonly IFigureLogic _logic;
        private readonly BindingList<FigureDto> _figures = new();
        private readonly FigureDto _editingFigure = FigureMapper.CreateEmpty();

        private FigureDto? _selectedFigure;
        private string _scaleFilter = "";
        private string _statusMessage = "";
        private string _groupsReport = "";

        /// <summary>
        /// Конструктор ViewModel. Зависимость от бизнес-логики внедряется через контейнер.
        /// </summary>
        /// <param name="logic">Фасад бизнес-логики</param>
        public MainViewModel(IFigureLogic logic)
        {
            _logic = logic;

            CreateCommand = new RelayCommand(ExecuteCreate);
            UpdateCommand = new RelayCommand(ExecuteUpdate, () => SelectedFigure != null);
            DeleteCommand = new RelayCommand(ExecuteDelete, () => SelectedFigure != null);
            ShowAllCommand = new RelayCommand(ExecuteShowAll);
            GroupCommand = new RelayCommand(ExecuteGroup);
            FilterCommand = new RelayCommand(ExecuteFilter);
            ClearCommand = new RelayCommand(ExecuteClear);

            // Подписка на событие активной модели
            _logic.FiguresChanged += OnFiguresChanged;

            _logic.AddDefaultFigures();
            RefreshFigures();
        }

        /// <summary>
        /// Список фигурок для отображения в таблице.
        /// BindingList уведомляет представление об изменении состава списка
        /// и об изменении свойств элементов (FigureDto реализует INotifyPropertyChanged).
        /// </summary>
        public BindingList<FigureDto> Figures => _figures;

        /// <summary>
        /// Фигурка, выбранная в таблице. При выборе её значения копируются в буфер редактирования.
        /// </summary>
        public FigureDto? SelectedFigure
        {
            get => _selectedFigure;
            set
            {
                if (SetProperty(ref _selectedFigure, value))
                {
                    if (value != null)
                        FigureMapper.CopyTo(value, _editingFigure);

                    UpdateCommand.RaiseCanExecuteChanged();
                    DeleteCommand.RaiseCanExecuteChanged();
                }
            }
        }

        /// <summary>
        /// Буфер редактирования: источник данных для полей ввода.
        /// Отделён от выбранной фигурки, чтобы несохранённые правки не отображались в таблице.
        /// </summary>
        public FigureDto EditingFigure => _editingFigure;

        /// <summary>
        /// Масштаб для фильтрации
        /// </summary>
        public string ScaleFilter
        {
            get => _scaleFilter;
            set => SetProperty(ref _scaleFilter, value);
        }

        /// <summary>
        /// Сообщение о результате операции. Отображается в строке состояния представления.
        /// Заменяет MessageBox: ViewModel не должна вызывать элементы интерфейса.
        /// </summary>
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        /// <summary>
        /// Текстовый отчёт группировки по производителям
        /// </summary>
        public string GroupsReport
        {
            get => _groupsReport;
            set => SetProperty(ref _groupsReport, value);
        }

        /// <summary>Команда добавления фигурки</summary>
        public RelayCommand CreateCommand { get; }

        /// <summary>Команда обновления выбранной фигурки</summary>
        public RelayCommand UpdateCommand { get; }

        /// <summary>Команда удаления выбранной фигурки</summary>
        public RelayCommand DeleteCommand { get; }

        /// <summary>Команда показа всех фигурок (сброс фильтра)</summary>
        public RelayCommand ShowAllCommand { get; }

        /// <summary>Команда группировки по производителям</summary>
        public RelayCommand GroupCommand { get; }

        /// <summary>Команда фильтрации по масштабу</summary>
        public RelayCommand FilterCommand { get; }

        /// <summary>Команда очистки полей ввода</summary>
        public RelayCommand ClearCommand { get; }

        /// <summary>
        /// Добавляет фигурку: передаёт значения DTO в бизнес-логику (синхронизация DTO → модель).
        /// Обновление списка произойдёт автоматически по событию FiguresChanged.
        /// </summary>
        private void ExecuteCreate()
        {
            try
            {
                var created = _logic.CreateFigure(
                    _editingFigure.Name,
                    _editingFigure.Character,
                    _editingFigure.Anime,
                    _editingFigure.Manufacturer,
                    _editingFigure.Price,
                    _editingFigure.Scale,
                    _editingFigure.Height,
                    _editingFigure.ReleaseDate,
                    _editingFigure.InStock);

                StatusMessage = $"Фигурка добавлена с ID: {created.Id}";
                FigureMapper.CopyTo(FigureMapper.CreateEmpty(), _editingFigure);
            }
            catch (ArgumentException ex)
            {
                StatusMessage = ex.Message;
            }
        }

        /// <summary>
        /// Обновляет выбранную фигурку значениями из буфера редактирования
        /// </summary>
        private void ExecuteUpdate()
        {
            if (SelectedFigure == null)
                return;

            try
            {
                bool success = _logic.UpdateFigure(
                    SelectedFigure.Id,
                    _editingFigure.Name,
                    _editingFigure.Character,
                    _editingFigure.Anime,
                    _editingFigure.Manufacturer,
                    _editingFigure.Price,
                    _editingFigure.Scale,
                    _editingFigure.Height,
                    _editingFigure.ReleaseDate,
                    _editingFigure.InStock);

                StatusMessage = success ? "Данные обновлены" : "Фигурка не найдена";
            }
            catch (ArgumentException ex)
            {
                StatusMessage = ex.Message;
            }
        }

        /// <summary>
        /// Удаляет выбранную фигурку
        /// </summary>
        private void ExecuteDelete()
        {
            if (SelectedFigure == null)
                return;

            bool success = _logic.DeleteFigure(SelectedFigure.Id);
            StatusMessage = success ? "Фигурка удалена" : "Фигурка не найдена";
        }

        /// <summary>
        /// Сбрасывает фильтр и показывает все фигурки
        /// </summary>
        private void ExecuteShowAll()
        {
            ScaleFilter = "";
            RefreshFigures();
            StatusMessage = "Показаны все фигурки";
        }

        /// <summary>
        /// Формирует текстовый отчёт группировки по производителям
        /// </summary>
        private void ExecuteGroup()
        {
            var groups = _logic.GroupByManufacturer();
            if (groups.Count == 0)
            {
                GroupsReport = "Нет данных для группировки.";
                return;
            }

            var report = new StringBuilder();
            foreach (var group in groups)
            {
                report.AppendLine($"{group.Key} ({group.Value.Count} шт.):");
                foreach (var figure in group.Value)
                    report.AppendLine($"   • {figure.Name} — {figure.Price} р");
                report.AppendLine();
            }

            GroupsReport = report.ToString();
            StatusMessage = "Группировка выполнена";
        }

        /// <summary>
        /// Фильтрует фигурки по масштабу и заполняет список результатом
        /// </summary>
        private void ExecuteFilter()
        {
            if (string.IsNullOrWhiteSpace(ScaleFilter))
            {
                StatusMessage = "Введите масштаб для фильтрации";
                return;
            }

            try
            {
                var filtered = _logic.FilterByScale(ScaleFilter);
                FillFigures(filtered);
                StatusMessage = filtered.Count == 0
                    ? $"Фигурки масштаба '{ScaleFilter}' не найдены"
                    : $"Найдено фигурок: {filtered.Count}";
            }
            catch (ArgumentException ex)
            {
                StatusMessage = ex.Message;
            }
        }

        /// <summary>
        /// Очищает поля ввода
        /// </summary>
        private void ExecuteClear()
        {
            FigureMapper.CopyTo(FigureMapper.CreateEmpty(), _editingFigure);
            StatusMessage = "Поля очищены";
        }

        /// <summary>
        /// Реагирует на событие активной модели: перечитывает данные и обновляет список DTO
        /// </summary>
        private void OnFiguresChanged()
        {
            RefreshFigures();
        }

        /// <summary>
        /// Загружает все фигурки из бизнес-логики (синхронизация модель → DTO)
        /// </summary>
        private void RefreshFigures()
        {
            FillFigures(_logic.GetAllFigures());
        }

        /// <summary>
        /// Заполняет BindingList набором доменных фигурок, сохраняя выделение по идентификатору
        /// </summary>
        /// <param name="figures">Фигурки, полученные из бизнес-логики</param>
        private void FillFigures(IEnumerable<Figure> figures)
        {
            int? selectedId = SelectedFigure?.Id;

            _figures.Clear();
            foreach (var figure in figures)
                _figures.Add(FigureMapper.ToDto(figure));

            SelectedFigure = selectedId.HasValue
                ? _figures.FirstOrDefault(f => f.Id == selectedId.Value)
                : null;
        }

        /// <summary>
        /// Освобождает ресурсы: отписывается от события бизнес-логики,
        /// чтобы модель не удерживала ссылку на ViewModel
        /// </summary>
        public void Dispose()
        {
            _logic.FiguresChanged -= OnFiguresChanged;
        }
    }
}