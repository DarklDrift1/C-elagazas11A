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

            Console.WriteLine("3. feladat:");
            Console.WriteLine("-----------------");
            Console.Write("Kérem adjon meg egy számot (1-12): ");
            int month = int.Parse(Console.ReadLine());
            string evszak = "";
            if (month == 0 || month > 12)
            {
                Console.WriteLine($"Hiba: 1");
            }
            if (month == 12 || month <= 2)
            {
                evszak = "TÉL";
            }
            else if (month >= 3 && month <= 5)
            {
                evszak = "TAVASZ";
            }
            else if (month >= 6 && month <= 8)
            {
                evszak = "NYÁR";
            }
            else if (month >= 9 && month <= 11)
            {
                evszak = "ŐSZ";
            }
            Console.WriteLine($"Az évszak {evszak}");

            Console.WriteLine("4. feladat: ");
            Console.WriteLine("-----------------");
            Console.Write("Kérem adja meg az életkorát: ");
            int age = int.Parse(Console.ReadLine());
            if (age >= 18)
            {
                Console.WriteLine("Ön SZAVAZHAT");
            }
            else
            {
                Console.WriteLine("Ön MÉG NEM SZAVAZHAT");
            }

            Console.WriteLine("5. feladat: ");
            Console.WriteLine("-----------------");
            Console.Write("Kérem adja meg az osztályzatát (1-5): ");
            number = int.Parse(Console.ReadLine());
            if (number == 1 || number == 2)
            {
                Console.WriteLine($"ELÉGTELEN");
            }
            else if (number == 3)
            {
                Console.WriteLine($"ELÉGSÉGES");
            }
            else if (number == 4)
            {
                Console.WriteLine($"JÓ");
            }
            else if (number == 5)
            {
                Console.WriteLine($"JELES");
            }

            Console.WriteLine("6. feladat: ");
            Console.WriteLine("-----------------");
            Random rnd = new Random();
            number = rnd.Next(1, 50);
            Console.Write("Kérem adjon meg egy számot (1-50): ");
            int guessnumber = int.Parse(Console.ReadLine());
            if (guessnumber == number)
            {
                Console.WriteLine($"ELTALÁLTA");
            }
            else if (guessnumber > number)
            {
                Console.WriteLine("A szám kisebb...");
            }
            else
            {
                Console.WriteLine("A szám nagyobb...");
            }

            Console.WriteLine("7. feladat: ");
            Console.WriteLine("-----------------");
            Console.Write("Kérem adjon meg egy számot: ");
            number = int.Parse(Console.ReadLine());
            if (number % 2 == 0 && number > 0)
            {
                Console.WriteLine($"A szám ({number}) páros és pozitív");
            }
            else
            {
                Console.WriteLine($"A szám ({number}) NEM páros és pozitív");
            }

            Console.WriteLine("8. feladat: ");
            Console.WriteLine("-----------------");
            Console.Write("Kérem adjon meg egy számot: ");
            string chr = Console.ReadLine();
            if (char.IsNumber(chr[0]))
            {
                Console.WriteLine("A karakter szám");
            }
            else
            {
                Console.WriteLine("A karakter betű");
            }

            Console.WriteLine("9. feladat: ");
            Console.WriteLine("-----------------");
            Console.Write("Kérem adja meg a jelszót: ");
            string password_secret = "titok123";
            string password_guess = Console.ReadLine();
            if (password_guess == password_secret)
            {
                Console.WriteLine("Sikeres azonosítás!");
            }
            else
            {
                Console.WriteLine("Sikertelen azonosítás!");
            }

            Console.WriteLine("10. feladat: ");
            Console.WriteLine("-----------------");
            Console.WriteLine("Kérem adjon meg három számot: ");
            List<int> list = new List<int>();
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"{i+1}. szám: ");
                list.Add(int.Parse(Console.ReadLine()));
            }
            list.Sort();
            list.Reverse();
            Console.WriteLine($"A 3 számközül a legnagyobb az {list[0]}");
        }
    }
}
