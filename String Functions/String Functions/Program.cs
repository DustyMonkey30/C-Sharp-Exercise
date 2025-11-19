using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_Functions
{
    class Program
    {
        static void Main(string[] args)
        {
            //string a = "Apple";
            //string b = "Apple";
            //int c = a.CompareTo(b);
            //Boolean d = a.Equals(b);
            //Console.WriteLine(d);
            //Console.WriteLine(c);
            //Console.WriteLine(b.GetType());
            //Console.ReadKey();

            string s = "Pineapple is Yellow";
            string t = s.Remove(0,4);
            string x = "Apple is Red";
            string y = x.Substring(5);
            Console.WriteLine(y);
            Console.WriteLine(t);
            Console.ReadKey();
        }
        
    }
}
