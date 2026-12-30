using System.Windows;
using Avtoservis.ViewModel;

namespace Avtoservis.WpfView
{
    // базовый класс wpf-окна, получает готовую viewmodel в datacontext
    public abstract class ViewBase : Window
    {
        public void AttachViewModel(ViewModelBase viewModel)
        {
            DataContext = viewModel;
        }
    }
}
