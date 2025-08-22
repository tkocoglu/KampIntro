using System;

namespace KampIntro
{
    class Program
    {
        static void Main(string[] args)
        {
            double dolarDun = 3.5;
            double dolarBugun = 4.5;

            if (dolarDun > dolarBugun) 
            {
                Console.WriteLine("azalış oku");
            }
            else
            {
                Console.WriteLine("artış oku");
            }
        }
    }
}
