using System;
using System.Collections.Generic;
using Shared;

namespace Avtoservis.ConsoleApp
{
    // консольный вид, реализует тот же интерфейс что и winforms
    public class ConsoleView : IMainView
    {
        public event EventHandler? ViewLoaded;
        public event Action<PartDto>? AddPartClicked;
        public event Action<PartDto>? EditPartClicked;
        public event Action<int>? DeletePartClicked;
        public event EventHandler? GroupClicked;
        public event EventHandler? TotalClicked;

        public void DisplayParts(List<PartDto> parts)
        {
            Console.WriteLine("\nСписок деталей:");
            foreach (var p in parts)
            {
                Console.WriteLine(p.ToString());
            }
        }

        public void ShowMessage(string message, string title = "Информация")
        {
            Console.WriteLine($"[{title}]: {message}");
        }

        public void ShowError(string error)
        {
            Console.WriteLine($"[ОШИБКА]: {error}");
        }

        public void ShowGroupedData(Dictionary<string, List<PartDto>> grouped)
        {
            Console.WriteLine("\nПо категориям:");
            foreach (var pair in grouped)
            {
                Console.WriteLine($"Категория: {pair.Key}");
                foreach (var p in pair.Value)
                {
                    Console.WriteLine($" - {p.Name} ({p.Brand})");
                }
            }
        }

        public void ShowTotalStock(int total)
        {
            Console.WriteLine($"\nОбщая стоимость всего склада: {total} руб.");
        }

        public void Run()
        {
            // сообщаем презентеру что вид запустился
            ViewLoaded?.Invoke(this, EventArgs.Empty);

            while (true)
            {
                Console.WriteLine("\nМЕНЮ СКЛАДА АВТОЗАПЧАСТЕЙ (MVP)");
                Console.WriteLine("1. Вывести все запчасти");
                Console.WriteLine("2. Добавить запчасть");
                Console.WriteLine("3. Редактировать запчасть");
                Console.WriteLine("4. Удалить запчасть");
                Console.WriteLine("5. Показать по категориям (Бизнес 1)");
                Console.WriteLine("6. Посчитать общую сумму склада (Бизнес 2)");
                Console.WriteLine("0. Выход");
                Console.Write("Выбери пункт: ");

                string? choice = Console.ReadLine()?.Trim();
                if (choice == "0" || choice == null)
                {
                    break;
                }

                if (choice == "1")
                {
                    ViewLoaded?.Invoke(this, EventArgs.Empty);
                }
                else if (choice == "2")
                {
                    Console.Write("Название: ");
                    string name = Console.ReadLine() ?? "";
                    Console.Write("Категория: ");
                    string cat = Console.ReadLine() ?? "";
                    Console.Write("Фирма: ");
                    string brand = Console.ReadLine() ?? "";
                    int price = ReadInt("Цена: ");
                    int count = ReadInt("Количество: ");

                    AddPartClicked?.Invoke(new PartDto
                    {
                        Name = name,
                        Category = cat,
                        Brand = brand,
                        Price = price,
                        Count = count
                    });
                }
                else if (choice == "3")
                {
                    int id = ReadInt("Введи ID детали: ");
                    Console.Write("Новое название: ");
                    string name = Console.ReadLine() ?? "";
                    Console.Write("Новая категория: ");
                    string cat = Console.ReadLine() ?? "";
                    Console.Write("Новая фирма: ");
                    string brand = Console.ReadLine() ?? "";
                    int price = ReadInt("Новая цена: ");
                    int count = ReadInt("Новое кол-во: ");

                    EditPartClicked?.Invoke(new PartDto
                    {
                        Id = id,
                        Name = name,
                        Category = cat,
                        Brand = brand,
                        Price = price,
                        Count = count
                    });
                }
                else if (choice == "4")
                {
                    int id = ReadInt("Введи ID для удаления: ");
                    DeletePartClicked?.Invoke(id);
                }
                else if (choice == "5")
                {
                    GroupClicked?.Invoke(this, EventArgs.Empty);
                }
                else if (choice == "6")
                {
                    TotalClicked?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    Console.WriteLine("Неправильная цифра, попробуй еще раз.");
                }
            }
        }

        private static int ReadInt(string message)
        {
            int number;
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out number))
                {
                    return number;
                }
                Console.WriteLine("Ошибка: нужно ввести целое число!");
            }
        }
    }
}
