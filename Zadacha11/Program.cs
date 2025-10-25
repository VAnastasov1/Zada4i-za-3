using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha11
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            double[] numbers = new double[20];
            int count = 0;
            Console.WriteLine("Въведи 20 числа (въведи 0 за край):");
            for (int i = 0; i < numbers.Length; i++)
            {
                double input = double.Parse(Console.ReadLine());
                if (input == 0)
                {
                    break;
                }
                numbers[i] = input;
                count++;
            }
            int emptyElements = numbers.Length - count;
            Console.WriteLine($"Номер от празни елементи: {emptyElements}");
            if (count > 0)
            {
                FindMinIndex(numbers, count, out int minIndex, out double minValue);
                Console.WriteLine($"Най малкото число е {minValue} в индекса {minIndex}");
            }
            else
            {
                Console.WriteLine("Няма въведени числа");
            }

        }
        private static void FindMinIndex(double[] numbers, int count, out int minIndex, out double minValue)
        {
            minIndex = 0;
            minValue = numbers[0];
            for (int i = 1; i < count; i++)
            {
                if (numbers[i] < minValue)
                {
                    minValue = numbers[i];
                    minIndex = i;
                }
            }
        }
    }
}
