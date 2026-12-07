using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string? input = Console.ReadLine();

            if (int.TryParse(input, out int result))
            {
                return result;
            }

            Console.WriteLine("Введите корректное целое число.");
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);

        return Console.ReadLine();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (y/n):")
    {
        while (true)
        {
            Console.Write(prompt);

            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch (input)
            {
                case "y":
                case "yes":
                case "да":
                case "д":
                    return true;

                case "n":
                case "no":
                case "нет":
                case "н":
                    return false;

                default:
                    Console.WriteLine(
                        "Введите y/n, yes/no, да/нет или д/н.");
                    break;
            }
        }
    }
}
