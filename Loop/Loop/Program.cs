using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loop
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 1;
            Console.Write("Enter a number:");
            int n = Convert.ToInt32(Console.ReadLine());
            //while(a<=n)
            //{
            //    Console.WriteLine(a);
            //    a++;
            //}

            //do
            //{
            //    Console.WriteLine(a);
            //    a++;

            //} while (a <= n);

            for(a=1; a<=n; a++)
            {
                Console.WriteLine(a);
            }
            
            Console.ReadKey();
        }
    }
}
