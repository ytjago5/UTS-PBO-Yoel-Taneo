using System;
using System.Collections.Generic;
using System.Linq;

namespace SiakadConsole.Helpers
{
    // Mencetak data dalam bentuk tabel teks di console.
    public static class Tabel
    {
        public static void Cetak(string[] judul, List<string[]> baris)
        {
            int[] lebar = judul.Select(j => j.Length).ToArray();
            foreach (string[] sel in baris)
            {
                for (int i = 0; i < sel.Length; i++)
                {
                    lebar[i] = Math.Max(lebar[i], sel[i].Length);
                }
            }

            string garis = "+" + string.Join("+", lebar.Select(l => new string('-', l + 2))) + "+";

            Console.WriteLine(garis);
            CetakBaris(judul, lebar);
            Console.WriteLine(garis);
            foreach (string[] sel in baris)
            {
                CetakBaris(sel, lebar);
            }
            Console.WriteLine(garis);
        }

        private static void CetakBaris(string[] sel, int[] lebar)
        {
            Console.WriteLine("| " + string.Join(" | ", sel.Select((teks, i) => teks.PadRight(lebar[i]))) + " |");
        }
    }
}
