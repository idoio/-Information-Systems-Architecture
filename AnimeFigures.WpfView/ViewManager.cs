using AnimeFigures.Shared;

namespace AnimeFigures.WpfView
{
    /// <summary>
    /// Менеджер представлений. Хранит явно зарегистрированные фабрики окон
    /// и отслеживает открытые представления.
    /// Ключами словарей служат сами экземпляры ViewModel, поэтому соответствие
    /// ViewModel и View задаётся кодом на этапе компиляции:
    /// рефлексия и создание объектов по имени типа не используются.
    /// </summary>
    public class ViewManager : IViewManager
    {
        private readonly Dictionary<IViewModel, Func<IView>> _factories = new();
        private readonly Dictionary<IViewModel, IView> _openViews = new();

        /// <summary>
        /// Регистрирует фабрику представления для конкретного экземпляра ViewModel
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel, для которой регистрируется окно</param>
        /// <param name="viewFactory">Фабрика окна, например () => new MainView()</param>
        public void Register(IViewModel viewModel, Func<IView> viewFactory)
        {
            if (viewModel is null)
                throw new ArgumentNullException(nameof(viewModel));
            if (viewFactory is null)
                throw new ArgumentNullException(nameof(viewFactory));

            _factories[viewModel] = viewFactory;
        }

        /// <summary>
        /// Создаёт представление для указанной ViewModel, передаёт ей контекст данных
        /// и отображает окно. Повторный вызов для уже открытой ViewModel игнорируется
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel, для которой зарегистрировано представление</param>
        public void Show(IViewModel viewModel)
        {
            if (viewModel is null)
                throw new ArgumentNullException(nameof(viewModel));

            if (_openViews.ContainsKey(viewModel))
                return;

            if (!_factories.TryGetValue(viewModel, out var factory))
                throw new InvalidOperationException(
                    $"Для ViewModel {viewModel} не зарегистрировано представление.");

            IView view = factory();
            view.SetDataContext(viewModel);
            _openViews[viewModel] = view;
            view.Show();
        }

        /// <summary>
        /// Закрывает представление, связанное с указанной ViewModel
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel, чьё окно нужно закрыть</param>
        public void Close(IViewModel viewModel)
        {
            if (viewModel is null)
                throw new ArgumentNullException(nameof(viewModel));

            if (!_openViews.Remove(viewModel, out var view))
                return;

            view.Close();
        }
    }
}