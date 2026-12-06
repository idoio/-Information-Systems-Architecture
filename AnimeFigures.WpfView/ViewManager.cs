using AnimeFigures.Shared;
using AnimeFigures.ViewModel;

namespace AnimeFigures.WpfView
{
    /// <summary>
    /// Менеджер представлений. Создаёт окно для переданной ViewModel,
    /// сохраняет пару «ViewModel — View» в словаре открытых представлений
    /// и управляет их жизненным циклом.
    /// Соответствие ViewModel и View задаётся явной проверкой типа на этапе
    /// выполнения: рефлексия, System.Type и создание объектов по имени не используются.
    /// </summary>
    public class ViewManager : IViewManager
    {
        /// <summary>
        /// Открытые представления: ключ — экземпляр ViewModel, значение — связанное с ним окно.
        /// Ключом является конкретный экземпляр ViewModel, а не её тип.
        /// </summary>
        private readonly Dictionary<IViewModel, IView> _openViews = new();

        /// <summary>
        /// Создаёт представление для указанной ViewModel, передаёт ей контекст данных
        /// и отображает окно. Повторный показ уже открытой ViewModel игнорируется.
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel, для которого создаётся представление</param>
        public void Show(IViewModel viewModel)
        {
            if (_openViews.ContainsKey(viewModel))
                return;

            IView view = CreateView(viewModel);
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
            if (!_openViews.Remove(viewModel, out var view))
                return;

            view.Close();
        }

        /// <summary>
        /// Явно сопоставляет ViewModel конкретному представлению.
        /// Проверка выполняется обычным приведением типа — без рефлексии.
        /// При добавлении нового окна сюда добавляется соответствующая ветвь.
        /// </summary>
        /// <param name="viewModel">ViewModel, для которой нужно создать представление</param>
        /// <returns>Новый экземпляр представления</returns>
        /// <exception cref="InvalidOperationException">
        /// Бросается, если для переданной ViewModel представление не предусмотрено
        /// </exception>
        private static IView CreateView(IViewModel viewModel)
        {
            if (viewModel is MainViewModel)
                return new MainView();

            throw new InvalidOperationException(
                "Для переданной ViewModel не предусмотрено представление.");
        }
    }
}
