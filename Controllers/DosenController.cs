using System;
using System.Linq;
using SiakadConsole.Data;
using SiakadConsole.Helpers;
using SiakadConsole.Models;

namespace SiakadConsole.Controllers
{
    public static class DosenController
    {
        public static void Tampilkan()
        {
            Console.WriteLine();
            if (DataStore.DaftarDosen.Count == 0)
            {
                Console.WriteLine("Data dosen belum tersedia.");
                return;
            }

            Tabel.Cetak(new[] { "No", "NIDN", "NamaLengkap", "JK", "TanggalLahir", "Prodi" },
                DataStore.DaftarDosen
                    .Select((d, i) => new[]
                    {
                        (i + 1).ToString(),
                        d.Nidn,
                        d.NamaLengkap,
                        d.JenisKelamin,
                        Format.Tanggal(d.TanggalLahir),
                        DataStore.NamaProdi(d.KodeProdi)
                    })
                    .ToList());
        }

        // Menampilkan daftar, lalu meminta NIDN sampai ada yang cocok. "0" berarti batal (hasil null).
        public static Dosen? Pilih()
        {
            if (DataStore.DaftarDosen.Count == 0)
            {
                Console.WriteLine("Belum ada data dosen.");
                return null;
            }

            Tampilkan();
            while (true)
            {
                string nidn = Masukan.BacaTeks("Pilih NIDN (0 = batal): ");
                if (nidn == "0")
                {
                    return null;
                }

                Dosen? dosen = DataStore.CariDosen(nidn);
                if (dosen != null)
                {
                    return dosen;
                }

                Console.WriteLine("Kesalahan: NIDN " + nidn + " tidak ada di daftar.");
            }
        }

        // ===== Tambah =====

        public static void Tambah()
        {
            Console.WriteLine();
            Console.WriteLine("-- Tambah Dosen --");

            if (DataStore.DaftarProdi.Count == 0)
            {
                Hasil.Tolak("Belum ada data prodi. Tambahkan prodi lebih dulu.").Cetak();
                return;
            }

            string nidn;
            while (true)
            {
                nidn = Masukan.BacaNidn("NIDN (10 digit): ");
                if (DataStore.CariDosen(nidn) == null)
                {
                    break;
                }

                Console.WriteLine("Kesalahan: NIDN " + nidn + " sudah terdaftar.");
            }

            string nama = Masukan.BacaNamaLengkap("NamaLengkap (minimal 5 karakter): ", "NamaLengkap");
            string jenisKelamin = Masukan.BacaJenisKelamin("JenisKelamin (L/P): ");
            DateTime tanggalLahir = Masukan.BacaTanggalLahir("TanggalLahir (dd-MM-yyyy): ");

            Console.WriteLine("Pilih prodi tempat dosen bertugas:");
            Prodi? prodi = ProdiController.Pilih();
            if (prodi == null)
            {
                Console.WriteLine("Penambahan dosen dibatalkan.");
                return;
            }

            TambahDosen(nidn, nama, jenisKelamin, tanggalLahir, prodi.KodeProdi).Cetak();
        }

        public static Hasil TambahDosen(string nidn, string nama, string jenisKelamin, DateTime tanggalLahir, string kodeProdi)
        {
            if (DataStore.CariDosen(nidn) != null)
            {
                return Hasil.Tolak("NIDN " + nidn + " sudah terdaftar.");
            }

            if (DataStore.CariProdi(kodeProdi) == null)
            {
                return Hasil.Tolak("Prodi " + kodeProdi + " belum terdaftar.");
            }

            DataStore.DaftarDosen.Add(new Dosen
            {
                Nidn = nidn,
                NamaLengkap = nama,
                JenisKelamin = jenisKelamin,
                TanggalLahir = tanggalLahir,
                KodeProdi = kodeProdi
            });
            return Hasil.Ok("Dosen " + nama + " (" + nidn + ") berhasil ditambahkan.");
        }

