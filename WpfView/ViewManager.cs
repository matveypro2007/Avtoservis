using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Avtoservis.ViewModel;

namespace Avtoservis.WpfView
{
    // менеджер окон слоя view: хранит словарь viewmodel -> view и открывает окна по зарегистрированным фабрикам
    public class ViewManager : IViewManager
    {
        private readonly Dictionary<ViewModelBase, ViewBase> _views =
            new Dictionary<ViewModelBase, ViewBase>();

        private readonly List<ViewRegistration> _registrations =
            new List<ViewRegistration>();

        // явная регистрация соответствия viewmodel -> фабрика окна (без рефлексии)
        public void Register<TViewModel, TView>(Func<TView> factory)
            where TViewModel : ViewModelBase
            where TView : ViewBase
        {
            if (factory == null)
                throw new ArgumentNullException(nameof(factory));

            _registrations.Add(new ViewRegistration(
                vm => vm is TViewModel,
                () => factory()));
        }

        // создаёт окно по зарегистрированной фабрике, привязывает datacontext и подписывается на события viewmodel
        public void Show(ViewModelBase viewModel)
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            if (_views.TryGetValue(viewModel, out ViewBase? existingView))
            {
                if (existingView.IsVisible)
                {
                    existingView.Activate();
                    return;
                }

                _views.Remove(viewModel);
            }

            ViewRegistration? registration = _registrations
                .FirstOrDefault(r => r.Matches(viewModel));

            if (registration == null)
                throw new InvalidOperationException("Для переданной ViewModel не зарегистрировано окно.");

            ViewBase view = registration.Create();
            view.AttachViewModel(viewModel);

            // первое окно становится главным, для остальных выставляем владельца
            if (Application.Current != null && Application.Current.MainWindow == null)
            {
                Application.Current.MainWindow = view;
            }
            else if (Application.Current != null &&
                     Application.Current.MainWindow != null &&
                     !ReferenceEquals(Application.Current.MainWindow, view))
            {
                view.Owner = Application.Current.MainWindow;
            }

            _views[viewModel] = view;

            Action<bool> closeHandler = _ => view.Close();
            viewModel.ChildViewModelRequested += Show;
            viewModel.CloseRequested += closeHandler;

            view.Closed += (sender, args) =>
            {
                viewModel.ChildViewModelRequested -= Show;
                viewModel.CloseRequested -= closeHandler;

                if (_views.TryGetValue(viewModel, out ViewBase? registered) &&
                    ReferenceEquals(registered, view))
                {
                    _views.Remove(viewModel);
                }
            };

            view.Show();
        }

        private sealed class ViewRegistration
        {
            public ViewRegistration(Func<ViewModelBase, bool> matches, Func<ViewBase> create)
            {
                Matches = matches;
                Create = create;
            }

            public Func<ViewModelBase, bool> Matches { get; }
            public Func<ViewBase> Create { get; }
        }
    }
}
