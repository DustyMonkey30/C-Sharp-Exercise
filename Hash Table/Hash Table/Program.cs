using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace Hash_Table
{
    class Program
    {
        static void Main(string[] args)
        {
            Hashtable ht = new Hashtable();
            ht.Add(4, "Red");
            ht.Add(1, "Green");
            ht.Add(5, "Yellow");
            ht.Add(2, 67);
            foreach(DictionaryEntry i in ht)
            {
                Console.WriteLine(i.Key + " " + i.Value);
            }

            Console.ReadKey();
        }
    }
}
