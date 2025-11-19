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
            Thread ob2 = new Thread(new ThreadStart(run2));
            ob.Start();
            ob2.Start();
            Console.ReadKey();
        }

        public static void run()
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Thread1 is {i}");
                Thread.Sleep(1000);
            }
        }

        public static void run2()
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Thread2 is {i}");
                Thread.Sleep(1000);
            }
        }
    }
}
