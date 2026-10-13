using System.Collections.Generic;

namespace Avtoservis.Core
{
    /// <summary>
    /// Класс бизнес-логики для управления складом запчастей
    /// </summary>
    public class Logic
    {
        public List<Part> parts = new List<Part>();
        private int currentId = 1;

        public Logic()
        {
            AddPart("Колодки тормозные", "Тормоза", "Brembo", 2500, 10);
            AddPart("Масляный фильтр", "Двигатель", "Mann", 600, 20);
            AddPart("Свечи зажигания", "Двигатель", "NGK", 400, 30);
            AddPart("Стойка амортизатора", "Подвеска", "KYB", 4200, 4);
        }

        /// <summary>
        /// Добавление новой детали на склад
        /// </summary>
        public void AddPart(string name, string category, string brand, int price, int count)
        {
            Part p = new Part(currentId, name, category, brand, price, count);
            parts.Add(p);
            currentId++;
        }

        /// <summary>
        /// Получение полного списка деталей
        /// </summary>
        public List<Part> GetAll()
        {
            return parts;
        }

        /// <summary>
        /// Поиск детали по ее идентификатору
        /// </summary>
        public Part GetById(int id)
        {
            foreach (Part p in parts)
            {
                if (p.Id == id)
                {
                    return p;
                }
            }
            return null;
        }

        /// <summary>
        /// Редактирование информации о детали
        /// </summary>
        public bool EditPart(int id, string name, string category, string brand, int price, int count)
        {
            Part p = GetById(id);
            if (p != null)
            {
                p.Name = name;
                p.Category = category;
                p.Brand = brand;
                p.Price = price;
                p.Count = count;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Удаление детали со склада
        /// </summary>
        public bool DeletePart(int id)
        {
            Part p = GetById(id);
            if (p != null)
            {
                parts.Remove(p);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Группировка деталей по категории (бизнес-функция 1)
        /// </summary>
        public Dictionary<string, List<Part>> GetGroupedByCategory()
        {
            Dictionary<string, List<Part>> result = new Dictionary<string, List<Part>>();
            foreach (Part p in parts)
            {
                if (!result.ContainsKey(p.Category))
                {
                    result[p.Category] = new List<Part>();
                }
                result[p.Category].Add(p);
            }
            return result;
        }

        /// <summary>
        /// Подсчет общей стоимости всех товаров на складе (бизнес-функция 2)
        /// </summary>
        public int GetTotalStockPrice()
        {
            int sum = 0;
            foreach (Part p in parts)
            {
                sum = sum + (p.Price * p.Count);
            }
            return sum;
        }
    }
}