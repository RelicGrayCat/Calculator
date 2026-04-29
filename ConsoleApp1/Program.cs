using System;
using System.Globalization;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true) /// Цикл
            {
                Console.Clear(); /// Отчистка терминала
                double firstValue, secondValue;

                string action;
                try
                {
                    Console.WriteLine("Введите число");
                    firstValue = double.Parse(Console.ReadLine());

                    Console.WriteLine("Введите число");
                    secondValue = double.Parse(Console.ReadLine());
                }
                catch (Exception)
                {
                    Console.WriteLine("Ошибка 404");
                    Console.ReadLine();
                    continue;
                }
                /// Калькулятор
                Console.WriteLine("Выберите операцию: '+' '-' '*' '/'");
                action = Console.ReadLine();

                switch (action)
                {
                    case "+":
                        Console.WriteLine(firstValue + secondValue);
                        break;
                    case "-":
                        Console.WriteLine(firstValue - secondValue);
                        break;
                    case "*":
                        Console.WriteLine(firstValue * secondValue);
                        break;
                    case "/":
                        if (secondValue == 0)
                        {
                            Console.WriteLine("Ошибка 404");
                        }
                        else
                        {
                            Console.WriteLine(firstValue / secondValue);
                        }
                        break;
                    default:
                        Console.WriteLine("Ошибка 404");
                        break;
                }
                Console.ReadLine();
            }
        }
    }
}