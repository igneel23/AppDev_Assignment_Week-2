using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DateTime birthDate = new DateTime(2006, 08, 09);
            DateTime today = DateTime.Now;
            TimeSpan ageSpan = today - birthDate;
            int ageYears = (int)(ageSpan.Days / 365.25);

            Console.WriteLine($"Birthdate: {birthDate:d}");
            Console.WriteLine($"Today: {today:d}");
            Console.WriteLine($"Age: {ageYears} years");

            DateTime plusTenDays = birthDate.AddDays(10);
            Console.WriteLine($"Birthdate + 10 days: {plusTenDays:d}");
        }
    }
}
