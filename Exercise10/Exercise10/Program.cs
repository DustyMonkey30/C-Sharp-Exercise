using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise10
{
    class Program
    {
        static void Main(string[] args)
        {
            int limit = 5;
            for (int i = 1; i <= limit; i++)
            {
                for (int j = 1; j <= limit - i; j++)
                {
                    Console.Write(" ");
                }
                for (int num = 1; num < i; num++)
                {
                    Console.Write(num);
                }
                for (int num = i; num >= 1; num--)
                {
                    Console.WriteLine(num);
                }
                Console.WriteLine();
            }

            Console.ReadKey();

        }

    }
}
