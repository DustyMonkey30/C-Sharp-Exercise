using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter array length:");
            int length = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[length];
            Console.WriteLine("Enter the elements:");
            for (int i = 0; i < length; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("The array elements:");
            for (int i = 0; i < length; i++)
            {
                Console.WriteLine(arr[i]);

            }
            int sum = 0;
            Console.WriteLine("The sum of array elements are:");
            for (int i = 0; i < length; i++)
            {
                sum = sum + arr[i];


            }
            Console.WriteLine(sum);
            Console.WriteLine("Enter the value to check in array:");
            int value = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < length; i++)
            {
                if (value == arr[i])
                {
                    Console.WriteLine("The value is in array.");
                }
                else
                {
                    Console.WriteLine("The value is not in array.");

                }
            }
            Console.ReadKey();
        }

        
        }
}

