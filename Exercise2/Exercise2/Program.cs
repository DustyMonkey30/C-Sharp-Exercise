using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int a = Convert.ToInt32(Console.ReadLine());
            if(a%2 == 0)
            {
                Console.WriteLine($"Given number {a} is even.");

            }
            else
            {
                Console.WriteLine("Given number is odd.");
            }
            Console.ReadKey();
        }
    }
}
