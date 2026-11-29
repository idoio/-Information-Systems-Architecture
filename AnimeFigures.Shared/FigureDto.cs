using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AnimeFigures.Shared
{
    /// <summary>
    /// DTO (Data Transfer Object) для передачи данных о фигурке между Presenter и View.
    /// Позволяет View не зависеть от доменного класса Figure.
    /// </summary>
    public class FigureDto : INotifyPropertyChanged
    {
        private int _id;
        private string _name = "";
        private string _character = "";
        private string _anime = "";
        private string _manufacturer = "";
        private decimal _price;
        private string _scale = "";
        private double _height;
        private DateTime _releaseDate;
        private int _inStock;

        /// <summary>Уникальный идентификатор фигурки</summary>
        public int Id
        {
            get => _id;
            set => SetField(ref _id, value);
        }

        /// <summary>Название фигурки</summary>
        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        /// <summary>Имя персонажа</summary>
        public string Character
        {
            get => _character;
            set => SetField(ref _character, value);
        }

        /// <summary>Название аниме</summary>
        public string Anime
        {
            get => _anime;
            set => SetField(ref _anime, value);
        }

        /// <summary>Производитель</summary>
        public string Manufacturer
        {
            get => _manufacturer;
            set => SetField(ref _manufacturer, value);
        }

        /// <summary>Цена фигурки</summary>
        public decimal Price
        {
            get => _price;
            set => SetField(ref _price, value);
        }

        /// <summary>Масштаб</summary>
        public string Scale
        {
            get => _scale;
            set => SetField(ref _scale, value);
        }

        /// <summary>Высота в см</summary>
        public double Height
        {
            get => _height;
            set => SetField(ref _height, value);
        }

        /// <summary>Дата выхода</summary>
        public DateTime ReleaseDate
        {
            get => _releaseDate;
            set => SetField(ref _releaseDate, value);
        }

        /// <summary>Количество на складе</summary>
        public int InStock
        {
            get => _inStock;
            set => SetField(ref _inStock, value);
        }

        /// <summary>
        /// Событие об изменении значения свойства.
        /// Механизм привязки WPF подписывается на него и обновляет элементы интерфейса.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Записывает значение в поле и уведомляет подписчиков, если значение изменилось
        /// </summary>
        /// <typeparam name="T">Тип свойства</typeparam>
        /// <param name="field">Ссылка на приватное поле</param>
        /// <param name="value">Новое значение</param>
        /// <param name="propertyName">Имя свойства (подставляется компилятором)</param>
        private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return;

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}