namespace Avtoservis.Core
{
    /// <summary>
    /// деталь на складе автосервиса
    /// </summary>
    public class Part : IDomainObject
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public int Price { get; set; }
        public int Count { get; set; }

        /// <summary>
        /// пустой конструктор для создания объекта и работы orm
        /// </summary>
        public Part() { }

        /// <summary>
        /// создать деталь с заданными полями
        /// </summary>
        public Part(int id, string name, string category, string brand, int price, int count)
        {
            Id = id;
            Name = name;
            Category = category;
            Brand = brand;
            Price = price;
            Count = count;
        }

        /// <summary>
        /// вернуть строковое описание детали
        /// </summary>
        public override string ToString()
        {
            return "[" + Id + "] " + Name + " (" + Brand + "), Категория: " + Category + ", Цена: " + Price + " руб., Кол-во: " + Count + " шт.";
        }
    }
}
