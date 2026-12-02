using System;
using System.Collections.Generic;
using System.Linq;
using SiakadConsole.Data;
using SiakadConsole.Helpers;
using SiakadConsole.Models;

namespace SiakadConsole.Controllers
{
    public static class MataKuliahController
    {
        public static List<MataKuliah> DaftarPerProdi(string kodeProdi)
        {
            return DataStore.DaftarMataKuliah.Where(m => DataStore.Sama(m.KodeProdi, kodeProdi)).ToList();
        }

        // Menampilkan mata kuliah milik satu prodi.
        public static void TampilkanPerProdi(Prodi prodi)
        {
            Console.WriteLine();
            List<MataKuliah> daftar = DaftarPerProdi(prodi.KodeProdi);
            if (daftar.Count == 0)
            {
                Console.WriteLine("Prodi " + prodi.NamaProdi + " belum memiliki mata kuliah.");
                return;
            }

            Tabel.Cetak(new[] { "No", "KodeMataKuliah", "NamaMataKuliah", "SKS" },
                daftar
                    .Select((m, i) => new[] { (i + 1).ToString(), m.KodeMataKuliah, m.NamaMataKuliah, Format.Sks(m.Sks) })
                    .ToList());
        }

        // Memilih satu mata kuliah dari prodi tersebut. "0" berarti batal (hasil null).
        public static MataKuliah? Pilih(Prodi prodi)
        {
            List<MataKuliah> daftar = DaftarPerProdi(prodi.KodeProdi);
            if (daftar.Count == 0)
            {
                Console.WriteLine("Prodi " + prodi.NamaProdi + " belum memiliki mata kuliah.");
                return null;
            }

            TampilkanPerProdi(prodi);
            while (true)
            {
                string kode = Masukan.BacaTeks("Pilih KodeMataKuliah (0 = batal): ");
                if (kode == "0")
                {
                    return null;
                }

                MataKuliah? mk = daftar.FirstOrDefault(m => DataStore.Sama(m.KodeMataKuliah, kode));
                if (mk != null)
                {
                    return mk;
                }

                Console.WriteLine("Kesalahan: KodeMataKuliah " + kode + " tidak ada di prodi " + prodi.NamaProdi + ".");
            }
        }

        // ===== Tambah =====

        public static void Tambah(Prodi prodi)
        {
            Console.WriteLine();
            Console.WriteLine("-- Tambah Mata Kuliah (" + prodi.NamaProdi + ") --");

            string kode;
            while (true)
            {
                kode = Masukan.BacaKodeMataKuliah("KodeMataKuliah (5-10 huruf/angka): ");
                if (DataStore.CariMataKuliah(kode) == null)
                {
                    break;
                }

                Console.WriteLine("Kesalahan: KodeMataKuliah " + kode + " sudah terdaftar.");
            }

            string nama = Masukan.BacaNamaMataKuliah("NamaMataKuliah (5-50 karakter): ");
            decimal sks = Masukan.BacaSks("SKS (boleh pecahan, contoh 2,5): ");
            TambahMataKuliah(kode, nama, sks, prodi.KodeProdi).Cetak();
        }

        public static Hasil TambahMataKuliah(string kode, string nama, decimal sks, string kodeProdi)
        {
            if (DataStore.CariMataKuliah(kode) != null)
            {
                return Hasil.Tolak("KodeMataKuliah " + kode + " sudah terdaftar.");
            }

            if (DataStore.CariProdi(kodeProdi) == null)
            {
                return Hasil.Tolak("Prodi " + kodeProdi + " belum terdaftar.");
            }

            DataStore.DaftarMataKuliah.Add(new MataKuliah
            {
                KodeMataKuliah = kode,
                NamaMataKuliah = nama,
                Sks = sks,
                KodeProdi = kodeProdi
            });
            return Hasil.Ok("Mata kuliah " + kode + " " + nama + " (" + Format.Sks(sks) + " SKS) berhasil ditambahkan.");
        }

        // ===== Ubah =====

        public static void Ubah(Prodi prodi)
        {
            Console.WriteLine();
            Console.WriteLine("-- Ubah Mata Kuliah (" + prodi.NamaProdi + ") --");

            MataKuliah? mk = Pilih(prodi);
            if (mk == null)
            {
                return;
            }

            Console.WriteLine("Mengubah " + mk.NamaMataKuliah + ". Kode dan prodi tetap.");
            string nama = Masukan.BacaNamaMataKuliah("NamaMataKuliah baru (5-50 karakter): ");
            decimal sks = Masukan.BacaSks("SKS baru (boleh pecahan): ");
            UbahMataKuliah(mk.KodeMataKuliah, nama, sks).Cetak();
        }

        // Kode dan KodeProdi tetap, karena KodeProdi dipakai untuk menentukan prodi pemilik kelas.
        public static Hasil UbahMataKuliah(string kode, string nama, decimal sks)
        {
            MataKuliah? mk = DataStore.CariMataKuliah(kode);
            if (mk == null)
            {
                return Hasil.Tolak("Mata kuliah " + kode + " tidak ditemukan.");
            }

            mk.NamaMataKuliah = nama;
            mk.Sks = sks;
            return Hasil.Ok("Mata kuliah " + kode + " berhasil diubah. Catatan KRS lama tetap memakai nama dan SKS saat KRS diambil.");
        }

        // ===== Hapus =====

        public static string? AlasanTidakBisaHapus(string kode)
        {
            if (DataStore.DaftarKelas.Any(k => DataStore.Sama(k.KodeMataKuliah, kode)))
            {
                return "Mata kuliah tidak dapat dihapus karena masih dipakai oleh kelas kuliah.";
            }

            return null;
        }

        public static void Hapus(Prodi prodi)
        {
            Console.WriteLine();
            Console.WriteLine("-- Hapus Mata Kuliah (" + prodi.NamaProdi + ") --");

            MataKuliah? mk = Pilih(prodi);
            if (mk == null)
            {
                return;
            }

            string? alasan = AlasanTidakBisaHapus(mk.KodeMataKuliah);
            if (alasan != null)
            {
                Hasil.Tolak(alasan).Cetak();
                return;
            }

            if (!Masukan.BacaYT("Yakin menghapus " + mk.NamaMataKuliah + "? (Y/T): "))
            {
                Console.WriteLine("Penghapusan dibatalkan.");
                return;
            }

            HapusMataKuliah(mk.KodeMataKuliah).Cetak();
        }

        public static Hasil HapusMataKuliah(string kode)
        {
            MataKuliah? mk = DataStore.CariMataKuliah(kode);
            if (mk == null)
            {
                return Hasil.Tolak("Mata kuliah " + kode + " tidak ditemukan.");
            }

            string? alasan = AlasanTidakBisaHapus(kode);
            if (alasan != null)
            {
                return Hasil.Tolak(alasan);
            }

            DataStore.DaftarMataKuliah.Remove(mk);
            return Hasil.Ok("Mata kuliah " + mk.NamaMataKuliah + " (" + kode + ") berhasil dihapus.");
        }
    }
}
