using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Palinrome_Detector
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = new string[5];

            Console.WriteLine("Enter 5 words:");

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Word #{i + 1}: ");
                words[i] = Console.ReadLine();
            }

            Console.WriteLine("\nPalindrome Check:");

            foreach (string word in words)
            {
                string reversed = new string(word.Reverse().ToArray());

                if (word.Equals(reversed, StringComparison.OrdinalIgnoreCase))
                    Console.WriteLine($"{word} → Palindrome");
                else
                    Console.WriteLine($"{word} → Not a Palindrome");
            }
        }
    }
}
