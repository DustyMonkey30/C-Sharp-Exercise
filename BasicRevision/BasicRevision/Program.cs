using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicRevision
{
    class Program
    {
        
        static void Main(string[] args)
        {
            int a = 12; int b = 15; int  c = 20;
            if (a>b && a>c)
            {
                Console.WriteLine("A is bigger");
            }
            else if(b>a && b>c)
            {
                Console.WriteLine("B is bigger");
            }
            else
            {
                Console.WriteLine("C is bigger");
            }
            Console.ReadKey();
        }
        }
    }


