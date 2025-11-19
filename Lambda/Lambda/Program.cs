using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lambda
{
    class Program
    {
        static void Main(string[] args)
        {
            Func<int, int> sq = (x) => x * x;
            Action greet = () => Console.WriteLine("Hello");
            Func<int, int> factorial = n =>
            {
                int result = 1;
                for (int i = 2; i <= n; i++)
                {
                    result *=i;
                }
                return result;

            };
            Console.WriteLine(sq(4));
            Console.WriteLine(greet);
            Console.WriteLine(factorial(5));
            Console.ReadKey();
        }
    }
}
