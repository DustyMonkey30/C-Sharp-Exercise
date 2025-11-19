using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the limit:");
            int num = Convert.ToInt32(Console.ReadLine());
            int fact = 1;
            for (int i = 1; i <= num; i++)
            {

                fact = fact * i;
            }
            Console.WriteLine($"Factorial of given number is:{fact}");
            Console.ReadKey();
        }
    }
}
}