        // ===== Ubah =====

        public static void Ubah()
        {
            Console.WriteLine();
            Console.WriteLine("-- Ubah Dosen --");

            Dosen? dosen = Pilih();
            if (dosen == null)
            {
                return;
            }

            Console.WriteLine("Mengubah " + dosen.NamaLengkap + ". NIDN tetap " + dosen.Nidn + ".");
            string nama = Masukan.BacaNamaLengkap("NamaLengkap baru (minimal 5 karakter): ", "NamaLengkap");
            string jenisKelamin = Masukan.BacaJenisKelamin("JenisKelamin (L/P): ");
            DateTime tanggalLahir = Masukan.BacaTanggalLahir("TanggalLahir (dd-MM-yyyy): ");

            Console.WriteLine("Pilih prodi dosen (ketik 0 untuk tetap di prodi lama):");
            Prodi? prodi = ProdiController.Pilih();
            string kodeProdi = prodi == null ? dosen.KodeProdi : prodi.KodeProdi;

            UbahDosen(dosen.Nidn, nama, jenisKelamin, tanggalLahir, kodeProdi).Cetak();
        }

        public static Hasil UbahDosen(string nidn, string nama, string jenisKelamin, DateTime tanggalLahir, string kodeProdi)
        {
            Dosen? dosen = DataStore.CariDosen(nidn);
            if (dosen == null)
            {
                return Hasil.Tolak("Dosen dengan NIDN " + nidn + " tidak ditemukan.");
            }

            if (DataStore.CariProdi(kodeProdi) == null)
            {
                return Hasil.Tolak("Prodi " + kodeProdi + " belum terdaftar.");
            }

            dosen.NamaLengkap = nama;
            dosen.JenisKelamin = jenisKelamin;
            dosen.TanggalLahir = tanggalLahir;
            dosen.KodeProdi = kodeProdi;
            return Hasil.Ok("Dosen " + nidn + " berhasil diubah.");
        }

        // ===== Hapus =====

        public static string? AlasanTidakBisaHapus(string nidn)
        {
            if (DataStore.DaftarKelas.Any(k => DataStore.Sama(k.NidnDosenPengajar, nidn)))
            {
                return "Dosen tidak dapat dihapus karena masih menjadi pengajar kelas kuliah.";
            }

            if (DataStore.DaftarMahasiswa.Any(m => DataStore.Sama(m.NidnDosenPembimbing, nidn)))
            {
                return "Dosen tidak dapat dihapus karena masih menjadi dosen pembimbing mahasiswa.";
            }

            return null;
        }

        public static void Hapus()
        {
            Console.WriteLine();
            Console.WriteLine("-- Hapus Dosen --");

            Dosen? dosen = Pilih();
            if (dosen == null)
            {
                return;
            }

            string? alasan = AlasanTidakBisaHapus(dosen.Nidn);
            if (alasan != null)
            {
                Hasil.Tolak(alasan).Cetak();
                return;
            }

            if (!Masukan.BacaYT("Yakin menghapus dosen " + dosen.NamaLengkap + "? (Y/T): "))
            {
                Console.WriteLine("Penghapusan dibatalkan.");
                return;
            }

            HapusDosen(dosen.Nidn).Cetak();
        }

        public static Hasil HapusDosen(string nidn)
        {
            Dosen? dosen = DataStore.CariDosen(nidn);
            if (dosen == null)
            {
                return Hasil.Tolak("Dosen dengan NIDN " + nidn + " tidak ditemukan.");
            }

            string? alasan = AlasanTidakBisaHapus(nidn);
            if (alasan != null)
            {
                return Hasil.Tolak(alasan);
            }

            DataStore.DaftarDosen.Remove(dosen);
            return Hasil.Ok("Dosen " + dosen.NamaLengkap + " (" + nidn + ") berhasil dihapus.");
        }
    }
}
