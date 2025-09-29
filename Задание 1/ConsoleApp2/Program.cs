using System;

class TemperatureConverter
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nКонвертер температуры");
            Console.WriteLine("1. Цельсий в Фаренгейт");
            Console.WriteLine("2. Фаренгейт в Цельсий");
            Console.WriteLine("3. Выход");
            Console.Write("Выберите опцию (1-3): ");

            string choice = Console.ReadLine();

            if (choice == "3")
            {
                Console.WriteLine("Программа завершена.");
                break;
            }

            if (choice != "1" && choice != "2")
            {
                Console.WriteLine("Неверный выбор. Пожалуйста, выберите 1, 2 или 3.");
                continue;
            }

            Console.Write("Введите температуру: ");
            if (!double.TryParse(Console.ReadLine(), out double temperature))
            {
                Console.WriteLine("Неверный формат. Пожалуйста, введите число.");
                continue;
            }

            if (choice == "1")
            {
                double fahrenheit = CelsiusToFahrenheit(temperature);
                Console.WriteLine($"{temperature}°C = {fahrenheit:F2}°F");
            }
            else
            {
                double celsius = FahrenheitToCelsius(temperature);
                Console.WriteLine($"{temperature}°F = {celsius:F2}°C");
            }
        }
    }

    static double CelsiusToFahrenheit(double celsius)
    {
        return (celsius * 9 / 5) + 32;
    }

    static double FahrenheitToCelsius(double fahrenheit)
    {
        return (fahrenheit - 32) * 5 / 9;
    }
}