using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    class Program
    {
        class C
        {
            public void view()
            {
                Console.WriteLine("Method from C");

            }

        }

        class A:C
        { 
            public void display()
            {
                Console.WriteLine("Method from A");
            }
        }

        class B:A
        {
            public void show()
            {
                Console.WriteLine("Method from B");
            }
        }
        static void Main(string[] args)
        {

        }
    }
}
