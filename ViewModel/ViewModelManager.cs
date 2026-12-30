using System;
using Shared;

namespace Avtoservis.ViewModel
{
    // менеджер viewmodel, реализует запуск по схеме viewmodelfirst
    public class ViewModelManager
    {
        private readonly IModel _model;

        // событие готовности viewmodel, на которое подписывается viewmanager
        public event Action<ViewModelBase>? ViewModelReady;

        public ViewModelManager(IModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
        }

        // сначала создаём главную viewmodel, потом сигналим менеджеру окон показать её
        public void Start()
        {
            MainViewModel mainViewModel = new MainViewModel(_model);
            ViewModelReady?.Invoke(mainViewModel);
        }
    }
}
