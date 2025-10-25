using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Въведи числа за сортиране: ");
            List<int> nums = Console.ReadLine().Split().Select(int.Parse).ToList();
            List<int> sortiranichisla = nums.OrderBy(x => x).ToList();
            Console.WriteLine(string.Join(", ", sortiranichisla));

        }
    }
}
