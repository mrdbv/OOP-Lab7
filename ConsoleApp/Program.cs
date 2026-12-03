using System;
using SimpleClassLibrary;

namespace ConsoleApp
{
    class Program
    {
        static Date ReadDateFromConsole()
        {
            int year = 2000, month = 1, day = 1, hours = 0, minutes = 0;

            try
            {
                Console.Write("  Рік: ");
                year = int.Parse(Console.ReadLine());

                Console.Write("  Місяць (1-12): ");
                month = int.Parse(Console.ReadLine());

                Console.Write("  День: ");
                day = int.Parse(Console.ReadLine());

                Console.Write("  Година (0-23): ");
                hours = int.Parse(Console.ReadLine());

                Console.Write("  Хвилина (0-59): ");
                minutes = int.Parse(Console.ReadLine());
            }
            catch (FormatException e)
            {
                Console.WriteLine("Помилка вводу дати: " + e.Message);
            }

            return new Date(year, month, day, hours, minutes);
        }

        static Airplane ReadAirplaneFromConsole()
        {
            Console.Write("Місто відправлення: ");
            string departureCity = Console.ReadLine();

            Console.Write("Місто прибуття: ");
            string arrivalCity = Console.ReadLine();

            Console.WriteLine("Дата відправлення:");
            Date departureDate = ReadDateFromConsole();

            Console.WriteLine("Дата прибуття:");
            Date arrivalDate = ReadDateFromConsole();

            Airplane airplane = new Airplane(departureCity, arrivalCity, departureDate, arrivalDate);
            airplane.ReadDistance();

            return airplane;
        }

        static Airplane[] ReadAirplanesFromConsole(int n)
        {
            Airplane[] result = new Airplane[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Введення рейсу №{i + 1} ---");
                result[i] = ReadAirplaneFromConsole();
            }

            return result;
        }

        static void PrintAirplane(Airplane a)
        {
            Console.WriteLine(a.ToString());
        }

        static void PrintAllAirplanes(Airplane[] airplanes)
        {
            if (airplanes.Length == 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            for (int i = 0; i < airplanes.Length; i++)
            {
                Console.Write($"[{i}] ");
                PrintAirplane(airplanes[i]);
            }
        }

        static int ReadIndex(int arrayLength)
        {
            Console.Write($"Введіть індекс рейсу (0-{arrayLength - 1}): ");
            try
            {
                int index = int.Parse(Console.ReadLine());
                if (index < 0 || index >= arrayLength)
                {
                    Console.WriteLine("Невірний індекс.");
                    return -1;
                }
                return index;
            }
            catch (FormatException e)
            {
                Console.WriteLine("Помилка вводу: " + e.Message);
                return -1;
            }
        }

        static void Main()
        {
            Airplane[] airplanes = new Airplane[0];

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n----- МЕНЮ -----");
                Console.WriteLine("1 - Ввести масив рейсів з клавіатури");
                Console.WriteLine("2 - Показати один рейс за індексом");
                Console.WriteLine("3 - Показати всі рейси");
                Console.WriteLine("4 - Сумарний час подорожі (GetTotalTime)");
                Console.WriteLine("5 - Чи прибуває в той же день (IsArrivingToday)");
                Console.WriteLine("6 - Демонстрація конструктора копіювання");
                Console.WriteLine("7 - Показати дальність польоту у км, м та милях");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    try
                    {
                        Console.Write("Скільки рейсів ввести: ");
                        int n = int.Parse(Console.ReadLine());
                        if (n <= 0)
                        {
                            Console.WriteLine("Кількість рейсів має бути більшою за 0.");
                            continue;
                        }
                        airplanes = ReadAirplanesFromConsole(n);
                    }
                    catch (FormatException e)
                    {
                        Console.WriteLine("Помилка вводу: " + e.Message);
                    }
                }
                else if (choice == "2")
                {
                    if (airplanes.Length == 0)
                    {
                        Console.WriteLine("Масив порожній - спочатку виберіть пункт 1.");
                        continue;
                    }
                    int idx = ReadIndex(airplanes.Length);
                    if (idx != -1)
                    {
                        PrintAirplane(airplanes[idx]);
                    }
                }
                else if (choice == "3")
                {
                    PrintAllAirplanes(airplanes);
                }
                else if (choice == "4")
                {
                    if (airplanes.Length == 0)
                    {
                        Console.WriteLine("Масив порожній - спочатку виберіть пункт 1.");
                        continue;
                    }
                    int idx = ReadIndex(airplanes.Length);
                    if (idx != -1)
                    {
                        Console.WriteLine($"Сумарний час подорожі: {airplanes[idx].GetTotalTime()} хв.");
                    }
                }
                else if (choice == "5")
                {
                    if (airplanes.Length == 0)
                    {
                        Console.WriteLine("Масив порожній - спочатку виберіть пункт 1.");
                        continue;
                    }
                    int idx = ReadIndex(airplanes.Length);
                    if (idx != -1)
                    {
                        Console.WriteLine($"Прибуває в той же день: {airplanes[idx].IsArrivingToday()}");
                    }
                }
                else if (choice == "6")
                {
                    if (airplanes.Length == 0)
                    {
                        Console.WriteLine("Масив порожній - спочатку виберіть пункт 1.");
                        continue;
                    }
                    int idx = ReadIndex(airplanes.Length);
                    if (idx != -1)
                    {
                        Airplane original = airplanes[idx];
                        Airplane copy = new Airplane(original);

                        Console.WriteLine("Оригінал:   " + original);
                        Console.WriteLine("Копія:      " + copy);

                        copy.DepartureCity = "ЗМІНЕНО (тільки в копії)";
                        copy.DistanceKm += 500;
                        Console.WriteLine("\nПісля зміни міста та дальності в копії:");
                        Console.WriteLine("Оригінал:   " + original);
                        Console.WriteLine("Копія:      " + copy);
                    }
                }
                else if (choice == "7")
                {
                    if (airplanes.Length == 0)
                    {
                        Console.WriteLine("Масив порожній - спочатку виберіть пункт 1.");
                        continue;
                    }
                    for (int i = 0; i < airplanes.Length; i++)
                    {
                        Console.Write($"[{i}] ");
                        airplanes[i].PrintDistance();
                    }
                }
                else if (choice == "0")
                {
                    running = false;
                }
                else
                {
                    Console.WriteLine("Невірний вибір, спробуйте ще раз.");
                }
            }

            Console.WriteLine("Кінець програми");
        }
    }
}