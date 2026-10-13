namespace Avtoservis.Core
{
    /// <summary>
    /// Класс запчасти для склада автосервиса
    /// </summary>
    public class Part
    {
        /// <summary> Идентификатор </summary>
        public int Id { get; set; }
        /// <summary> Наименование детали </summary>
        public string Name { get; set; }
        /// <summary> Категория (узел автомобиля) </summary>
        public string Category { get; set; }
        /// <summary> Производитель </summary>
        public string Brand { get; set; }
        /// <summary> Цена в рублях </summary>
        public int Price { get; set; }
        /// <summary> Количество на складе </summary>
        public int Count { get; set; }

        public Part() { }

        public Part(int id, string name, string category, string brand, int price, int count)
        {
            Id = id;
            Name = name;
            Category = category;
            Brand = brand;
            Price = price;
            Count = count;
        }

        public override string ToString()
        {
            return "[" + Id + "] " + Name + " (" + Brand + "), Категория: " + Category + ", Цена: " + Price + " руб., Кол-во: " + Count + " шт.";
        }
    }
}
//gotovo