using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Конвертор на бройни системи ---");
        Console.WriteLine("1. От 10-тична в друга система");
        Console.WriteLine("2. От друга система в 10-тична");
        Console.Write("Изберете опция (1 или 2): ");
        int option = int.Parse(Console.ReadLine());

        if (option == 1)
        {
            Console.Write("Въведете число в 10-тична система: ");
            int number = int.Parse(Console.ReadLine());
            Console.Write("Въведете основата на целевата система (2-36): ");
            int targetBase = int.Parse(Console.ReadLine());

            string result = FromDecimal(number, targetBase);
            Console.WriteLine($"Резултат: {result}");
        }
        else if (option == 2)
        {
            Console.Write("Въведете числото: ");
            string numberStr = Console.ReadLine().ToUpper();
            Console.Write("Въведете неговата основа: ");
            int currentBase = int.Parse(Console.ReadLine());

            long result = ToDecimal(numberStr, currentBase);
            Console.WriteLine($"Числото в 10-тична система е: {result}");
        }
        else
        {
            Console.WriteLine("Невалиден избор.");
        }
    }

    // Метод за превръщане ОТ 10-тична в друга
    static string FromDecimal(int decimalNumber, int targetBase)
    {
        string digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string result = "";

        if (decimalNumber == 0) return "0";

        while (decimalNumber > 0)
        {
            int remainder = decimalNumber % targetBase;
            result = digits[remainder] + result;
            decimalNumber /= targetBase;
        }

        return result;
    }

    // Метод за превръщане КЪМ 10-тична
    static long ToDecimal(string number, int currentBase)
    {
        string digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        long result = 0;
        int power = 0;

        for (int i = number.Length - 1; i >= 0; i--)
        {
            int digitValue = digits.IndexOf(number[i]);
            result += digitValue * (long)Math.Pow(currentBase, power);
            power++;
        }

        return result;
    }
}
