using System;
using System.Collections.Generic;
using System.Linq;

// Комментарий

namespace LinqToObjectsTasks
{
    class Program1
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Задача 8: Преобразование строк
            Console.WriteLine("Задача 8");
            Zadanie8();
            Console.WriteLine();

            Console.ReadKey();
        }

        // Задача 8
        static void Zadanie8()
        {
            string[] words = { "hello", "world", "linq" };

            var upperWords = words.Select(w => w.ToUpper());

            Console.WriteLine($"Исходный массив: {string.Join(", ", words)}");
            Console.WriteLine($"В верхнем регистре: {string.Join(", ", upperWords)}");
        }
    }
}