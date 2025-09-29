using System;

class EvenOrOdd
{
    static void Main()
    {
        Console.Write("Введите целое число: ");

        if (int.TryParse(Console.ReadLine(), out int number))
        {
            if (number % 2 == 0)
            {
                Console.WriteLine($"Число {number} является четным.");
            }
            else
            {
                Console.WriteLine($"Число {number} является нечетным.");
            }
        }
        else
        {
            Console.WriteLine("Ошибка: Пожалуйста, введите корректное целое число.");
        }
    }
}