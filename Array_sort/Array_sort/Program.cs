using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_sort
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] sort = { 2, 108, 15, 32, 67, 90 };
            Console.WriteLine("The array before sorting:");
            for (int i = 0; i < sort.Length; i++)
            {
                Console.WriteLine(sort[i]);
            }

            for (int i = 0; i < sort.Length; i++)
            {
                for (int j = i; j < sort.Length; j++)
                {
                    if (sort[i] > sort[j])
                    {
                        int temp = sort[i];
                        sort[i] = sort[j];
                        sort[j] = temp;
                    }
                }
            }

            Console.WriteLine("The array after sorting:");
            for (int i = 0; i < sort.Length; i++)
            {
                Console.WriteLine(sort[i]);
            }

            Console.ReadKey();
        }
    }
}
