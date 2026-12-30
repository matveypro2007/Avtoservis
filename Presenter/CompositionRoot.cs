using Shared;

namespace Presenter
{
    // вспомогательный класс для создания презентера
    public static class CompositionRoot
    {
        public static MainPresenter CreatePresenter(IMainView view, IModel model)
        {
            return new MainPresenter(view, model);
        }
    }
}
