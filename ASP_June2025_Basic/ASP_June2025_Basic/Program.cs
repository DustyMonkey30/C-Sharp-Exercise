using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASP_June2025_Basic
{
    class Operators
    {
        static void Main(string[] args)
       {
            int a = 12, b = 12, c = 20;
            calculator obj= new calculator()
        


       }

 }

 
    class calculator
    {
        public void calc(int a, int b)
        {
          Console.WriteLine(a+b);
        }

        public void calc(double a, double b)
        {
          Console.WriteLine(a / b);
        }

        public void calc(int a, int b, int c)
        {
          Console.WriteLine((a + b) / 3);
        }

        Console.ReadKey();
    }
}



