using System;
using System.Collections.Generic;
using Avtoservis.Core;

namespace Avtoservis.ConsoleApp
{
    internal class Program
    {
        static Logic logic = new Logic();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nМЕНЮ СКЛАДА АВТОЗАПЧАСТЕЙ");
                Console.WriteLine("1. Вывести все запчасти");
                Console.WriteLine("2. Добавить запчасть");
                Console.WriteLine("3. Редактировать запчасть");
                Console.WriteLine("4. Удалить запчасть");
                Console.WriteLine("5. Показать по категориям (Бизнес 1)");
                Console.WriteLine("6. Посчитать общую сумму склада (Бизнес 2)");
                Console.WriteLine("0. Выход");
                Console.Write("Выбери пункт: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.WriteLine("\nСписок деталей:");
                    foreach (Part p in logic.GetAll())
                    {
                        Console.WriteLine(p.ToString());
                    }
                }
                else if (choice == "2")
                {
                    Console.Write("Название: ");
                    string name = Console.ReadLine();
                    Console.Write("Категория: ");
                    string cat = Console.ReadLine();
                    Console.Write("Фирма: ");
                    string brand = Console.ReadLine();

                    int price = ReadInt("Цена: ");
                    int count = ReadInt("Количество: ");

                    logic.AddPart(name, cat, brand, price, count);
                    Console.WriteLine("Успешно добавлено!");
                }
                else if (choice == "3")
                {
                    int id = ReadInt("Введи ID детали: ");
                    Part p = logic.GetById(id);

                    if (p != null)
                    {
                        Console.Write("Новое название: ");
                        string name = Console.ReadLine();
                        Console.Write("Новая категория: ");
                        string cat = Console.ReadLine();
                        Console.Write("Новая фирма: ");
                        string brand = Console.ReadLine();

                        int price = ReadInt("Новая цена: ");
                        int count = ReadInt("Новое кол-во: ");

                        logic.EditPart(id, name, cat, brand, price, count);
                        Console.WriteLine("Обновлено!");
                    }
                    else
                    {
                        Console.WriteLine("Деталь не найдена!");
                    }
                }
                else if (choice == "4")
                {
                    int id = ReadInt("Введи ID для удаления: ");
                    if (logic.DeletePart(id))
                    {
                        Console.WriteLine("Удалено!");
                    }
                    else
                    {
                        Console.WriteLine("Не найдено!");
                    }
                }
                else if (choice == "5")
                {
                    Dictionary<string, List<Part>> grouped = logic.GetGroupedByCategory();
                    foreach (var pair in grouped)
                    {
                        Console.WriteLine("\nКатегория: " + pair.Key);
                        foreach (Part p in pair.Value)
                        {
                            Console.WriteLine(" - " + p.Name + " (" + p.Brand + ")");
                        }
                    }
                }
                else if (choice == "6")
                {
                    int total = logic.GetTotalStockPrice();
                    Console.WriteLine("\nОбщая стоимость всего склада: " + total + " руб.");
                }
                else if (choice == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Неправильная цифра, попробуй еще раз.");
                }
            }
        }

        // метод для защиты от дурака
        static int ReadInt(string message)
        {
            int number;
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();
                if (int.TryParse(input, out number))
                {
                    return number;
                }
                Console.WriteLine("Ошибка: нужно ввести целое число!");
            }
        }
    }
}