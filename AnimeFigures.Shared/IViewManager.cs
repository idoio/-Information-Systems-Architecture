namespace AnimeFigures.Shared
{
    /// <summary>
    /// Контракт менеджера представлений: регистрация фабрик окон,
    /// отображение и закрытие представлений
    /// </summary>
    public interface IViewManager
    {
        /// <summary>
        /// Регистрирует фабрику представления для конкретного экземпляра ViewModel
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel, для которой регистрируется окно</param>
        /// <param name="viewFactory">Фабрика окна, например () => new MainView()</param>
        void Register(IViewModel viewModel, Func<IView> viewFactory);

        /// <summary>
        /// Создаёт и отображает представление для зарегистрированной ViewModel
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel, для которой зарегистрировано представление</param>
        void Show(IViewModel viewModel);

        /// <summary>
        /// Закрывает представление, связанное с указанной ViewModel
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel, чьё окно нужно закрыть</param>
        void Close(IViewModel viewModel);
    }
}