using System;
using System.Linq;
using SiakadConsole.Data;
using SiakadConsole.Helpers;
using SiakadConsole.Models;

namespace SiakadConsole.Controllers
{
    public static class ProdiController
    {
        public static void Tampilkan()
        {
            Console.WriteLine();
            if (DataStore.DaftarProdi.Count == 0)
            {
                Console.WriteLine("Data prodi belum tersedia.");
                return;
            }

            Tabel.Cetak(new[] { "No", "KodeProdi", "NamaProdi", "Alias" },
                DataStore.DaftarProdi
                    .Select((p, i) => new[] { (i + 1).ToString(), p.KodeProdi, p.NamaProdi, p.Alias })
                    .ToList());
        }

        // Menampilkan daftar, lalu meminta KodeProdi sampai ada yang cocok. "0" berarti batal (hasil null).
        public static Prodi? Pilih()
        {
            if (DataStore.DaftarProdi.Count == 0)
            {
                Console.WriteLine("Belum ada data prodi.");
                return null;
            }

            Tampilkan();
            while (true)
            {
                string kode = Masukan.BacaTeks("Pilih KodeProdi (0 = batal): ");
                if (kode == "0")
                {
                    return null;
                }

                Prodi? prodi = DataStore.CariProdi(kode);
                if (prodi != null)
                {
                    return prodi;
                }

                Console.WriteLine("Kesalahan: KodeProdi " + kode + " tidak ada di daftar.");
            }
        }

        // ===== Tambah =====

        public static void Tambah()
        {
            Console.WriteLine();
            Console.WriteLine("-- Tambah Prodi --");

            string kode;
            while (true)
            {
                kode = Masukan.BacaKodeProdi("KodeProdi (5 digit): ");
                if (DataStore.CariProdi(kode) == null)
                {
                    break;
                }

                Console.WriteLine("Kesalahan: KodeProdi " + kode + " sudah terdaftar.");
            }

            string nama = Masukan.BacaNamaProdi("NamaProdi (3-50 karakter): ");
            string alias = Masukan.BacaAliasProdi("Alias (2-10 karakter): ");
            TambahProdi(kode, nama, alias).Cetak();
        }

        public static Hasil TambahProdi(string kode, string nama, string alias)
        {
            if (DataStore.CariProdi(kode) != null)
            {
                return Hasil.Tolak("KodeProdi " + kode + " sudah terdaftar.");
            }

            DataStore.DaftarProdi.Add(new Prodi { KodeProdi = kode, NamaProdi = nama, Alias = alias });
            return Hasil.Ok("Prodi " + nama + " (" + kode + ") berhasil ditambahkan.");
        }

        // ===== Ubah =====

        public static void Ubah()
        {
            Console.WriteLine();
            Console.WriteLine("-- Ubah Prodi --");

            Prodi? prodi = Pilih();
            if (prodi == null)
            {
                return;
            }

            Console.WriteLine("Mengubah " + prodi.NamaProdi + ". KodeProdi tetap " + prodi.KodeProdi + ".");
            string nama = Masukan.BacaNamaProdi("NamaProdi baru (3-50 karakter): ");
            string alias = Masukan.BacaAliasProdi("Alias baru (2-10 karakter): ");
            UbahProdi(prodi.KodeProdi, nama, alias).Cetak();
        }

        // Hanya nama dan alias yang berubah; KodeProdi tetap.
        public static Hasil UbahProdi(string kode, string nama, string alias)
        {
            Prodi? prodi = DataStore.CariProdi(kode);
            if (prodi == null)
            {
                return Hasil.Tolak("Prodi dengan kode " + kode + " tidak ditemukan.");
            }

            prodi.NamaProdi = nama;
            prodi.Alias = alias;
            return Hasil.Ok("Prodi " + kode + " berhasil diubah menjadi " + nama + " (" + alias + ").");
        }

        // ===== Hapus =====

        // Alasan penghapusan ditolak (null jika boleh dihapus): prodi yang masih dipakai tidak boleh hilang.
        public static string? AlasanTidakBisaHapus(string kode)
        {
            if (DataStore.DaftarMahasiswa.Any(m => DataStore.Sama(m.KodeProdi, kode)))
            {
                return "Prodi tidak dapat dihapus karena masih digunakan oleh mahasiswa.";
            }

            if (DataStore.DaftarDosen.Any(d => DataStore.Sama(d.KodeProdi, kode)))
            {
                return "Prodi tidak dapat dihapus karena masih digunakan oleh dosen.";
            }

            if (DataStore.DaftarMataKuliah.Any(m => DataStore.Sama(m.KodeProdi, kode)))
            {
                return "Prodi tidak dapat dihapus karena masih digunakan oleh mata kuliah.";
            }

            return null;
        }

        public static void Hapus()
        {
            Console.WriteLine();
            Console.WriteLine("-- Hapus Prodi --");

            Prodi? prodi = Pilih();
            if (prodi == null)
            {
                return;
            }

            string? alasan = AlasanTidakBisaHapus(prodi.KodeProdi);
            if (alasan != null)
            {
                Hasil.Tolak(alasan).Cetak();
                return;
            }

            if (!Masukan.BacaYT("Yakin menghapus prodi " + prodi.NamaProdi + "? (Y/T): "))
            {
                Console.WriteLine("Penghapusan dibatalkan.");
                return;
            }

            HapusProdi(prodi.KodeProdi).Cetak();
        }

        public static Hasil HapusProdi(string kode)
        {
            Prodi? prodi = DataStore.CariProdi(kode);
            if (prodi == null)
            {
                return Hasil.Tolak("Prodi dengan kode " + kode + " tidak ditemukan.");
            }

            string? alasan = AlasanTidakBisaHapus(kode);
            if (alasan != null)
            {
                return Hasil.Tolak(alasan);
            }

            DataStore.DaftarProdi.Remove(prodi);
            return Hasil.Ok("Prodi " + prodi.NamaProdi + " (" + kode + ") berhasil dihapus.");
        }
    }
}
