using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineTestQ2
{
    class Counter
    {
        private string text;
        public Counter(string input)
        {
            text = input;
        }

        public int CountWords()
        {
            int count = 0;
            int wordStart = -1;

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] != ' ')
                {
                    if (wordStart == -1)
                    {
                        wordStart = i;
                    }
                }
                else
                {
                    count++;
                    wordStart = -1;

                }
            }
            if (wordStart != -1)
            {
                count++;
            }
            return count;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a sentence:");
            string sentence = Console.ReadLine();

            Counter count = new Counter(sentence);
            int wordCount = count.CountWords();

            Console.WriteLine($"Total words: {wordCount}");
            Console.ReadKey();
        }
    }
}