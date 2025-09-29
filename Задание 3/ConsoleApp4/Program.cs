using System;

class PalindromeChecker
{
    static void Main()
    {
        Console.Write("Введите строку для проверки на палиндром: ");
        string input = Console.ReadLine();

        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Ошибка: Введена пустая строка.");
            return;
        }

        // Приводим к нижнему регистру и удаляем все не буквенно-цифровые символы
        string cleanedInput = "";
        foreach (char c in input.ToLower())
        {
            if (char.IsLetterOrDigit(c))
            {
                cleanedInput += c;
            }
        }

        // Проверяем, является ли строка палиндромом
        bool isPalindrome = true;
        for (int i = 0; i < cleanedInput.Length / 2; i++)
        {
            if (cleanedInput[i] != cleanedInput[cleanedInput.Length - 1 - i])
            {
                isPalindrome = false;
                break;
            }
        }

        if (isPalindrome)
        {
            Console.WriteLine($"Строка \"{input}\" является палиндромом.");
        }
        else
        {
            Console.WriteLine($"Строка \"{input}\" не является палиндромом.");
        }
    }
}