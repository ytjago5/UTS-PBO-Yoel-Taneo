using System;

namespace SiakadConsole.Helpers
{
    // Hasil sebuah operasi: berhasil atau ditolak, beserta pesannya.
    // Method logika mengembalikan Hasil; tampilan ke layar dilakukan lewat Cetak().
    public class Hasil
    {
        public bool Berhasil { get; }
        public string Pesan { get; }

        private Hasil(bool berhasil, string pesan)
        {
            Berhasil = berhasil;
            Pesan = pesan;
        }

        public static Hasil Ok(string pesan)
        {
            return new Hasil(true, pesan);
        }

        public static Hasil Tolak(string pesan)
        {
            return new Hasil(false, pesan);
        }

        public void Cetak()
        {
            Console.WriteLine((Berhasil ? "[BERHASIL] " : "[DITOLAK] ") + Pesan);
        }
    }
}
