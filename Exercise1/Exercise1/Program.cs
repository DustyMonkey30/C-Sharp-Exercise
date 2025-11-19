using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your first name:");
            string a = Console.ReadLine();
            Console.Write("Enter your lastname:");
            string b = Console.ReadLine();

            Console.WriteLine($"Your name is {a} {b}");
            Console.ReadKey();
        }
    }
}
