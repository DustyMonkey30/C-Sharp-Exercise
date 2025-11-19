using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegate_Multi_Cast
{
    class Program
    {
        public delegate void notif();
        public void hello()
        {
            Console.WriteLine("Hello World!");
        }

        public void alert()
        {
            Console.WriteLine("Warning");
        }
        static void Main()
        {
            Program p = new Program();
            notif nt = p.hello;
            nt += p.alert;
            nt();

            Console.ReadKey();
        }
    }
}
