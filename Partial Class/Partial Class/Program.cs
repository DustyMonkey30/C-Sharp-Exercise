using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Partial_Class
{
    class Program
    {
        partial class Emp
        {
           public string name { get; set; }
           public int age { get; set; }

        }

        partial class Emp
        {
            public string address { get; set; }
            public string email { get; set; }
        }
        static void Main(string[] args)
        {
            Emp ob = new Emp();
            ob.name = "ajith";
            ob.age = 21;
            ob.address = "Calicut";
            ob.email = "abc123@gmail.com";
            Console.WriteLine(ob.name);
            Console.WriteLine(ob.age);
            Console.WriteLine(ob.address);
            Console.WriteLine(ob.email);
            Console.ReadKey();
        }
    }
}
