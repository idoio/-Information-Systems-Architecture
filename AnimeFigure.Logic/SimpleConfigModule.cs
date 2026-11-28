using AnimeFigures.DataAccessLayer;
using AnimeFigures.Model;
using Ninject.Modules;

namespace AnimeFigures.Logic
{
    /// <summary>
    /// Модуль конфигурации Ninject для регистрации зависимостей (DI)
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Переключатель сценариев работы с БД. 
        /// true — используем Dapper, false — используем Entity Framework
        /// </summary>
        private const bool UseDapper = true;

        /// <summary>
        /// Метод загрузки конфигурации зависимостей (связывание интерфейсов с реализациями)
        /// </summary>
        public override void Load()
        {
            // Регистрируем репозиторий
            if (UseDapper)
            {
                Bind<IRepository<Figure>>().To<DapperFigureRepository>().InSingletonScope();
            }
            else
            {
                Bind<AppDbContext>().ToSelf().InSingletonScope();
                Bind<IRepository<Figure>>().To<EfRepository<Figure>>().InSingletonScope();
            }

            // Регистрируем сервисы
            Bind<IFigureCrudService>().To<FigureCrudService>().InSingletonScope();
            Bind<IFigureAnalyticsService>().To<FigureAnalyticsService>().InSingletonScope();

            // Регистрируем фасад логики
            Bind<IFigureLogic>().To<FigureLogic>().InSingletonScope();
        }
    }
}