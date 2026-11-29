namespace AnimeFigures.Shared
{
    /// <summary>
    /// Абстракция представления (View) для подхода ViewModelFirst.
    /// Реализуется базовым классом окна WPF. ViewModel и ViewManager
    /// работают с представлением только через этот интерфейс.
    /// </summary>
    public interface IView
    {
        /// <summary>
        /// Устанавливает ViewModel в качестве контекста данных представления
        /// </summary>
        /// <param name="viewModel">ViewModel, которая будет источником данных для привязок</param>
        void SetDataContext(IViewModel viewModel);

        /// <summary>
        /// Отображает представление
        /// </summary>
        void Show();

        /// <summary>
        /// Закрывает представление
        /// </summary>
        void Close();
    }
}