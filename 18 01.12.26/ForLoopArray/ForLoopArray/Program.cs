using System.Diagnostics.Metrics;

namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            string[] letters = { "H", "e", "l", "l", "o" };

            for (int i = 0; i < letters.Length; i++)
            {
                Console.WriteLine(letters[i]);
            }
            Console.WriteLine("-----------------------------------");

            //kasutage foreachi, et saada sama tulemis mis for loopiga
            foreach (var letter in letters)
            {
                Console.WriteLine(letter);
            }

        }
    }
}