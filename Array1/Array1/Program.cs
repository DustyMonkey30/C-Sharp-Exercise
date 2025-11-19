using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] a = new int[5];
            int[] b = { 1, 2, 3, 4, 5, 7, 6 };
            Console.WriteLine(b.Length);
            Console.WriteLine(a.Length);
            Console.WriteLine(b[2]); // call from position
            Console.WriteLine(b); // willreturn error like output because array requires loop for output
            b[2] = 1000; //can assign a value later
            for (int i = 0; i <= 4; i++)
            {
                Console.WriteLine(b[i]); //print b array
            }
            Console.ReadKey();
        }
    }
}
