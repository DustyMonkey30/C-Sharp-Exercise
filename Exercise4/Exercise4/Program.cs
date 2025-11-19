using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a limit:");
            int limit = Convert.ToInt32(Console.ReadLine());
            int i;
            for(i=1; i<=limit; i=i+2)
            {
                Console.WriteLine(i);
                
            }
            Console.ReadKey();
        }
    }
}
