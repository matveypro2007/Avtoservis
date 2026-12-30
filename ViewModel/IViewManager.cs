namespace Avtoservis.ViewModel
{
    // интерфейс менеджера окон, чтобы слой viewmodel не зависел от wpf
    public interface IViewManager
    {
        void Show(ViewModelBase viewModel);
    }
}
