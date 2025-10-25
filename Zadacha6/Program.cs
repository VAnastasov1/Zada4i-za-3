using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha6
{
    internal class Program
    {
        static void Main(string[] args)
        {


            int a1 = int.Parse(Console.ReadLine());
            int d = int.Parse(Console.ReadLine());
            int n = int.Parse(Console.ReadLine());
            List<int> progresiq = new List<int>();
            progresiq.Add(a1);
            int curr = a1;
            for (int i = 0; i < n; i++)
            {
                curr += d;
                progresiq.Add(curr);
            }

            Console.WriteLine(string.Join(" ", progresiq));
            Console.WriteLine(progresiq.Sum(x => x));
        }
    }
}
