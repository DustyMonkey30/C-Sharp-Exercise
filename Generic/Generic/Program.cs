using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generic
{

    public class Gen<X, Y>
    {
        public X a;
        public Y b;
        public Gen(X i, Y j)
        {
            a = i;
            b = j;
        }


    }
    class Program
    {
        static void Main(string[] args)
        {
            Gen<int, int> ob1 = new Gen<int, int>(10, 20);
            Console.WriteLine(ob1.a);
            Console.WriteLine(ob1.b);

            Gen<string, string> ob2 = new Gen<string, string>("Apple", "Watermelon");
            Console.WriteLine(ob2.a);
            Console.WriteLine(ob2.b);

            Console.ReadKey();
        }
    }
}
