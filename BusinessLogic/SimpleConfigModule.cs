using Ninject.Modules;
using DataAccessLayer;
using Shared;

namespace Avtoservis.Core
{
    /// <summary>
    /// конфигурационный модуль ninject для работы через entity framework
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// настроить привязки зависимостей для сценария entity framework
        /// </summary>
        public override void Load()
        {
            // один экземпляр репозитория на всё приложение, его получат и logic и reportservice
            Bind<IRepository<Part>>().To<EntityRepository<Part>>().InSingletonScope();
            Bind<ReportService>().ToSelf().InSingletonScope();
            Bind<IModel>().To<Logic>().InSingletonScope();
        }
    }
}
