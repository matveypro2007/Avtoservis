using System.ComponentModel;

namespace Shared
{
    // dto для передачи данных между слоями с поддержкой уведомлений для wpf
    public class PartDto : INotifyPropertyChanged
    {
        private int _id;
        private string _name = string.Empty;
        private string _category = string.Empty;
        private string _brand = string.Empty;
        private int _price;
        private int _count;

        public int Id
        {
            get => _id;
            set
            {
                if (_id == value) return;
                _id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name == value) return;
                _name = value ?? string.Empty;
                OnPropertyChanged(nameof(Name));
            }
        }

        public string Category
        {
            get => _category;
            set
            {
                if (_category == value) return;
                _category = value ?? string.Empty;
                OnPropertyChanged(nameof(Category));
            }
        }

        public string Brand
        {
            get => _brand;
            set
            {
                if (_brand == value) return;
                _brand = value ?? string.Empty;
                OnPropertyChanged(nameof(Brand));
            }
        }

        public int Price
        {
            get => _price;
            set
            {
                if (_price == value) return;
                _price = value;
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        public int Count
        {
            get => _count;
            set
            {
                if (_count == value) return;
                _count = value;
                OnPropertyChanged(nameof(Count));
                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        // вычисляемое поле итоговой цены для таблицы
        public int TotalPrice => Price * Count;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override string ToString()
        {
            return $"[{Id}] {Name} ({Brand}), Категория: {Category}, Цена: {Price} руб., Кол-во: {Count} шт.";
        }
    }
}
