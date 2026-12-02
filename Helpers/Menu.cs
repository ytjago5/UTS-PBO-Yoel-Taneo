using System;

namespace SiakadConsole.Helpers
{
    // Satu butir menu: teks yang tampil dan aksi yang dijalankan.
    public class ButirMenu
    {
        public string Teks { get; }
        public Action Aksi { get; }

        public ButirMenu(string teks, Action aksi)
        {
            Teks = teks;
            Aksi = aksi;
        }
    }

    public static class Menu
    {
        // Menampilkan menu bernomor; pilihan terakhir (otomatis) adalah Kembali.
        public static void Jalankan(string judul, params ButirMenu[] butir)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== " + judul + " ===");
                for (int i = 0; i < butir.Length; i++)
                {
                    Console.WriteLine((i + 1) + ". " + butir[i].Teks);
                }
                Console.WriteLine((butir.Length + 1) + ". Kembali");

                int pilihan = Masukan.BacaPilihanMenu(butir.Length + 1);
                if (pilihan == butir.Length + 1)
                {
                    return;
                }

                butir[pilihan - 1].Aksi();
            }
        }
    }
}
