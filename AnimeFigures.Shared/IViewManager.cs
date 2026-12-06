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
        /// Конкретное окно выбирается в слое View по экземпляру ViewModel —
        /// без рефлексии и без реестра типов.
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel</param>
        void Show(IViewModel viewModel);

        /// <summary>
        /// Закрывает представление, связанное с указанной ViewModel.
        /// Поиск идёт по ссылке на экземпляр, поэтому тип не требуется.
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel, чьё представление нужно закрыть</param>
        void Close(IViewModel viewModel);
    }
}