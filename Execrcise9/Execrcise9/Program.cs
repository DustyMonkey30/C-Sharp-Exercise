using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Execrcise9
{
    class Program
    {
        static void Main(string[] args)
        {
            //int limit = 6;
            //char mychar = 'a';
            //int ascii = Convert.ToInt32(mychar);

            //for (int i = 1; i <= limit; i++)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {

            //        Console.Write(ascii);
            //        Console.Write(" ");
            //        ascii++;
            //    }
            //    Console.WriteLine();
            //}


            //int limit = 10;

            //for (int i = 1; i <= limit; i++)
            //{
            //    for (int j = limit; j >= i; j--)
            //    {
            //        Console.Write(" * ");

            //    }
            //    Console.WriteLine();
            //}

            int limit = 5;

            for (int i = 1; i <= limit; i++)
            {
                for (int k = 1; k <= (limit - i) * 2; k++)
                {
                    Console.Write(" ");
                }
                for (int j = 1; j >= i; j--)
                {

                    Console.Write("* ");

                }
                Console.WriteLine();
            }


            Console.ReadKey();
        }
    }
}
