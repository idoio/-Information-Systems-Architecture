using System.Windows;
using AnimeFigures.Logic;
using AnimeFigures.Shared;
using AnimeFigures.ViewModel;
using Ninject;

namespace AnimeFigures.WpfView
{
    /// <summary>
    /// Точка входа и точка сборки приложения (Composition Root).
    /// Создаёт IoC-контейнер, регистрирует менеджер представлений и ViewModel,
    /// после чего запускает приложение по схеме ViewModelFirst.
    /// Соответствие ViewModel и View задаётся явными фабриками без рефлексии.
    /// </summary>
    public partial class App : Application
    {
        private IKernel? _kernel;
        private ViewModelManager? _viewModelManager;

        /// <summary>
        /// Выполняет сборку приложения при запуске: создаёт контейнер,
        /// регистрирует зависимости и запрашивает отображение главной ViewModel
        /// </summary>
        /// <param name="e">Аргументы события запуска</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 1. Контейнер с модулем бизнес-логики (репозиторий, сервисы, фасад)
            _kernel = new StandardKernel(new SimpleConfigModule());

            // 2. Менеджер представлений создаётся здесь — только View знает о окнах WPF
            var viewManager = new ViewManager();

            // 3. Явное соответствие ViewModel → View.
            //    Лямбда с прямым вызовом конструктора: типы проверяются компилятором.
            viewManager.Register<MainViewModel>(() => new MainView());

            // 4. Регистрируем готовый экземпляр как реализацию абстракции из Shared
            _kernel.Bind<IViewManager>().ToConstant(viewManager);

            // 5. ViewModel регистрируется в контейнере: создастся ПЕРВОЙ, до окна
            _kernel.Bind<MainViewModel>().ToSelf().InSingletonScope();
            _kernel.Bind<ViewModelManager>().ToSelf().InSingletonScope();

            // 6. Разрешаем граф: Repository → Services → FigureLogic → MainViewModel → ViewModelManager
            _viewModelManager = _kernel.Get<ViewModelManager>();

            // 7. ViewModelFirst: ViewModel уже готова и просит показать себя
            _viewModelManager.ShowMain();
        }

        /// <summary>
        /// Освобождает ресурсы при завершении приложения:
        /// закрывает представления, освобождает ViewModel и IoC-контейнер
        /// </summary>
        /// <param name="e">Аргументы события завершения</param>
        protected override void OnExit(ExitEventArgs e)
        {
            _viewModelManager?.Shutdown();
            _kernel?.Dispose();

            base.OnExit(e);
        }
    }
}