using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zad9
{
    public class Izchisleniq
    {
        public static int Sum(List<int> nums)
        {
            int s = 0;
            foreach (int n in nums)
            { s += n; }
            return s;
        }

        public static long Product(List<int> nums)
        {
            long p = 1;
            foreach (int num in nums)
                p *= num;
            return p;
        }

        public static List<int> GetPrimes(List<int> nums)
        {
            List<int> primes = new List<int>();
            foreach (int n in nums)
            {
                if (IsPrime(n))
                    primes.Add(n);
            }
            return primes;
        }

        public static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0)
                    return false;
            return true;
        }
    }
}
