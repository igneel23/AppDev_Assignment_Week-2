using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    internal class Program
    {
       static void Main()
    {
        // Circle.PI = 3.14151; // ❌ Error: cannot assign to 'PI' because it is a constant
        double radius = 5;
        double area = Circle.PI * radius * radius;
        double perimeter = 2 * Circle.PI * radius;

        Console.WriteLine($"Area: {area}");
        Console.WriteLine($"Perimeter: {perimeter}");
    }
    }
}
