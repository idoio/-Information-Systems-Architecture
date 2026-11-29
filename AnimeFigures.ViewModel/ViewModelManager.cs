using AnimeFigures.Shared;

namespace AnimeFigures.ViewModel
{
    /// <summary>
    /// Менеджер ViewModel. Реализует подход ViewModelFirst:
    /// ViewModel создаётся первой, после чего менеджер запрашивает
    /// у IViewManager соответствующее представление.
    /// Управляет жизненным циклом ViewModel и навигацией, не зная о конкретных окнах.
    /// </summary>
    public class ViewModelManager
    {
        private readonly IViewManager _viewManager;
        private readonly MainViewModel _mainViewModel;
        private readonly List<IViewModel> _activeViewModels = new();

        /// <summary>
        /// Конструктор менеджера ViewModel. Зависимости внедряются через DI-контейнер.
        /// </summary>
        /// <param name="viewManager">Менеджер представлений (абстракция из Shared)</param>
        /// <param name="mainViewModel">ViewModel главного окна</param>
        public ViewModelManager(IViewManager viewManager, MainViewModel mainViewModel)
        {
            _viewManager = viewManager;
            _mainViewModel = mainViewModel;
        }

        /// <summary>
        /// Активные ViewModel, для которых открыты представления
        /// </summary>
        public IReadOnlyList<IViewModel> ActiveViewModels => _activeViewModels;

        /// <summary>
        /// Делает ViewModel главного окна активной и запрашивает для неё представление.
        /// ViewModel уже создана и загружена данными — представление лишь отображает её.
        /// </summary>
        public void ShowMain()
        {
            if (_activeViewModels.Contains(_mainViewModel))
                return;

            _activeViewModels.Add(_mainViewModel);
            _viewManager.Show<MainViewModel>(_mainViewModel);
        }

        /// <summary>
        /// Закрывает представление главного окна и освобождает его ViewModel
        /// </summary>
        public void CloseMain()
        {
            if (!_activeViewModels.Remove(_mainViewModel))
                return;

            _viewManager.Close(_mainViewModel);
            _mainViewModel.Dispose();
        }

        /// <summary>
        /// Закрывает все активные представления и освобождает их ViewModel.
        /// Вызывается при завершении работы приложения.
        /// </summary>
        public void Shutdown()
        {
            var closing = new List<IViewModel>(_activeViewModels);
            foreach (var viewModel in closing)
            {
                _activeViewModels.Remove(viewModel);
                _viewManager.Close(viewModel);

                if (viewModel is IDisposable disposable)
                    disposable.Dispose();
            }
        }
    }
}