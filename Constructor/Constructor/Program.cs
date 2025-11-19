using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructor
{
    class Main
    {
        public Main()
        {
            Console.WriteLine("Object Created");
        }

        public Main(int x)
        {
            Console.WriteLine("Object created using parameters:{0}",x);
        }

        public void display()
        {
            Console.WriteLine("Hello");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Main m = new Main();
            Main mx = new Main(100);
            Console.ReadKey();
        }
    }
}
