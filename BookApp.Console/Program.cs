using System;
using Avtoservis.Core;
using Ninject;
using Presenter;
using Shared;

namespace Avtoservis.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // точка сборки 
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            IModel model = kernel.Get<IModel>();

            ConsoleView view = new ConsoleView();
            MainPresenter presenter = CompositionRoot.CreatePresenter(view, model);

            view.Run();
        }
    }
}
