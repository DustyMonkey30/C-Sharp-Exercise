using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineTestQ1
{

    using System;

    class Prime
    {
        public static bool IsPrime(int num)
        {
            if (num <= 1) return false;
            if (num == 2) return true;
            if (num % 2 == 0) return false;

            int limit = num;

            for (int i = 2; i * i <= limit; i++)
            {
                limit = num / i;
            }

            for (int i = 3; i <= limit; i += 2)
            {
                if (num % i == 0)
                    return false;
            }

            return true;
        }

        static void Main()
        {
            Console.WriteLine("Prime numbers between 20 and 50:");

            for (int i = 20; i <= 50; i++)
            {
                if (IsPrime(i))
                {
                    Console.Write(i + " ");
                }
            }
            Console.ReadKey();
        }
    }
}
