using System;
using System.IO;
using SiakadConsole.Controllers;
using SiakadConsole.Data;
using SiakadConsole.Helpers;
using SiakadConsole.Models;

namespace SiakadConsole
{
    // Program.cs hanya berisi menu peran. Semua aturan data ada di Controllers.
    internal static class Program
    {
        private static void Main()
        {
            DataStore.IsiDataContoh();

            try
            {
                JalankanMenuPeran();
            }
            catch (EndOfStreamException)
            {
                // Terjadi jika masukan habis (misalnya input dari berkas), bukan kesalahan program.
                Console.WriteLine();
                Console.WriteLine("Masukan berakhir. Program ditutup.");
            }
        }

        // ===== Menu pilihan peran (tampil langsung saat program dijalankan) =====

        private static void JalankanMenuPeran()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== SIAKAD CONSOLE ===");
                SemesterController.TampilkanSemesterAktif();
                Console.WriteLine("Pilih peran:");
                Console.WriteLine("1. Admin Universitas");
                Console.WriteLine("2. Admin Prodi");
                Console.WriteLine("3. Dosen");
                Console.WriteLine("4. Mahasiswa");
                Console.WriteLine("5. Keluar");

                bool keluar = false;
                switch (Masukan.BacaPilihanMenu(5))
                {
                    case 1: keluar = PeranAdminUniversitas(); break;
                    case 2: keluar = PeranAdminProdi(); break;
                    case 3: keluar = PeranDosen(); break;
                    case 4: keluar = PeranMahasiswa(); break;
                    case 5: keluar = true; break;
                }

