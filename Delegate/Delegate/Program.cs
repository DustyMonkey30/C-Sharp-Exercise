using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegate
{
    class Program
    {
        public delegate void greet(string a);

        public void hello(string h)
        {
            Console.WriteLine(h);
        
        }
        static void Main()
        {
            Program p = new Program();
            greet gd = p.hello;
            gd("Good Morning");
            Console.ReadKey();
        }
    }
}
