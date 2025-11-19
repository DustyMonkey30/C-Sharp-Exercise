using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reverse_Trim
{
    class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Enter a string: ");
            string s = Console.ReadLine();
            string[] words = s.Split(' ');


            for (int i = words.Length - 1; i >= 0; i--)
            {
                Console.Write(words[i]);
                Console.Write(" ");

            }

            Console.ReadKey();
        }
    }
}
