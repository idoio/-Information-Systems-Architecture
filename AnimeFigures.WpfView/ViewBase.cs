using System.Windows;
using AnimeFigures.Shared;

namespace AnimeFigures.WpfView
{
    /// <summary>
    /// Базовый класс всех представлений приложения.
    /// Реализует интерфейс IView, чтобы ViewModel и ViewManager могли работать
    /// с окном через абстракцию, не зная его конкретного типа.
    /// Содержит только инфраструктурный код: установку контекста данных и управление окном.
    /// </summary>
    public abstract class ViewBase : Window, IView
    {
        /// <summary>
        /// Конструктор базового представления
        /// </summary>
        protected ViewBase()
        {
            Closed += OnClosed;
        }

        /// <summary>
        /// Устанавливает ViewModel в качестве контекста данных окна.
        /// После этого все привязки XAML начинают читать свойства ViewModel.
        /// </summary>
        /// <param name="viewModel">ViewModel, которая будет источником данных для привязок</param>
        public void SetDataContext(IViewModel viewModel)
        {
            DataContext = viewModel;
        }

        /// <summary>
        /// Освобождает контекст данных при закрытии окна,
        /// чтобы окно не удерживало ссылку на ViewModel
        /// </summary>
        /// <param name="sender">Источник события (окно)</param>
        /// <param name="e">Аргументы события</param>
        private void OnClosed(object? sender, EventArgs e)
        {
            DataContext = null;
        }
    }
}