namespace AnimeFigures.Shared
{
    /// <summary>
    /// Менеджер представлений. По запросу ViewModel создаёт и показывает
    /// соответствующее представление (подход ViewModelFirst).
    /// Интерфейс находится в Shared, чтобы слой ViewModel не ссылался на сборку View.
    /// </summary>
    public interface IViewManager
    {
        /// <summary>
        /// Показывает представление для указанной ViewModel.
        /// Тип ViewModel задаётся явно на этапе компиляции — без рефлексии.
        /// </summary>
        /// <typeparam name="TViewModel">Тип ViewModel, для которой зарегистрировано представление</typeparam>
        /// <param name="viewModel">Экземпляр ViewModel</param>
        void Show<TViewModel>(TViewModel viewModel) where TViewModel : IViewModel;

        /// <summary>
        /// Закрывает представление, связанное с указанной ViewModel.
        /// Поиск идёт по ссылке на экземпляр, поэтому тип не требуется.
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel, чьё представление нужно закрыть</param>
        void Close(IViewModel viewModel);
    }
}