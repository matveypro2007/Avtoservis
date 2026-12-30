using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using Shared;

namespace Avtoservis.ViewModel
{
    // главная viewmodel, работает с бизнес-логикой через imodel и открывает дочерние окна через события
    public class MainViewModel : ViewModelBase
    {
        private readonly IModel _model;

        private PartDto? _selectedPart;
        private string _statusMessage = "Готово";
        private bool _isError;
        private int _totalStock;

        public MainViewModel(IModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));

            AddCommand = new RelayCommand(AddPart);
            EditCommand = new RelayCommand(EditPart, () => SelectedPart != null);
            DeleteCommand = new RelayCommand(DeletePart, () => SelectedPart != null);
            RefreshCommand = new RelayCommand(Refresh);
            GroupCommand = new RelayCommand(GroupByCategory);
            TotalCommand = new RelayCommand(CalculateTotal);

            // подписываемся на события модели для синхронизации dto
            _model.PartsUpdated += OnPartsUpdated;
            _model.GroupedDataCalculated += OnGroupedDataCalculated;
            _model.TotalPriceCalculated += OnTotalPriceCalculated;
            _model.MessageOccurred += OnMessageOccurred;
            _model.ErrorOccurred += OnErrorOccurred;

            _model.GetAll();
            StatusMessage = "Готово. Выберите деталь или добавьте новую.";
        }

        // коллекция dto с уведомлениями для привязки в wpf
        public BindingList<PartDto> Parts { get; } = new BindingList<PartDto>();

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand GroupCommand { get; }
        public ICommand TotalCommand { get; }

        public PartDto? SelectedPart
        {
            get => _selectedPart;
            set
            {
                if (!SetProperty(ref _selectedPart, value, nameof(SelectedPart))) return;

                ((RelayCommand)EditCommand).RaiseCanExecuteChanged();
                ((RelayCommand)DeleteCommand).RaiseCanExecuteChanged();
                OnPropertyChanged(nameof(SelectedPartInfo));
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            private set => SetProperty(ref _statusMessage, value, nameof(StatusMessage));
        }

        public bool IsError
        {
            get => _isError;
            private set => SetProperty(ref _isError, value, nameof(IsError));
        }

        public int TotalStock
        {
            get => _totalStock;
            private set
            {
                if (SetProperty(ref _totalStock, value, nameof(TotalStock)))
                {
                    OnPropertyChanged(nameof(TotalText));
                }
            }
        }

        public string TotalText => $"Общая стоимость склада: {TotalStock:N0} руб.";

        public string PartsCountText => $"Деталей в базе: {Parts.Count}";

        public string SelectedPartInfo => SelectedPart == null
            ? "Деталь не выбрана"
            : $"{SelectedPart.Name} ({SelectedPart.Brand})\n" +
              $"Категория: {SelectedPart.Category}\n" +
              $"Цена: {SelectedPart.Price:N0} руб.\n" +
              $"Количество: {SelectedPart.Count} шт.\n" +
              $"Стоимость: {SelectedPart.TotalPrice:N0} руб.";

        // обработчики команд

        private void AddPart()
        {
            PartEditViewModel editor = new PartEditViewModel(new PartDto());
            editor.Saved += dto => _model.AddPart(dto);
            OpenChild(editor);
        }

        private void EditPart()
        {
            if (SelectedPart == null) return;

            PartEditViewModel editor = new PartEditViewModel(Clone(SelectedPart));
            editor.Saved += dto =>
            {
                _model.EditPart(dto);
                SelectedPart = Parts.FirstOrDefault(p => p.Id == dto.Id);
            };
            OpenChild(editor);
        }

        private void DeletePart()
        {
            if (SelectedPart == null) return;

            int id = SelectedPart.Id;
            _model.DeletePart(id);
            SelectedPart = null;
        }

        private void Refresh()
        {
            _model.GetAll();
            StatusMessage = "Список деталей обновлён.";
            IsError = false;
        }

        private void GroupByCategory()
        {
            _model.GroupByCategory();
        }

        private void CalculateTotal()
        {
            _model.CalculateTotalStockPrice();
        }

        // обработчики событий от модели

        private void OnPartsUpdated(List<PartDto> parts)
        {
            int? selectedId = SelectedPart?.Id;

            Parts.RaiseListChangedEvents = false;
            Parts.Clear();
            foreach (PartDto part in parts)
            {
                Parts.Add(part);
            }
            Parts.RaiseListChangedEvents = true;
            Parts.ResetBindings();

            OnPropertyChanged(nameof(PartsCountText));
            TotalStock = Parts.Sum(p => p.TotalPrice);

            if (selectedId.HasValue)
            {
                SelectedPart = Parts.FirstOrDefault(p => p.Id == selectedId.Value);
            }
        }

        private void OnGroupedDataCalculated(Dictionary<string, List<PartDto>> grouped)
        {
            var rows = new List<GroupedPartRow>();
            foreach (KeyValuePair<string, List<PartDto>> pair in grouped)
            {
                foreach (PartDto part in pair.Value)
                {
                    rows.Add(new GroupedPartRow
                    {
                        Category = pair.Key,
                        Name = part.Name,
                        Brand = part.Brand,
                        Count = part.Count,
                        TotalPrice = part.TotalPrice
                    });
                }
            }

            StatusMessage = $"Сгруппировано по категориям: {grouped.Count}.";
            IsError = false;

            // открываем отдельное дочернее окно отчёта через viewmanager
            OpenChild(new GroupedPartsViewModel(rows, grouped.Count));
        }

        private void OnTotalPriceCalculated(int total)
        {
            TotalStock = total;
            StatusMessage = $"Общая стоимость склада: {total:N0} руб.";
            IsError = false;
        }

        private void OnMessageOccurred(string message)
        {
            StatusMessage = message;
            IsError = false;
        }

        private void OnErrorOccurred(string error)
        {
            StatusMessage = error;
            IsError = true;
        }

        private static PartDto Clone(PartDto part)
        {
            return new PartDto
            {
                Id = part.Id,
                Name = part.Name,
                Category = part.Category,
                Brand = part.Brand,
                Price = part.Price,
                Count = part.Count
            };
        }
    }
}
