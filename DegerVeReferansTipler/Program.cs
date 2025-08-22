
using System;

namespace KampIntro
{
    class Program
    {
        static void Main(string[] args)
        {
            //int , decimal, float, double, bool == değer tip
            //array , class, interface == referance tip

            int sayi1 = 10;
            int sayi2 = 20;
            sayi1 = sayi2;
            sayi2 = 65;
            Console.WriteLine(sayi1); 
              
            int[] sayilar1 = new int[] { 1, 2, 3 };
            int[] sayilar2 = new int[] { 10, 20, 30 };
            sayilar1  = sayilar2;
            sayilar2[0] = 777;
            Console.WriteLine(sayilar1[0]);
        }
    }
}