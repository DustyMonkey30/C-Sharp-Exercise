using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineTestQ3
{
    class Search
    {
        static void Main()
        {
            int[] numbers = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };

            try
            {
                Console.WriteLine("Enter a number to search:");
                int search = Convert.ToInt32(Console.ReadLine());
                int position = -1;
     

                for (int i = 0; i < numbers.Length; i++)
                {
                    if (numbers[i] == search)
                    {
                        position = i;
                        break;
                    }
                }

                if (position!=-1)
                {
                    Console.WriteLine($"Value {search} found in array.");
                }
                else
                {
                    Console.WriteLine("Value not found in the array");
                }
            }

            catch (FormatException)
            {
                Console.WriteLine("Please enter an integer number.");
            }

            finally
            {
                Console.WriteLine("Search operation completed.");
                Console.ReadKey();
            }
        }
    }
}
