using System;
namespace Övning3_5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv in två tall på olika rader.");
            int x = int.Parse(Console.ReadLine());
            int y = int.Parse(Console.ReadLine());
            Console.WriteLine("Vällj ett räknesätt genom att välja numret till rätt räknesätt.");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraktion");
            Console.WriteLine("3. Multilikation");
            Console.WriteLine("4. Divition");
            int z = int.Parse(Console.ReadLine());
            switch (z)
            {
                case 1:
                    Console.WriteLine(x + y);
                    break;
                case 2:
                    Console.WriteLine(x - y);
                    break;
                case 3:
                    Console.WriteLine(x * y);
                    break;
                case 4:
                    Console.WriteLine(x / y);
                    break;
            }
        }
    }
}