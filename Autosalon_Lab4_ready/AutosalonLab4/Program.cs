using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AutosalonLab4
{
    class Program
    {
        static List<string> brands = new List<string> { "Toyota", "BMW", "Audi", "Tesla", "Hyundai" };
        static List<string> models = new List<string> { "Camry", "X5", "A6", "Model 3", "Tucson" };
        static List<int> years = new List<int> { 2020, 2022, 2021, 2023, 2019 };
        static List<double> prices = new List<double> { 24500, 62000, 43500, 38900, 22000 };

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Автосалон - Лабораторна робота №4";

            bool isRunning = true;
            while (isRunning)
            {
                PrintMainMenu();
                string choice = Console.ReadLine() ?? "";
                Console.Clear();

                switch (choice)
                {
                    case "1": ShowCars(); break;
                    case "2": AddCar(); break;
                    case "3": SearchByBrand(); break;
                    case "4": SortByPrice(); break;
                    case "5": DeleteCar(); break;
                    case "6": ShowStatistics(); break;
                    case "0": isRunning = false; break;
                    default: PrintError("Невірний пункт меню!"); break;
                }

                if (isRunning)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                    Console.ResetColor();
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Дякуємо за використання програми Автосалон!");
            Console.ResetColor();
        }

        static void PrintMainMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=======================================");
            Console.WriteLine("             АВТОСАЛОН");
            Console.WriteLine("       Лабораторна робота №4");
            Console.WriteLine("=======================================");
            Console.ResetColor();
            Console.WriteLine("1. Переглянути список автомобілів");
            Console.WriteLine("2. Додати автомобіль");
            Console.WriteLine("3. Пошук автомобіля за маркою");
            Console.WriteLine("4. Сортувати автомобілі за ціною");
            Console.WriteLine("5. Видалити автомобіль");
            Console.WriteLine("6. Статистика автосалону");
            Console.WriteLine("0. Вихід");
            Console.Write("\nОберіть пункт меню: ");
        }

        static void ShowCars()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("СПИСОК АВТОМОБІЛІВ");
            Console.ResetColor();
            Console.WriteLine("№  Марка       Модель       Рік    Ціна, $");
            Console.WriteLine("--------------------------------------------");

            for (int i = 0; i < brands.Count; i++)
            {
                Console.WriteLine($"{i + 1,-3}{brands[i],-12}{models[i],-12}{years[i],-7}{prices[i],-10:F2}");
            }
        }

        static void AddCar()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("ДОДАВАННЯ АВТОМОБІЛЯ");
            Console.ResetColor();

            Console.Write("Марка: ");
            string brand = Console.ReadLine() ?? "Невідомо";

            Console.Write("Модель: ");
            string model = Console.ReadLine() ?? "Невідомо";

            int year = ReadInt("Рік випуску: ");
            double price = ReadDouble("Ціна, $: ");

            brands.Add(brand);
            models.Add(model);
            years.Add(year);
            prices.Add(price);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Автомобіль успішно додано!");
            Console.ResetColor();
        }

        static void SearchByBrand()
        {
            Console.Write("Введіть марку для пошуку: ");
            string search = (Console.ReadLine() ?? "").ToLower();
            bool found = false;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nРезультати пошуку:");
            Console.ResetColor();

            for (int i = 0; i < brands.Count; i++)
            {
                if (brands[i].ToLower().Contains(search))
                {
                    Console.WriteLine($"{i + 1}. {brands[i]} {models[i]}, {years[i]} р., {prices[i]:F2} $");
                    found = true;
                }
            }

            if (!found)
            {
                PrintError("Автомобілів з такою маркою не знайдено.");
            }
        }

        static void SortByPrice()
        {
            for (int i = 0; i < prices.Count - 1; i++)
            {
                for (int j = i + 1; j < prices.Count; j++)
                {
                    if (prices[i] > prices[j])
                    {
                        Swap(prices, i, j);
                        Swap(brands, i, j);
                        Swap(models, i, j);
                        Swap(years, i, j);
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Автомобілі відсортовано за ціною від меншої до більшої.\n");
            Console.ResetColor();
            ShowCars();
        }

        static void DeleteCar()
        {
            ShowCars();
            int number = ReadInt("\nВведіть номер автомобіля для видалення: ");

            if (number < 1 || number > brands.Count)
            {
                PrintError("Невірний номер автомобіля.");
                return;
            }

            int index = number - 1;
            Console.WriteLine($"Видалено: {brands[index]} {models[index]}");
            brands.RemoveAt(index);
            models.RemoveAt(index);
            years.RemoveAt(index);
            prices.RemoveAt(index);
        }

        static void ShowStatistics()
        {
            if (prices.Count == 0)
            {
                PrintError("Список автомобілів порожній.");
                return;
            }

            double total = 0;
            foreach (double price in prices)
            {
                total += price;
            }

            double average = total / prices.Count;
            double minPrice = prices.Min();
            double maxPrice = prices.Max();
            int newestYear = years.Max();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("СТАТИСТИКА АВТОСАЛОНУ");
            Console.ResetColor();
            Console.WriteLine($"Кількість автомобілів: {brands.Count}");
            Console.WriteLine($"Загальна вартість усіх авто: {total:F2} $");
            Console.WriteLine($"Середня ціна: {average:F2} $");
            Console.WriteLine($"Мінімальна ціна: {minPrice:F2} $");
            Console.WriteLine($"Максимальна ціна: {maxPrice:F2} $");
            Console.WriteLine($"Найновіший рік випуску: {newestYear}");
        }

        static int ReadInt(string message)
        {
            int value;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out value))
                    return value;
                PrintError("Потрібно ввести ціле число.");
            }
        }

        static double ReadDouble(string message)
        {
            double value;
            while (true)
            {
                Console.Write(message);
                string input = (Console.ReadLine() ?? "").Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                    return value;
                PrintError("Потрібно ввести число.");
            }
        }

        static void Swap<T>(List<T> list, int i, int j)
        {
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }

        static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
