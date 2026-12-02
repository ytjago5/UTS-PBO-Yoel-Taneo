using System;
using System.Globalization;

namespace SiakadConsole.Helpers
{
    // Pengubah angka dan tanggal menjadi teks tampilan (koma desimal, seperti di soal: 4,00).
    public static class Format
    {
        public static string Sks(decimal sks)
        {
            return sks.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ',');
        }

        public static string Angka(decimal angka)
        {
            return angka.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ',');
        }

        // IPS atau IPK; null berarti belum ada SKS yang dinilai.
        public static string Indeks(decimal? nilai)
        {
            if (nilai == null)
            {
                return "Belum tersedia";
            }

            return nilai.Value.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');
        }

        public static string Tanggal(DateTime tanggal)
        {
            return tanggal.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
        }

        // SksMatakuliah pada model Nilai bertipe string ("3", "2.5"); fungsi ini mengubahnya kembali menjadi angka.
        public static decimal SksDariString(string teks)
        {
            if (decimal.TryParse(teks, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal sks))
            {
                return sks;
            }

            return 0m;
        }

        // Kebalikannya: angka SKS disimpan ke Nilai sebagai string (format tetap, tidak tergantung bahasa komputer).
        public static string SksKeString(decimal sks)
        {
            return sks.ToString("0.##", CultureInfo.InvariantCulture);
        }
    }
}
