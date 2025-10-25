using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Въведи 20 числа");
            int n = 20;
            int[] numbers = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Число : ");
                numbers[i] = int.Parse(Console.ReadLine());
            }
            int count = 0;
            int sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == 0)
                {
                    count++;
                }
                else
                {
                    sum = sum + numbers[i];
                }
            }
            Console.WriteLine($"Сумата на ненулевите числа е: {sum}");
            Console.WriteLine($"Броят на нулите е: {count}");
        }
    }
}
