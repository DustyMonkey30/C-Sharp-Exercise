using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_Builder
{
    class Program
    {
        static void Main(string[] args)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Apple");
            sb.Append(" kiwi");
            sb.Append(" is red");
            Console.WriteLine(sb);
            Console.ReadKey();

        }
    }
}
