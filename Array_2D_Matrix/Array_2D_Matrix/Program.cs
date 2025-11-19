using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_2D_Matrix
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the 1st matrix row size:");
            int r1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the 1st matrix column size:");
            int c1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter elements:");
            int[,] a = new int[r1, c1];
            for (int i = 0; i < r1; i++)
            {
                for (int j = 0; i < c1; i++)
                {
                    a[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            Console.WriteLine("Matrix A:");
            for (int i = 0; i < r1; i++)
            {
                for (int j = 0; i < c1; i++)
                {
                    Console.Write(a[i, j]);
                    Console.Write(" ");
                }
                Console.WriteLine();
            }

            Console.Write("Enter the 2nd matrix row size:");
            int r2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the 2nd matrix column size:");
            int c2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter elements:");
            int[,] b = new int[r2, c2];
            for (int i = 0; i < r2; i++)
            {
                for (int j = 0; i < c2; i++)
                {
                    b[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            Console.WriteLine("Matrix B:");
            for (int i = 0; i < r2; i++)
            {
                for (int j = 0; i < c2; i++)
                {
                    Console.Write(b[i, j]);
                    Console.Write(" ");
                }
                Console.WriteLine();
            }

            int[,] c = new int[r1, c1];
            if (r1 == r2 && c1 == c2)
            {
                for (int i = 0; i < r1; i++)
                {
                    for (int j = 0; j < c1; j++)
                    {
                        c[i,j]= a[i, j] + b[i, j];
                    }
                }

                Console.WriteLine("Result of Matrix Addition:");
                for (int i = 0; i < r1; i++)
                {
                    for (int j = 0; j < c1; j++)
                    {
                        Console.Write(c[i, j]);
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Matrix addition not possible");
            }
            Console.ReadKey();

        }
    }
}
