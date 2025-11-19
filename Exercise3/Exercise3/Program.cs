using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the first number:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the second number:");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the third number:");
            int c = Convert.ToInt32(Console.ReadLine());
            if(a > b && a > c)
            {
                Console.WriteLine($"{a} is the biggest number.");
            }
            else if(b > a && b > c)
            {
                Console.WriteLine($"{b} is the biggest number.");
            }
            else
            {
                Console.WriteLine($"{c} is the biggest number.");
            }
            Console.ReadKey();
        }
    }
}
