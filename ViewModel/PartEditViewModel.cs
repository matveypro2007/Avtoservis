using System;
using System.Windows.Input;
using Shared;

namespace Avtoservis.ViewModel
{
    // viewmodel окна добавления и редактирования детали
    public class PartEditViewModel : ViewModelBase
    {
        private string _error = string.Empty;

        // событие срабатывает при успешном сохранении, передаёт готовый dto обратно
        public event Action<PartDto>? Saved;

        public PartEditViewModel(PartDto part)
        {
            Part = part ?? throw new ArgumentNullException(nameof(part));
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);
        }

        public PartDto Part { get; }

        public string Title => Part.Id == 0 ? "Добавление детали" : "Редактирование детали";

        public string Error
        {
            get => _error;
            private set => SetProperty(ref _error, value, nameof(Error));
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Part.Name))
            {
                Error = "Укажите название детали.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Part.Category))
            {
                Error = "Укажите категорию детали.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Part.Brand))
            {
                Error = "Укажите фирму-производителя.";
                return;
            }

            if (Part.Price < 0)
            {
                Error = "Цена не может быть отрицательной.";
                return;
            }

            if (Part.Count < 0)
            {
                Error = "Количество не может быть отрицательным.";
                return;
            }

            Error = string.Empty;
            Saved?.Invoke(Part);
            RequestClose(true);
        }

        private void Cancel()
        {
            RequestClose(false);
        }
    }
}
