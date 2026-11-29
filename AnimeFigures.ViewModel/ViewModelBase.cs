using System.ComponentModel;
using System.Runtime.CompilerServices;
using AnimeFigures.Shared;

namespace AnimeFigures.ViewModel
{
    /// <summary>
    /// Базовый класс всех ViewModel. Реализует уведомление представлений
    /// об изменении значений свойств и предоставляет вспомогательные методы
    /// для объявления привязываемых свойств.
    /// </summary>
    public abstract class ViewModelBase : IViewModel, INotifyPropertyChanged
    {
        /// <summary>
        /// Событие об изменении значения свойства.
        /// Механизм привязки WPF подписывается на него и обновляет элементы интерфейса.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Вызывает событие PropertyChanged для указанного свойства
        /// </summary>
        /// <param name="propertyName">Имя свойства (подставляется компилятором автоматически)</param>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Записывает новое значение в поле свойства и уведомляет представление,
        /// если значение действительно изменилось
        /// </summary>
        /// <typeparam name="T">Тип свойства</typeparam>
        /// <param name="field">Ссылка на приватное поле свойства</param>
        /// <param name="value">Новое значение</param>
        /// <param name="propertyName">Имя свойства (подставляется компилятором автоматически)</param>
        /// <returns>True, если значение было изменено; иначе False</returns>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}