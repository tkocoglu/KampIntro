using Metotlar;
using System;

namespace KampIntro
{
    class Program
    {
        static void Main(string[] args)
        {
            Urunler urun1 = new Urunler();
            urun1.Adi = "Karpuz";
            urun1.Fiyat = 80;
            urun1.Aciklama = "Adana Karpuzu";

            Urunler urun2 = new Urunler();
            urun2.Adi = "Elma";
            urun2.Fiyat = 30;
            urun2.Aciklama = "Amasya Elma";

            Urunler[] urunler = new Urunler[] {urun1, urun2};

            foreach (var urun in urunler)
            {
                Console.WriteLine(urun.Adi);
                Console.WriteLine(urun.Fiyat);
                Console.WriteLine(urun.Aciklama);
                Console.WriteLine("-----------------------------");

                Console.WriteLine("------------------------Metthodlar------------------");
                //instance - örnek
                //encapsulation

                SepetManager sepetManager = new SepetManager();

                sepetManager.Ekle(urun1);
                sepetManager.Ekle(urun2);

                sepetManager.Ekle2("Şeftali", "Kılı şeftali", 25, 32);
            }
        }
    }
}


//best paradistc