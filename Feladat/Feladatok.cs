using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Feladat
{
    internal class Feladatok
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. feladat: ");
            Console.WriteLine("-----------------");
            Console.Write("Kérem adjon meg egy számot: ");
            int number = int.Parse(Console.ReadLine());
            if (number % 2 == 0)
            {
                Console.WriteLine($"A szám ({number}) páros");
            }
            else
            {
                Console.WriteLine($"A szám ({number}) páratlan");
            }

            Console.WriteLine("2. feladat:");
            Console.WriteLine("-----------------");
            Console.Write("Kérem adjon meg egy számot: ");
            number = int.Parse(Console.ReadLine());
            if (number > 0)
            {
                Console.WriteLine($"A szám ({number}) pozitív");
            }
            else if (number < 0)
            {
                Console.WriteLine($"A szám ({number}) negatív");
            }
            else
            {
                Console.WriteLine($"A szám ({number}) nulla");
            }
        }
    }
}
