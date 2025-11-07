using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] favNumbers = { 1, 2, 3, 4, 5 };
            Array.Sort(favNumbers);
            Array.Reverse(favNumbers);

            Console.WriteLine("Reversed Sorted Numbers:");
            for (int j = 0; j < favNumbers.Length; j++)
            {
                Console.WriteLine(favNumbers[j]);
            }

            int index = Array.IndexOf(favNumbers, 5);
            Console.WriteLine($"Position of number 5: {index}");
        }
    }
}
