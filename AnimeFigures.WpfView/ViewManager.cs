using AnimeFigures.Shared;

public class ViewManager : IViewManager
{
    private readonly Dictionary<IViewModel, IView> _openViews = new();

    /// <summary>
    /// Регистрирует представление для конкретного экземпляра ViewModel
    /// </summary>
    /// <param name="viewModel">Экземпляр ViewModel</param>
    /// <param name="view">Окно, созданное в точке сборки</param>
    public void Register(IViewModel viewModel, IView view)
    {
        if (viewModel is null) throw new ArgumentNullException(nameof(viewModel));
        if (view is null) throw new ArgumentNullException(nameof(view));
        _openViews[viewModel] = view;
    }

    /// <summary>
    /// Передаёт ViewModel в контекст данных и отображает зарегистрированное окно
    /// </summary>
    /// <param name="viewModel">Экземпляр ViewModel, чьё окно нужно показать</param>
    public void Show(IViewModel viewModel)
    {
        if (viewModel is null) throw new ArgumentNullException(nameof(viewModel));
        if (!_openViews.TryGetValue(viewModel, out var view))
            throw new InvalidOperationException(
                $"Для ViewModel {viewModel} не зарегистрировано представление.");
        view.SetDataContext(viewModel);
        view.Show();
    }

    /// <summary>
    /// Закрывает представление и удаляет пару из словаря
    /// </summary>
    /// <param name="viewModel">Экземпляр ViewModel, чьё окно нужно закрыть</param>
    public void Close(IViewModel viewModel)
    {
        if (viewModel is null) throw new ArgumentNullException(nameof(viewModel));
        if (!_openViews.Remove(viewModel, out var view)) return;
        view.Close();
    }
}