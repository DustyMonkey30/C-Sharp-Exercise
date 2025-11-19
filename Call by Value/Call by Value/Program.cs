using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Call_by_Value
{
    class Program
    {
        public static void display(int x)
        {
            x = x + 10;
            Console.WriteLine(x);
        }
        static void Main(string[] args)
        {
            int x = 10;
            display(x);
            Console.WriteLine($"The Original Value:{x}");
            Console.ReadKey();


;       }
    }
}
