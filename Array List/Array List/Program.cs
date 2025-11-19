using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;


namespace Array_List
{
    class Program
    {
        static void Main(string[] args)
        {
            ArrayList al = new ArrayList();
            al.Add(100);
            al.Add(200);
            al.Add(300);
            al.Add("Red");
            for (int i = 0; i < al.Count; i++)
            {
                Console.WriteLine(al[i]);

            }
            Console.ReadKey();
        }
    }
}
