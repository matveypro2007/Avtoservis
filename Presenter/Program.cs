using System;
using System.Windows;
using Avtoservis.Core;
using Avtoservis.ViewModel;
using Avtoservis.WpfView;
using Ninject;
using Shared;

namespace Presenter
{
    // точка входа приложения: запускает mvvm через viewmodelfirst
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // получаем модель через di-контейнер ninject
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            IModel model = kernel.Get<IModel>();

            // регистрируем фабрики окон для каждого типа viewmodel без рефлексии
            ViewManager viewManager = new ViewManager();
            viewManager.Register<MainViewModel, MainView>(() => new MainView());
            viewManager.Register<PartEditViewModel, PartEditView>(() => new PartEditView());
            viewManager.Register<GroupedPartsViewModel, GroupedPartsView>(() => new GroupedPartsView());

            // менеджер viewmodel создаёт главную vm и уведомляет viewmanager через событие
            ViewModelManager viewModelManager = new ViewModelManager(model);
            viewModelManager.ViewModelReady += viewManager.Show;

            System.Windows.Application app = new System.Windows.Application
            {
                ShutdownMode = ShutdownMode.OnMainWindowClose
            };

            app.Startup += (sender, args) => viewModelManager.Start();
            app.Run();
        }
    }
}
