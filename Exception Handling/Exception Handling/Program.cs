using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exception_Handling
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter a first number:");
                int a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter a second number:");
                int b = Convert.ToInt32(Console.ReadLine());
                if (b <= 0)
                {
                    throw new ArgumentException("Cannot be zero!!"); //to raise a user defined exception e.g:- age cannot be negative
                }
                int c = a / b;
                Console.WriteLine($"The result is {c}");
            }

            catch(DivideByZeroException)
            {
                Console.WriteLine("Divide by Zero!!"); // user defined message
            }

            catch(FormatException ex)
            {
                Console.WriteLine(ex.Message); // for default message
            }
            
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Error Occured!!");

            }
            finally
            {
                Console.WriteLine("Program Ends!!"); 
            }
            Console.ReadKey();
        }
    }
}
