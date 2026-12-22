using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OgrenciIsleriOtomasyonu
{
    public static class NotHesaplayici
    {
        public static (decimal Ortalama, string HarfNotu, string Durum) Hesapla(decimal vize, decimal finalNotu)
        {
            decimal ortalama = Math.Round((vize * 0.40m) + (finalNotu * 0.60m), 2);

            string harf;
            if (ortalama >= 90) harf = "AA";
            else if (ortalama >= 80) harf = "BA";
            else if (ortalama >= 70) harf = "BB";
            else if (ortalama >= 60) harf = "CB";
            else if (ortalama >= 50) harf = "CC";
            else harf = "FF";

            string durum = (ortalama >= 50 && finalNotu >= 45) ? "Geçti" : "Kaldı";
            return (ortalama, harf, durum);
        }
    }
}
