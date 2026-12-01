using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Реверс цифр числа");
            Console.WriteLine("2. Видалення перших X слів");
            Console.WriteLine("3. Площа фігури");
            Console.WriteLine("4. Заміна символів у тексті");
            Console.WriteLine("0. Вихід");
            Console.Write("Оберіть завдання: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ReverseNumber();
                    break;
                case "2":
                    RemoveWords();
                    break;
                case "3":
                    ShapeArea();
                    break;
                case "4":
                    ReplaceSymbols();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Невірний вибір");
                    break;
            }
        }
    }

    static void ReverseNumber()
    {
        Console.Write("Введіть ціле число: ");

        if (!long.TryParse(Console.ReadLine(), out long number))
        {
            Console.WriteLine("Некоректне число");
            return;
        }

        bool isNegative = number < 0;

        if (isNegative)
        {
            number = -number;
        }

        long reversed = 0;

        while (number > 0)
        {
            reversed = reversed * 10 + number % 10;
            number = number / 10;
        }

        if (isNegative)
        {
            reversed = -reversed;
        }

        Console.WriteLine("Результат: " + reversed);
    }

    static void RemoveWords()
    {
        Console.Write("Введіть текст: ");
        string text = Console.ReadLine() ?? "";

        Console.Write("Введіть кількість слів для видалення: ");

        if (!int.TryParse(Console.ReadLine(), out int count) || count < 0)
        {
            Console.WriteLine("Некоректне число");
            return;
        }

        string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string result = "";

        for (int i = count; i < words.Length; i++)
        {
            if (result != "")
            {
                result += " ";
            }
            result += words[i];
        }

        Console.WriteLine("Результат: " + result);
    }

    static bool ReadPositive(string message, out double value)
    {
        Console.Write(message);
        string input = Console.ReadLine() ?? "";
        input = input.Replace(',', '.');

        return double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && value > 0;
    }

    static void ShapeArea()
    {
        Console.WriteLine("1. Квадрат");
        Console.WriteLine("2. Круг");
        Console.WriteLine("3. Прямокутник");
        Console.WriteLine("4. Трикутник");
        Console.Write("Площу якої фігури ви хочете отримати: ");

        string choice = Console.ReadLine();
        double area;

        switch (choice)
        {
            case "1":
                if (!ReadPositive("Введіть розмір сторони: ", out double side))
                {
                    Console.WriteLine("Некоректне значення");
                    return;
                }
                area = side * side;
                break;

            case "2":
                if (!ReadPositive("Введіть розмір радіуса: ", out double radius))
                {
                    Console.WriteLine("Некоректне значення");
                    return;
                }
                area = Math.PI * radius * radius;
                break;

            case "3":
                if (!ReadPositive("Введіть першу сторону: ", out double firstSide) ||
                    !ReadPositive("Введіть другу сторону: ", out double secondSide))
                {
                    Console.WriteLine("Некоректне значення");
                    return;
                }
                area = firstSide * secondSide;
                break;

            case "4":
                if (!ReadPositive("Введіть розмір основи: ", out double baseSize) ||
                    !ReadPositive("Введіть висоту трикутника: ", out double triangleHeight))
                {
                    Console.WriteLine("Некоректне значення");
                    return;
                }
                area = baseSize * triangleHeight / 2;
                break;

            default:
                Console.WriteLine("Невірний вибір");
                return;
        }

        Console.WriteLine("Площа = " + Math.Round(area, 2).ToString(CultureInfo.InvariantCulture));
    }

    static void ReplaceSymbols()
    {
        Console.Write("Введіть текст: ");
        string text = Console.ReadLine() ?? "";

        string result = "";

        for (int i = 0; i < text.Length; i++)
        {
            int position = i + 1;

            if (position % 15 == 0)
            {
                result += '?';
            }
            else if (position % 5 == 0)
            {
                result += '9';
            }
            else if (position % 3 == 0)
            {
                result += 'X';
            }
            else
            {
                result += text[i];
            }
        }

        Console.WriteLine("Результат: " + result);
    }
}