using System;
using System.Collections.Generic;
using System.Linq;
using SiakadConsole.Data;
using SiakadConsole.Helpers;
using SiakadConsole.Models;

namespace SiakadConsole.Controllers
{
    public static class MahasiswaController
    {
        // ===== Tampilan =====

        public static void TampilkanTabel(IEnumerable<Mahasiswa> sumber)
        {
            List<Mahasiswa> daftar = sumber.ToList();
            Console.WriteLine();
            if (daftar.Count == 0)
            {
                Console.WriteLine("Data mahasiswa belum tersedia.");
                return;
            }

            Tabel.Cetak(new[] { "No", "NIM", "NamaLengkap", "Angkatan", "Prodi", "DosenPembimbing" },
                daftar
                    .Select((m, i) => new[]
                    {
                        (i + 1).ToString(),
                        m.Nim,
                        m.NamaLengkap,
                        m.Angkatan.ToString(),
                        DataStore.NamaProdi(m.KodeProdi),
                        DataStore.NamaDosen(m.NidnDosenPembimbing)
                    })
                    .ToList());
            Console.WriteLine("Total: " + daftar.Count + " mahasiswa.");
        }

        public static void TampilkanSemua()
        {
            TampilkanTabel(DataStore.DaftarMahasiswa);
        }

        // Filter per prodi: pengguna memilih prodi dari daftar.
        public static void TampilkanFilterProdi()
        {
            Console.WriteLine();
            Console.WriteLine("-- Mahasiswa per Prodi --");
            Prodi? prodi = ProdiController.Pilih();
            if (prodi == null)
            {
                return;
            }

            Console.WriteLine("Prodi: " + prodi.NamaProdi);
            TampilkanPerProdi(prodi);
        }

        // Dipakai Admin Prodi: hanya mahasiswa pada prodi yang dipilih.
        public static void TampilkanPerProdi(Prodi prodi)
        {
            TampilkanTabel(DataStore.DaftarMahasiswa.Where(m => DataStore.Sama(m.KodeProdi, prodi.KodeProdi)));
        }

        // Filter per angkatan: dua digit awal NIM menentukan tahun masuk.
        public static void TampilkanFilterAngkatan()
        {
            Console.WriteLine();
            Console.WriteLine("-- Mahasiswa per Angkatan --");
            int angkatan = Masukan.BacaAngkatan("Angkatan (4 digit, contoh 2026): ");
            Console.WriteLine("Angkatan: " + angkatan);
            TampilkanTabel(DataStore.DaftarMahasiswa.Where(m => m.Angkatan == angkatan));
        }

        // Memilih satu mahasiswa dari daftar yang diberikan (NIM harus ada di daftar itu). "0" berarti batal.
        public static Mahasiswa? Pilih(IEnumerable<Mahasiswa> sumber)
        {
            List<Mahasiswa> daftar = sumber.ToList();
            if (daftar.Count == 0)
            {
                Console.WriteLine("Belum ada data mahasiswa.");
                return null;
            }

            TampilkanTabel(daftar);
            while (true)
            {
                string nim = Masukan.BacaTeks("Pilih NIM (0 = batal): ");
                if (nim == "0")
                {
                    return null;
                }

                Mahasiswa? mahasiswa = daftar.FirstOrDefault(m => DataStore.Sama(m.Nim, nim));
                if (mahasiswa != null)
                {
                    return mahasiswa;
                }

                Console.WriteLine("Kesalahan: NIM " + nim + " tidak ada di daftar.");
            }
        }

        // ===== Tambah =====

        public static void Tambah()
        {
            Console.WriteLine();
            Console.WriteLine("-- Tambah Mahasiswa --");

            if (DataStore.DaftarProdi.Count == 0 || DataStore.DaftarDosen.Count == 0)
            {
                Hasil.Tolak("Prodi dan dosen pembimbing harus sudah terdaftar lebih dulu.").Cetak();
                return;
            }

            string nim;
            while (true)
            {
                nim = Masukan.BacaNim("NIM (8-12 digit, dua digit awal = angkatan): ");
                if (DataStore.CariMahasiswa(nim) == null)
                {
                    break;
                }

                Console.WriteLine("Kesalahan: NIM " + nim + " sudah terdaftar.");
            }

            string nama = Masukan.BacaNamaLengkap("NamaLengkap (minimal 5 karakter): ", "NamaLengkap");

            Console.WriteLine("Pilih prodi mahasiswa:");
            Prodi? prodi = ProdiController.Pilih();
            if (prodi == null)
            {
                Console.WriteLine("Penambahan mahasiswa dibatalkan.");
                return;
            }

            Console.WriteLine("Pilih dosen pembimbing:");
            Dosen? pembimbing = DosenController.Pilih();
            if (pembimbing == null)
            {
                Console.WriteLine("Penambahan mahasiswa dibatalkan.");
                return;
            }

            TambahMahasiswa(nim, nama, prodi.KodeProdi, pembimbing.Nidn).Cetak();
        }

