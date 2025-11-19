using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace string_palindrome
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a string: ");
            string a = Console.ReadLine();
            string b = "";
          
            
            for (int i = a.Length - 1; i >= 0; i--)
            {
                b += a[i];
            }
            Console.WriteLine(b);

            if (a == b)
            {
                Console.WriteLine("Palindrome");
            }
            else
            {
                Console.WriteLine("Not Palindrome");
            }
            Console.ReadKey();
        }
    }
}
