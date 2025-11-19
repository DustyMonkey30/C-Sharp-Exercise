using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_word_count
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a string: ");
            string a = Console.ReadLine();

            int count = 1;
            char space = ' ';
            for (int i = 0; i < a.Length; i++)
            {
                if(a[i]==space)
                {
                    count++;
                }
            }
            Console.WriteLine($"Word Count:{count}");

            string[] words = a.Split();
            Console.WriteLine(words);
            foreach(string j in words)
            {
                Console.WriteLine(j);
            }
            Console.WriteLine(words.Length);
            Console.ReadKey();

        }
    }
}
