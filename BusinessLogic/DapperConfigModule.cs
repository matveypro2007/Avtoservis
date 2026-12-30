using Ninject.Modules;
using DataAccessLayer;
using Shared;

namespace Avtoservis.Core
{
    /// <summary>
    /// конфигурационный модуль ninject для работы через dapper
    /// </summary>
    public class DapperConfigModule : NinjectModule
    {
        /// <summary>
        /// настроить привязки зависимостей для сценария dapper
        /// </summary>
        public override void Load()
        {
            // переключение на dapper происходит заменой модуля в точке сборки без правки бизнес-логики
            Bind<IRepository<Part>>().To<DapperRepository<Part>>().InSingletonScope();
            Bind<ReportService>().ToSelf().InSingletonScope();
            Bind<IModel>().To<Logic>().InSingletonScope();
        }
    }
}