        public static Hasil TambahMahasiswa(string nim, string nama, string kodeProdi, string nidnPembimbing)
        {
            if (DataStore.CariMahasiswa(nim) != null)
            {
                return Hasil.Tolak("NIM " + nim + " sudah terdaftar.");
            }

            if (DataStore.CariProdi(kodeProdi) == null)
            {
                return Hasil.Tolak("Prodi " + kodeProdi + " belum terdaftar.");
            }

            if (DataStore.CariDosen(nidnPembimbing) == null)
            {
                return Hasil.Tolak("Dosen pembimbing " + nidnPembimbing + " belum terdaftar.");
            }

            DataStore.DaftarMahasiswa.Add(new Mahasiswa
            {
                Nim = nim,
                NamaLengkap = nama,
                KodeProdi = kodeProdi,
                NidnDosenPembimbing = nidnPembimbing
            });
            return Hasil.Ok("Mahasiswa " + nama + " (" + nim + ") berhasil ditambahkan.");
        }

        // ===== Ubah =====

        public static void Ubah()
        {
            Console.WriteLine();
            Console.WriteLine("-- Ubah Mahasiswa --");

            Mahasiswa? mahasiswa = Pilih(DataStore.DaftarMahasiswa);
            if (mahasiswa == null)
            {
                return;
            }

            Console.WriteLine("Mengubah " + mahasiswa.NamaLengkap + ". NIM tetap " + mahasiswa.Nim + ".");
            string nama = Masukan.BacaNamaLengkap("NamaLengkap baru (minimal 5 karakter): ", "NamaLengkap");

            string kodeProdi = mahasiswa.KodeProdi;
            if (MemilikiKrs(mahasiswa.Nim))
            {
                Console.WriteLine("Prodi dikunci karena mahasiswa sudah memiliki catatan KRS.");
            }
            else
            {
                Console.WriteLine("Pilih prodi (ketik 0 untuk tetap di prodi lama):");
                Prodi? prodi = ProdiController.Pilih();
                if (prodi != null)
                {
                    kodeProdi = prodi.KodeProdi;
                }
            }

            Console.WriteLine("Pilih dosen pembimbing (ketik 0 untuk tetap):");
            Dosen? pembimbing = DosenController.Pilih();
            string nidnPembimbing = pembimbing == null ? mahasiswa.NidnDosenPembimbing : pembimbing.Nidn;

            UbahMahasiswa(mahasiswa.Nim, nama, kodeProdi, nidnPembimbing).Cetak();
        }

        public static Hasil UbahMahasiswa(string nim, string nama, string kodeProdi, string nidnPembimbing)
        {
            Mahasiswa? mahasiswa = DataStore.CariMahasiswa(nim);
            if (mahasiswa == null)
            {
                return Hasil.Tolak("Mahasiswa dengan NIM " + nim + " tidak ditemukan.");
            }

            if (DataStore.CariProdi(kodeProdi) == null)
            {
                return Hasil.Tolak("Prodi " + kodeProdi + " belum terdaftar.");
            }

            if (DataStore.CariDosen(nidnPembimbing) == null)
            {
                return Hasil.Tolak("Dosen pembimbing " + nidnPembimbing + " belum terdaftar.");
            }

            // Prodi tidak boleh pindah jika sudah ada KRS, karena KRS diperiksa terhadap prodi mahasiswa.
            if (!DataStore.Sama(mahasiswa.KodeProdi, kodeProdi) && MemilikiKrs(nim))
            {
                return Hasil.Tolak("Prodi tidak dapat diubah karena mahasiswa sudah memiliki catatan KRS.");
            }

            mahasiswa.NamaLengkap = nama;
            mahasiswa.KodeProdi = kodeProdi;
            mahasiswa.NidnDosenPembimbing = nidnPembimbing;
            return Hasil.Ok("Mahasiswa " + nim + " berhasil diubah.");
        }

        // ===== Hapus =====

        // Catatan KRS (termasuk yang nilainya masih kosong) menghalangi penghapusan.
        public static bool MemilikiKrs(string nim)
        {
            return DataStore.DaftarNilai.Any(n => DataStore.Sama(n.Nim, nim));
        }

        public static string? AlasanTidakBisaHapus(string nim)
        {
            if (MemilikiKrs(nim))
            {
                return "Mahasiswa tidak dapat dihapus karena memiliki catatan KRS (termasuk yang nilainya masih kosong).";
            }

            return null;
        }

        public static void Hapus()
        {
            Console.WriteLine();
            Console.WriteLine("-- Hapus Mahasiswa --");

            Mahasiswa? mahasiswa = Pilih(DataStore.DaftarMahasiswa);
            if (mahasiswa == null)
            {
                return;
            }

            string? alasan = AlasanTidakBisaHapus(mahasiswa.Nim);
            if (alasan != null)
            {
                Hasil.Tolak(alasan).Cetak();
                return;
            }

            if (!Masukan.BacaYT("Yakin menghapus mahasiswa " + mahasiswa.NamaLengkap + "? (Y/T): "))
            {
                Console.WriteLine("Penghapusan dibatalkan.");
                return;
            }

            HapusMahasiswa(mahasiswa.Nim).Cetak();
        }

        public static Hasil HapusMahasiswa(string nim)
        {
            Mahasiswa? mahasiswa = DataStore.CariMahasiswa(nim);
            if (mahasiswa == null)
            {
                return Hasil.Tolak("Mahasiswa dengan NIM " + nim + " tidak ditemukan.");
            }

            string? alasan = AlasanTidakBisaHapus(nim);
            if (alasan != null)
            {
                return Hasil.Tolak(alasan);
            }

            DataStore.DaftarMahasiswa.Remove(mahasiswa);
            return Hasil.Ok("Mahasiswa " + mahasiswa.NamaLengkap + " (" + nim + ") berhasil dihapus.");
        }
    }
}
