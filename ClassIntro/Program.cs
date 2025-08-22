using System;

namespace KampIntro
{
    class Program
    {
        static void Main(string[] args)
        {
            Kurs kurs1 = new Kurs();

            kurs1.KursAdi = "java";
            kurs1.Egitmen = "Engin Demirog";
            kurs1.IzlenmeOrani = 98;

            Kurs kurs2 = new Kurs();
            kurs2.KursAdi = "pytoh";
            kurs2.Egitmen = "Ramazan Karabağ";
            kurs2.IzlenmeOrani = 98;

            Kurs kurs3 = new Kurs();
            kurs3.KursAdi = "yazılım geliştirme";
            kurs3.Egitmen = "Alattin Duman";
            kurs3.IzlenmeOrani = 98;

            Kurs[] kurslar = new Kurs[] { kurs1, kurs2, kurs3 };

            foreach (var kurs in kurslar)
            {
                Console.WriteLine($"{kurs.KursAdi}  :  {kurs.Egitmen}");
            }
        } 
    }

    public class Kurs
    {
        public string KursAdi { get; set; }
        public string Egitmen { get; set; }
        public int IzlenmeOrani { get; set; }
    }
}
