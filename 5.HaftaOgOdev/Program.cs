namespace _5.HaftaOgOdev
{
    //1. 1’den n’e Kadar Sayıları Rekürsif Yazdır
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        static void BirdenNyeYazdir(int n)
    //        {
    //            if (n == 0) return; // Durma noktası
    //            BirdenNyeYazdir(n - 1); // Rekürsif çağrı
    //            Console.WriteLine(n);
    //        }
    //    }
    //}



    //******************
    //2. n’den 1’e Kadar Sayıları Rekürsif Yazdır
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        static void NdenBireYazdir(int n)
    //        {
    //            if (n == 0) return;
    //            Console.WriteLine(n);
    //            NdenBireYazdir(n - 1);
    //        }
    //    }
    //}

    //*****************
    //3. Bir Dizinin Elemanlarını Rekürsif Yazdır
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        static void DiziYazdir(int[] dizi, int index)
    //        {
    //            if (index == dizi.Length) return; // Dizi bittiğinde dur
    //            Console.WriteLine(dizi[index]);
    //            DiziYazdir(dizi, index + 1);
    //        }
    //    }
    //}
    //******************
    //4. Bir String’i Rekürsif Ters Çevir
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        static string TersCevir(string metin)
    //        {
    //            if (metin.Length <= 1) return metin;
    //            // Son karakter + geri kalan metnin tersi
    //            return metin[metin.Length - 1] + TersCevir(metin.Substring(0, metin.Length - 1));
    //        }
    //    }
    //}
    //********************
    //5. 1’den n’e Kadar Toplamı Rekürsif Bul
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        static int ToplamBul(int n)
    //        {
    //            if (n == 1) return 1;
    //            return n + ToplamBul(n - 1);
    //        }
    //    }
    //}
    //********************
    //6. Bir Dizide En Büyük Elemanı Rekürsif Bul
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        static int EnBuyukBul(int[] dizi, int n)
    //        {
    //            if (n == 1) return dizi[0];
    //            return Math.Max(dizi[n - 1], EnBuyukBul(dizi, n - 1));
    //        }
    //    }
    //}
    //*************************
    //7. Bir Sayının Basamakları Toplamını Rekürsif Hesapla
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        static int BasamakToplami(int sayi)
    //        {
    //            if (sayi == 0) return 0;
    //            return (sayi % 10) + BasamakToplami(sayi / 10);
    //        }
    //    }
    //}
}

