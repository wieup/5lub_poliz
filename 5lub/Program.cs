using PolizLab;
using System;

namespace _5lub
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "полиз";

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\nРабота с полиз");
                Console.ResetColor();

                Console.WriteLine("  1 - Преобразование выражения в полиз");
                Console.WriteLine("  2 - Вычисление выражения из полиз");
                Console.WriteLine("  3 - Преобразование + вычисление");
                Console.WriteLine("  0 - Выход");
                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                if (choice == "0")
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("Программа завершена");
                    Console.ResetColor();
                    break;
                }

                switch (choice)
                {
                    case "1":
                        ConvertMode();
                        break;
                    case "2":
                        CalculateMode();
                        break;
                    case "3":
                        FullMode();
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Ошибка: неверный выбор. Пожалуйста, введите 0, 1, 2 или 3");
                        Console.ResetColor();
                        break;
                }
            }
        }

        static void ConvertMode()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Преобразование в полиз");
            Console.ResetColor();

            Console.Write("Введите арифметическое выражение: ");
            string input = Console.ReadLine();

            try
            {
                string poliz = InfixToPolizConverter.Convert(input);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"Результат: {poliz}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.ResetColor();
            }
        }

        static void CalculateMode()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Вычисление полиз");
            Console.ResetColor();

            Console.Write("Введите выражение в ПОЛИЗ: ");
            string input = Console.ReadLine();

            try
            {
                double result = RpnCalculator.Calculate(input);
                Console.WriteLine($"Результат вычисления: {result}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.ResetColor();
            }
        }

        static void FullMode()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Преобразование + вычисление");
            Console.ResetColor();

            Console.Write("Введите арифметическое выражение: ");
            string input = Console.ReadLine();

            try
            {
                string poliz = InfixToPolizConverter.Convert(input);
                Console.WriteLine($"ПОЛИЗ: {poliz}");

                double result = RpnCalculator.Calculate(poliz);
                Console.WriteLine($"Результат вычисления: {result}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}