using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Avtoservis.ViewModel
{
    // базовый класс viewmodel с уведомлениями об изменении свойств и событиями для viewmanager
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // запрос на открытие дочернего окна (обрабатывает viewmanager)
        public event Action<ViewModelBase>? ChildViewModelRequested;

        // запрос на закрытие окна для этой viewmodel
        public event Action<bool>? CloseRequested;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, string propertyName)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return false;
            }

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        // просим менеджер окон открыть окно для переданной дочерней viewmodel
        protected void OpenChild(ViewModelBase childViewModel)
        {
            ChildViewModelRequested?.Invoke(childViewModel);
        }

        protected void RequestClose(bool result = true)
        {
            CloseRequested?.Invoke(result);
        }
    }
}
