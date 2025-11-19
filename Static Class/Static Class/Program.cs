using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static_Class
{
    class Program
    {
        public static class MainClass
        {
            public static void display()
            {
                Console.WriteLine("Hello");
            }

            public static int add(int x,int y)
            {
                return x + y;
            }

        }
       
        static void Main(string[] args)
        {
            MainClass.display();
            Console.WriteLine(MainClass.add(10, 20));
            Console.WriteLine(Math.PI);
            Console.ReadKey();
        }
    }
}
