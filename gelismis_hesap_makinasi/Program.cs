using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace odev
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=========GELİŞMİŞ HESAP MAKİNASI==========");
            Console.WriteLine("adınız soyadınız:");
            string isim = Console.ReadLine();
            Console.WriteLine($"merhaba {isim},hoş geldiniz!");
            Console.WriteLine("1.sayıyı giriniz:");
            int say1 = Convert.ToInt32( Console.ReadLine());
            Console.WriteLine("2.sayıyı giriniz:");
            int say2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("lütfen işlem giriniz.toplam 1,çıkarma 2," + "çarpma 3, bölme 4, mod alma 5");
            int islem = Convert.ToInt32(Console.ReadLine());
            if (say1 % 2 == 0) 
            {
                Console.WriteLine(" 1. sayı çiftttir sayıdır");
            }
            else
            {
                Console.WriteLine(" 1. sayı tek sayıdır");
            }

            if (say1>10||say2>10)
            {
                Console.WriteLine("sayılardan biri 10'dan büyüktür...");
            }
            
            if (say1 > say2)
            {
                Console.WriteLine("1.sayı 2.sayıdan büyüktür...");
                
            }
            else
            {
                Console.WriteLine("2.sayı 1.sayıdan küçüktür...");
            }

            switch (islem)
            {
                case 1: Console.WriteLine("{0}+{1}={2}", say1, say2, (say1 + say2)); break;
                case 2: Console.WriteLine("{0}-{1}={2}", say1, say2, (say1 - say2)); break;
                case 3: Console.WriteLine("{0}*{1}={2}", say1, say2, (say1 * say2)); break;
                case 4: Console.WriteLine("{0}/{1}={2}", say1, say2, (say1 / say2)); break;
                case 5: Console.WriteLine("{0}%{1}={2}", say1, say2, (say1 % say2)); break;
                default: Console.WriteLine("böyle bir işlem yoktur."); break;
            }
        }
    }
}
