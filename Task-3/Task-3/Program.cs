using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            byte b = 10;
            short s = 20;
            int i = 42;
            long l = 40000L;
            float f = 5.5f;
            double d = 3.14;
            decimal dec = 10.5m;
            char c = 'A';
            bool flag = true;

            // Type conversions
            string intToString = i.ToString();
            double stringToDouble = Convert.ToDouble("3.14");

            Console.WriteLine($"byte: {b}, short: {s}, int: {i}, long: {l}, float: {f}, double: {d}, decimal: {dec}, char: {c}, bool: {flag}");
            Console.WriteLine("");
            Console.WriteLine($"intToString: {intToString}, stringToDouble: {stringToDouble}");
        }
    }
}
