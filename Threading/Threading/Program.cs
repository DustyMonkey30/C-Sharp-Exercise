using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Threading
{
    class Program
    {
        static void Main(string[] args)
        {
            Thread ob = new Thread(new ThreadStart(run));
            ob.Start();
            Console.ReadKey();
        }

        public static void run()
        {
            for (int i = 1; i < 10; i++)
            {
                Console.WriteLine($"Thread is {i}");


            }
        }
    }
}
