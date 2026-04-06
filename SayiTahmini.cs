using System;

namespace SayiTahminOyunu
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("    SAYI TAHMIN OYUNUNA HOS GELDINIZ    ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            
            Random rnd = new Random();
            int tutulanSayi = rnd.Next(1, 101); // 1 ile 100 arasında
            int tahmin = 0;
            int hak = 10;
            bool bildiMi = false;

            Console.WriteLine("\nBilgisayar 1 ile 100 arasinda rastgele bir sayi tuttu.");
            Console.WriteLine("Bu sayiyi bulmak icin toplam " + hak + " deneme hakkiniz var.");
            Console.WriteLine("Basarilar!\n");

            while (hak > 0 && !bildiMi)
            {
                Console.Write("Tahmininizi girin: ");
                string giris = Console.ReadLine();
                
                // Girilen değer sayı mı kontrolü
                if (int.TryParse(giris, out tahmin))
                {
                    if (tahmin < 1 || tahmin > 100)
                    {
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("Lutfen sadece 1 ile 100 arasinda bir sayi girin.\n");
                        Console.ResetColor();
                        continue;
                    }

                    hak--;

                    if (tahmin == tutulanSayi)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n🎉 TEBRIKLER! " + (10 - hak) + ". denemede dogru bildiniz!");
                        Console.ResetColor();
                        bildiMi = true;
                    }
                    else if (tahmin < tutulanSayi)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("-> Daha BUYUK bir sayi soyleyin. (Kalan hak: " + hak + ")\n");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("-> Daha KUCUK bir sayi soyleyin. (Kalan hak: " + hak + ")\n");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Hatali giris! Lutfen sadece sayi giriniz.\n");
                    Console.ResetColor();
                }
            }

            if (!bildiMi)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nMAALESEF, DENEME HAKKINIZ BITTI!");
                Console.WriteLine("Bilgisayarin tuttugu sayi: " + tutulanSayi);
                Console.ResetColor();
            }

            Console.WriteLine("\nCikmak icin klavyeden herhangi bir tusa basin...");
            Console.ReadKey();
        }
    }
}
