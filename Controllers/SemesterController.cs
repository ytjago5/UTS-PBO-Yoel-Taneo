using System;
using System.Linq;
using SiakadConsole.Data;
using SiakadConsole.Helpers;
using SiakadConsole.Models;

namespace SiakadConsole.Controllers
{
    public static class SemesterController
    {
        public static void Tampilkan()
        {
            Console.WriteLine();
            if (DataStore.DaftarSemester.Count == 0)
            {
                Console.WriteLine("Data semester belum tersedia.");
                return;
            }

            Tabel.Cetak(new[] { "No", "IdSemester", "NamaSemester", "Status" },
                DataStore.DaftarSemester
                    .Select((s, i) => new[]
                    {
                        (i + 1).ToString(),
                        s.IdSemester,
                        s.NamaSemester,
                        DataStore.Sama(s.IdSemester, DataStore.IdSemesterAktif) ? "AKTIF" : ""
                    })
                    .ToList());
        }

        // Dipanggil saat pengguna membuka kelas atau mengisi KRS.
        public static void TampilkanSemesterAktif()
        {
            Semester? aktif = DataStore.SemesterAktif();
            if (aktif == null)
            {
                Console.WriteLine("Semester aktif: (belum ditetapkan)");
                return;
            }

            Console.WriteLine("Semester aktif: " + aktif.NamaSemester + " (" + aktif.IdSemester + ")");
        }

        public static Semester? Pilih()
        {
            if (DataStore.DaftarSemester.Count == 0)
            {
                Console.WriteLine("Belum ada data semester.");
                return null;
            }

            Tampilkan();
            while (true)
            {
                string id = Masukan.BacaTeks("Pilih IdSemester (0 = batal): ");
                if (id == "0")
                {
                    return null;
                }

                Semester? semester = DataStore.CariSemester(id);
                if (semester != null)
                {
                    return semester;
                }

                Console.WriteLine("Kesalahan: IdSemester " + id + " tidak ada di daftar.");
            }
        }

        // ===== Tambah =====

        public static void Tambah()
        {
            Console.WriteLine();
            Console.WriteLine("-- Tambah Semester --");

            string id;
            while (true)
            {
                id = Masukan.BacaIdSemester("IdSemester (3-10 huruf/angka, contoh 20261): ");
                if (DataStore.CariSemester(id) == null)
                {
                    break;
                }

                Console.WriteLine("Kesalahan: IdSemester " + id + " sudah terdaftar.");
            }

            string nama = Masukan.BacaNamaSemester("NamaSemester (contoh Ganjil 2026/2027): ");
            TambahSemester(id, nama).Cetak();
        }

        public static Hasil TambahSemester(string id, string nama)
        {
            if (DataStore.CariSemester(id) != null)
            {
                return Hasil.Tolak("IdSemester " + id + " sudah terdaftar.");
            }

            DataStore.DaftarSemester.Add(new Semester { IdSemester = id, NamaSemester = nama });
            return Hasil.Ok("Semester " + nama + " (" + id + ") berhasil ditambahkan.");
        }

        // ===== Ubah =====

        public static void Ubah()
        {
            Console.WriteLine();
            Console.WriteLine("-- Ubah Semester --");

            Semester? semester = Pilih();
            if (semester == null)
            {
                return;
            }

            Console.WriteLine("Mengubah " + semester.NamaSemester + ". IdSemester tetap " + semester.IdSemester + ".");
            string nama = Masukan.BacaNamaSemester("NamaSemester baru: ");
            UbahSemester(semester.IdSemester, nama).Cetak();
        }

        public static Hasil UbahSemester(string id, string nama)
        {
            Semester? semester = DataStore.CariSemester(id);
            if (semester == null)
            {
                return Hasil.Tolak("Semester " + id + " tidak ditemukan.");
            }

            semester.NamaSemester = nama;
            return Hasil.Ok("Semester " + id + " berhasil diubah menjadi " + nama + ".");
        }

        // ===== Semester aktif =====

        public static void TetapkanAktif()
        {
            Console.WriteLine();
            Console.WriteLine("-- Tetapkan Semester Aktif --");
            TampilkanSemesterAktif();

            Semester? semester = Pilih();
            if (semester == null)
            {
                return;
            }

            DataStore.IdSemesterAktif = semester.IdSemester;
            Hasil.Ok("Semester aktif sekarang " + semester.NamaSemester + " (" + semester.IdSemester + ").").Cetak();
        }

        // ===== Hapus =====

        public static string? AlasanTidakBisaHapus(string id)
        {
            if (DataStore.Sama(id, DataStore.IdSemesterAktif))
            {
                return "Semester tidak dapat dihapus karena sedang menjadi semester aktif.";
            }

            if (DataStore.DaftarKelas.Any(k => DataStore.Sama(k.IdSemester, id)))
            {
                return "Semester tidak dapat dihapus karena masih dipakai oleh kelas kuliah.";
            }

            return null;
        }

        public static void Hapus()
        {
            Console.WriteLine();
            Console.WriteLine("-- Hapus Semester --");

            Semester? semester = Pilih();
            if (semester == null)
            {
                return;
            }

            string? alasan = AlasanTidakBisaHapus(semester.IdSemester);
            if (alasan != null)
            {
                Hasil.Tolak(alasan).Cetak();
                return;
            }

            if (!Masukan.BacaYT("Yakin menghapus semester " + semester.NamaSemester + "? (Y/T): "))
            {
                Console.WriteLine("Penghapusan dibatalkan.");
                return;
            }

            HapusSemester(semester.IdSemester).Cetak();
        }

        public static Hasil HapusSemester(string id)
        {
            Semester? semester = DataStore.CariSemester(id);
            if (semester == null)
            {
                return Hasil.Tolak("Semester " + id + " tidak ditemukan.");
            }

            string? alasan = AlasanTidakBisaHapus(id);
            if (alasan != null)
            {
                return Hasil.Tolak(alasan);
            }

            DataStore.DaftarSemester.Remove(semester);
            return Hasil.Ok("Semester " + semester.NamaSemester + " (" + id + ") berhasil dihapus.");
        }
    }
}