                if (keluar)
                {
                    Console.WriteLine("Terima kasih. Program selesai.");
                    return;
                }
            }
        }

        // Setiap menu peran mengembalikan true jika pengguna memilih Keluar,
        // dan false jika memilih Kembali (kembali ke menu pilihan peran).

        // ===== Admin Universitas: langsung mengelola data =====

        private static bool PeranAdminUniversitas()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== ADMIN UNIVERSITAS ===");
                Console.WriteLine("1. Program Studi");
                Console.WriteLine("2. Mahasiswa");
                Console.WriteLine("3. Dosen");
                Console.WriteLine("4. Semester");
                Console.WriteLine("5. Kembali (ganti peran)");
                Console.WriteLine("6. Keluar");

                switch (Masukan.BacaPilihanMenu(6))
                {
                    case 1:
                        Menu.Jalankan("PROGRAM STUDI",
                            new ButirMenu("Tampilkan semua prodi", ProdiController.Tampilkan),
                            new ButirMenu("Tambah prodi", ProdiController.Tambah),
                            new ButirMenu("Ubah nama/alias prodi", ProdiController.Ubah),
                            new ButirMenu("Hapus prodi", ProdiController.Hapus));
                        break;
                    case 2:
                        Menu.Jalankan("MAHASISWA",
                            new ButirMenu("Tampilkan seluruh mahasiswa", MahasiswaController.TampilkanSemua),
                            new ButirMenu("Filter per prodi", MahasiswaController.TampilkanFilterProdi),
                            new ButirMenu("Filter per angkatan", MahasiswaController.TampilkanFilterAngkatan),
                            new ButirMenu("Tambah mahasiswa", MahasiswaController.Tambah),
                            new ButirMenu("Ubah mahasiswa", MahasiswaController.Ubah),
                            new ButirMenu("Hapus mahasiswa", MahasiswaController.Hapus));
                        break;
                    case 3:
                        Menu.Jalankan("DOSEN",
                            new ButirMenu("Tampilkan semua dosen", DosenController.Tampilkan),
                            new ButirMenu("Tambah dosen", DosenController.Tambah),
                            new ButirMenu("Ubah dosen", DosenController.Ubah),
                            new ButirMenu("Hapus dosen", DosenController.Hapus));
                        break;
                    case 4:
                        Menu.Jalankan("SEMESTER",
                            new ButirMenu("Tampilkan semua semester", SemesterController.Tampilkan),
                            new ButirMenu("Tambah semester", SemesterController.Tambah),
                            new ButirMenu("Ubah nama semester", SemesterController.Ubah),
                            new ButirMenu("Hapus semester", SemesterController.Hapus),
                            new ButirMenu("Tetapkan semester aktif", SemesterController.TetapkanAktif));
                        break;
                    case 5:
                        return false;
                    case 6:
                        return true;
                }
            }
        }

        // ===== Admin Prodi: pilih prodi (KodeProdi) dulu, lalu semua data difilter ke prodi itu =====

        private static bool PeranAdminProdi()
        {
            Console.WriteLine();
            Console.WriteLine("-- Admin Prodi: pilih prodi --");
            Prodi? terpilih = ProdiController.Pilih();
            if (terpilih == null)
            {
                return false;
            }

            Prodi prodi = terpilih;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== ADMIN PRODI: " + prodi.NamaProdi + " (" + prodi.KodeProdi + ") ===");
                SemesterController.TampilkanSemesterAktif();
                Console.WriteLine("1. Daftar mahasiswa prodi");
                Console.WriteLine("2. Mata kuliah");
                Console.WriteLine("3. Kelas kuliah (semester aktif)");
                Console.WriteLine("4. Kembali (ganti peran)");
                Console.WriteLine("5. Keluar");

                switch (Masukan.BacaPilihanMenu(5))
                {
                    case 1:
                        MahasiswaController.TampilkanPerProdi(prodi);
                        break;
                    case 2:
                        Menu.Jalankan("MATA KULIAH - " + prodi.NamaProdi,
                            new ButirMenu("Tampilkan mata kuliah", () => MataKuliahController.TampilkanPerProdi(prodi)),
                            new ButirMenu("Tambah mata kuliah", () => MataKuliahController.Tambah(prodi)),
                            new ButirMenu("Ubah mata kuliah", () => MataKuliahController.Ubah(prodi)),
                            new ButirMenu("Hapus mata kuliah", () => MataKuliahController.Hapus(prodi)));
                        break;
                    case 3:
                        Menu.Jalankan("KELAS KULIAH - " + prodi.NamaProdi,
                            new ButirMenu("Tampilkan kelas", () => KelasKuliahController.TampilkanKelasProdi(prodi)),
                            new ButirMenu("Buka kelas baru", () => KelasKuliahController.Tambah(prodi)),
                            new ButirMenu("Ubah kelas", () => KelasKuliahController.Ubah(prodi)),
                            new ButirMenu("Hapus kelas", () => KelasKuliahController.Hapus(prodi)),
                            new ButirMenu("Lihat peserta kelas", () => KelasKuliahController.LihatPeserta(prodi)));
                        break;
                    case 4:
                        return false;
                    case 5:
                        return true;
                }
            }
        }

        // ===== Dosen: pilih dosen (NIDN) dulu, lalu hanya kelas yang diampunya =====

        private static bool PeranDosen()
        {
            Console.WriteLine();
            Console.WriteLine("-- Dosen: pilih dosen --");
            Dosen? terpilih = DosenController.Pilih();
            if (terpilih == null)
            {
                return false;
            }

            Dosen dosen = terpilih;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== DOSEN: " + dosen.NamaLengkap + " (" + dosen.Nidn + ") ===");
                SemesterController.TampilkanSemesterAktif();
                Console.WriteLine("1. Kelas yang saya ampu (semester aktif)");
                Console.WriteLine("2. Peserta kelas dan isi/perbaiki nilai");
                Console.WriteLine("3. Kembali (ganti peran)");
                Console.WriteLine("4. Keluar");

                switch (Masukan.BacaPilihanMenu(4))
                {
                    case 1:
                        KelasKuliahController.TampilkanKelasDosen(dosen);
                        break;
                    case 2:
                        NilaiController.IsiNilaiInteraktif(dosen);
                        break;
                    case 3:
                        return false;
                    case 4:
                        return true;
                }
            }
        }

        // ===== Mahasiswa: pilih mahasiswa (NIM) dulu, lalu KRS dan KHS miliknya =====

        private static bool PeranMahasiswa()
        {
            Console.WriteLine();
            Console.WriteLine("-- Mahasiswa: pilih mahasiswa --");
            Mahasiswa? terpilih = MahasiswaController.Pilih(DataStore.DaftarMahasiswa);
            if (terpilih == null)
            {
                return false;
            }

            Mahasiswa mahasiswa = terpilih;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== MAHASISWA: " + mahasiswa.NamaLengkap + " (" + mahasiswa.Nim + ") ===");
                SemesterController.TampilkanSemesterAktif();
                Console.WriteLine("1. Isi KRS");
                Console.WriteLine("2. Lihat KHS (hasil studi, IPS, IPK)");
                Console.WriteLine("3. Batalkan KRS (fitur tambahan)");
                Console.WriteLine("4. Kembali (ganti peran)");
                Console.WriteLine("5. Keluar");

                switch (Masukan.BacaPilihanMenu(5))
                {
                    case 1:
                        NilaiController.IsiKrs(mahasiswa);
                        break;
                    case 2:
                        NilaiController.TampilkanKhs(mahasiswa);
                        break;
                    case 3:
                        NilaiController.BatalkanKrsInteraktif(mahasiswa);
                        break;
                    case 4:
                        return false;
                    case 5:
                        return true;
                }
            }
        }
    }
}
