using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sealed
{
    sealed class main
    {
        public void display()
        {
            Console.WriteLine("Main Class");

        }

    }

    class sub
    {
        public void show()
        {
            Console.WriteLine("Sub Class");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            main m = new main();
            sub s = new sub();
            s.show();
            m.display();
            Console.ReadKey();

        }
    }
}
