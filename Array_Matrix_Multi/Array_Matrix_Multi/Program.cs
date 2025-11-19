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

            Console.Write("Enter the 2nd matrix row size:");
            int r2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the 2nd matrix column size:");
            int c2 = Convert.ToInt32(Console.ReadLine());

            int[,] a = new int[r1, c1];
            int[,] b = new int[r2, c2];
            int[,] c = new int[r1, c2];

            if (r1 == c2)
            {
                Console.WriteLine("Enter elements for A:");
                for (int i = 0; i < r1; i++)
                {

                    for (int j = 0; j < c1; j++)
                    {
                        a[i, j] = Convert.ToInt32(Console.ReadLine());
                    }
                }
                Console.WriteLine("Matrix A:");
                for (int i = 0; i < r1; i++)
                {
                    for (int j = 0; j< c1; j++)
                    {
                        Console.Write(a[i, j]);
                        Console.Write(" ");
                    }
                    Console.WriteLine();
                }
            
            Console.WriteLine("Enter elements for B:");
            for (int i = 0; i < r2; i++)
            {

                for (int j = 0; j < c2; j++)
                {
                    b[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            Console.WriteLine("Matrix B:");
            for (int i = 0; i < r2; i++)
            {
                for (int j = 0; j < c2; j++)
                {
                    Console.Write(b[i, j]);
                    Console.Write(" ");
                }
                Console.WriteLine();
            }
            for(int i=0;i<r1;i++)
                {
                    for(int j=0;j<c2;j++)
                    {
                        for(int k=0;j<c1;j++)
                        {
                            c[i, j] += a[i, k] * b[k, j];
                        }
                    }
                }
        }
            else
            {
                Console.WriteLine("Matrix Multiplication not possible!!");
            }
            Console.ReadKey();
        }
    }
}
              