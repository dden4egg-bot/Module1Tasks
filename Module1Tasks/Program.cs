using System;
using System.Globalization;

namespace Module1Tasks
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\nОберіть завдання (1-9) або 0 для виходу:");
                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": Task1(); break;
                    case "2": Task2(); break;
                    case "3": Task3(); break;
                    case "4": Task4(); break;
                    case "5": Task5(); break;
                    case "6": Task6(); break;
                    case "7": Task7(); break;
                    case "8": Task8(); break;
                    case "9": Task9(); break;
                    default: Console.WriteLine("Невірний вибір, спробуйте ще."); break;
                }
                Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        // Завдання 1 – FizzBuzz
        static void Task1()
        {
            Console.Write("Введіть число від 1 до 100: ");
            string input = Console.ReadLine();
            if (!int.TryParse(input, out int number))
            {
                Console.WriteLine("Помилка: введіть ціле число.");
                return;
            }

            if (number < 1 || number > 100)
            {
                Console.WriteLine("Помилка: число має бути в діапазоні 1–100.");
                return;
            }

            bool divisibleBy3 = number % 3 == 0;
            bool divisibleBy5 = number % 5 == 0;

            if (divisibleBy3 && divisibleBy5)
                Console.WriteLine("Fizz Buzz");
            else if (divisibleBy3)
                Console.WriteLine("Fizz");
            else if (divisibleBy5)
                Console.WriteLine("Buzz");
            else
                Console.WriteLine(number);
        }

        // Завдання 2 – Обчислення відсотка
        static void Task2()
        {
            Console.Write("Введіть число: ");
            if (!double.TryParse(Console.ReadLine(), out double number))
            {
                Console.WriteLine("Помилка вводу.");
                return;
            }
            Console.Write("Введіть відсоток: ");
            if (!double.TryParse(Console.ReadLine(), out double percent))
            {
                Console.WriteLine("Помилка вводу.");
                return;
            }
            double result = number * percent / 100.0;
            Console.WriteLine($"{percent}% від {number} = {result}");
        }

        // Завдання 3 – Складання числа з чотирьох цифр
        static void Task3()
        {
            int[] digits = new int[4];
            for (int i = 0; i < 4; i++)
            {
                Console.Write($"Введіть цифру {i + 1}: ");
                string input = Console.ReadLine();
                if (!int.TryParse(input, out int d) || d < 0 || d > 9)
                {
                    Console.WriteLine("Помилка: потрібно ввести цифру (0-9).");
                    return;
                }
                digits[i] = d;
            }
            int number = digits[0] * 1000 + digits[1] * 100 + digits[2] * 10 + digits[3];
            Console.WriteLine($"Сформоване число: {number}");
        }

        // Завдання 4 – Обмін цифр у шестизначному числі
        static void Task4()
        {
            Console.Write("Введіть шестизначне число: ");
            string input = Console.ReadLine();
            if (!int.TryParse(input, out int number) || number < 100000 || number > 999999)
            {
                Console.WriteLine("Помилка: потрібно шестизначне число.");
                return;
            }

            string numStr = number.ToString();
            char[] digits = numStr.ToCharArray();

            Console.Write("Введіть номер першого розряду (1-6): ");
            if (!int.TryParse(Console.ReadLine(), out int pos1) || pos1 < 1 || pos1 > 6)
            {
                Console.WriteLine("Помилка: номер розряду від 1 до 6.");
                return;
            }
            Console.Write("Введіть номер другого розряду (1-6): ");
            if (!int.TryParse(Console.ReadLine(), out int pos2) || pos2 < 1 || pos2 > 6)
            {
                Console.WriteLine("Помилка: номер розряду від 1 до 6.");
                return;
            }

            // Обмін (індекси масиву)
            char temp = digits[pos1 - 1];
            digits[pos1 - 1] = digits[pos2 - 1];
            digits[pos2 - 1] = temp;

            string result = new string(digits);
            Console.WriteLine($"Результат: {result}");
        }

        // Завдання 5 – Сезон і день тижня за датою
        static void Task5()
        {
            Console.Write("Введіть дату у форматі дд.мм.рррр (напр. 22.12.2021): ");
            string input = Console.ReadLine();
            if (!DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                Console.WriteLine("Помилка: невірний формат дати.");
                return;
            }

            string season;
            int month = date.Month;
            if (month == 12 || month == 1 || month == 2)
                season = "Winter";
            else if (month >= 3 && month <= 5)
                season = "Spring";
            else if (month >= 6 && month <= 8)
                season = "Summer";
            else
                season = "Autumn";

            string dayOfWeek = date.DayOfWeek.ToString();
            Console.WriteLine($"{season} {dayOfWeek}");
        }

        // Завдання 6 – Конвертер температури
        static void Task6()
        {
            Console.Write("Введіть значення температури: ");
            if (!double.TryParse(Console.ReadLine(), out double temp))
            {
                Console.WriteLine("Помилка вводу.");
                return;
            }

            Console.WriteLine("Оберіть напрямок:");
            Console.WriteLine("1 - Фаренгейт → Цельсій");
            Console.WriteLine("2 - Цельсій → Фаренгейт");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                double celsius = (temp - 32) * 5 / 9;
                Console.WriteLine($"{temp}°F = {celsius:F2}°C");
            }
            else if (choice == "2")
            {
                double fahrenheit = temp * 9 / 5 + 32;
                Console.WriteLine($"{temp}°C = {fahrenheit:F2}°F");
            }
            else
            {
                Console.WriteLine("Невірний вибір.");
            }
        }

        // Завдання 7 – Парні числа в діапазоні з нормалізацією
        static void Task7()
        {
            Console.Write("Введіть перше число: ");
            if (!int.TryParse(Console.ReadLine(), out int start))
            {
                Console.WriteLine("Помилка вводу.");
                return;
            }
            Console.Write("Введіть друге число: ");
            if (!int.TryParse(Console.ReadLine(), out int end))
            {
                Console.WriteLine("Помилка вводу.");
                return;
            }

            if (start > end)
            {
                int temp = start;
                start = end;
                end = temp;
                Console.WriteLine("Межі нормалізовано.");
            }

            Console.WriteLine($"Парні числа в діапазоні [{start}, {end}]:");
            bool found = false;
            for (int i = start; i <= end; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write(i + " ");
                    found = true;
                }
            }
            if (!found)
                Console.WriteLine("Немає парних чисел.");
            else
                Console.WriteLine();
        }

        // Завдання 8 – Число Армстронга
        static void Task8()
        {
            Console.Write("Введіть число: ");
            string input = Console.ReadLine();
            if (!int.TryParse(input, out int number) || number < 0)
            {
                Console.WriteLine("Помилка: введіть невід'ємне ціле число.");
                return;
            }

            string str = number.ToString();
            int len = str.Length;
            double sum = 0;
            foreach (char c in str)
            {
                int digit = c - '0';
                sum += Math.Pow(digit, len);
            }

            if ((int)sum == number)
                Console.WriteLine($"{number} є числом Армстронга.");
            else
                Console.WriteLine($"{number} не є числом Армстронга.");
        }

        // Завдання 9 – Досконале число
        static void Task9()
        {
            Console.Write("Введіть додатне ціле число: ");
            if (!int.TryParse(Console.ReadLine(), out int number) || number <= 0)
            {
                Console.WriteLine("Помилка: потрібно додатне ціле число.");
                return;
            }

            int sum = 0;
            for (int i = 1; i <= number / 2; i++)
            {
                if (number % i == 0)
                    sum += i;
            }

            if (sum == number)
                Console.WriteLine($"{number} є досконалим числом.");
            else
                Console.WriteLine($"{number} не є досконалим числом.");
        }
    }
}