using System;
using System.Text;

namespace Lab1_Var2
{
    public class Program
    {
        public static int GetFullMinutes(int seconds)
        {
            return seconds / 60;
        }

        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Введіть кількість секунд N:");
            string? input = Console.ReadLine();
            int n = int.Parse(input ?? "0");

            int m = GetFullMinutes(n);
            Console.WriteLine($"Кількість повних хвилин: {m}");
        }
    }
}