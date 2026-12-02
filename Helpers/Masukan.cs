using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SiakadConsole.Helpers
{
    // Semua pembacaan masukan dan aturan validasi format ada di sini.
    // Setiap method Baca... mengulang pertanyaan sampai masukan valid, tanpa menghentikan program.
    public static class Masukan
    {
        // ===== Dasar =====

        // Membaca satu baris, memotong spasi di awal dan akhir, menolak isian kosong,
        // lalu menjalankan pemeriksaan. periksa mengembalikan null jika valid,
        // atau teks pesan kesalahan jika tidak valid.
        public static string BacaTeks(string prompt, Func<string, string?>? periksa = null)
        {
            while (true)
            {
                Console.Write(prompt);
                string? baris = Console.ReadLine();
                if (baris == null)
                {
                    throw new EndOfStreamException("Masukan berakhir.");
                }

                string nilai = baris.Trim();
                if (nilai.Length == 0)
                {
                    Console.WriteLine("Kesalahan: isian tidak boleh kosong.");
                    continue;
                }

                string? pesan = periksa == null ? null : periksa(nilai);
                if (pesan == null)
                {
                    return nilai;
                }

                Console.WriteLine("Kesalahan: " + pesan);
            }
        }

        public static int BacaPilihanMenu(int maksimum)
        {
            while (true)
            {
                string nilai = BacaTeks("Pilih menu: ");
                if (int.TryParse(nilai, NumberStyles.None, CultureInfo.InvariantCulture, out int pilihan)
                    && pilihan >= 1 && pilihan <= maksimum)
                {
                    return pilihan;
                }

                Console.WriteLine("Kesalahan: pilihan menu tidak tersedia. Masukkan angka 1 sampai " + maksimum + ".");
            }
        }

        // Konfirmasi Y/T. Mengembalikan true jika Y.
        public static bool BacaYT(string prompt)
        {
            while (true)
            {
                string nilai = BacaTeks(prompt);
                if (nilai.Equals("Y", StringComparison.OrdinalIgnoreCase)) return true;
                if (nilai.Equals("T", StringComparison.OrdinalIgnoreCase)) return false;
                Console.WriteLine("Kesalahan: masukkan Y untuk ya atau T untuk tidak.");
            }
        }

        // Angka desimal: koma atau titik diterima (72,5 atau 72.5). Rentang nilai diperiksa oleh pemanggil.
        public static bool TryDesimal(string teks, out decimal hasil)
        {
            return decimal.TryParse(teks.Replace(',', '.'),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out hasil);
        }

        public static decimal BacaDesimal(string prompt)
        {
            while (true)
            {
                string nilai = BacaTeks(prompt);
                if (TryDesimal(nilai, out decimal hasil))
                {
                    return hasil;
                }

                Console.WriteLine("Kesalahan: masukkan angka (boleh desimal, contoh 85 atau 72,5).");
            }
        }

        // ===== Prodi =====

        // KodeProdi: tepat 5 digit angka.
        public static string BacaKodeProdi(string prompt)
        {
            return BacaTeks(prompt, n =>
            {
                if (n.Length != 5) return "KodeProdi harus tepat 5 digit (sekarang " + n.Length + ").";
                if (!n.All(char.IsDigit)) return "KodeProdi hanya boleh berisi angka.";
                return null;
            });
        }

        public static string BacaNamaProdi(string prompt)
        {
            return BacaTeks(prompt, n => PeriksaNama(n, 3, 50, "NamaProdi"));
        }

        public static string BacaAliasProdi(string prompt)
        {
            return BacaTeks(prompt, n => PeriksaNama(n, 2, 10, "Alias"));
        }

        // ===== Semester =====

        public static string BacaIdSemester(string prompt)
        {
            return BacaTeks(prompt, n => PeriksaKode(n, 3, 10, "IdSemester"));
        }

        // Nama semester: boleh berisi garis miring dan kurung, mis. "Ganjil 2026/2027".
        public static string BacaNamaSemester(string prompt)
        {
            return BacaTeks(prompt, n =>
            {
                if (n.Length < 5 || n.Length > 50)
                    return "NamaSemester harus 5-50 karakter (sekarang " + n.Length + ").";
                if (!n.All(c => char.IsLetterOrDigit(c) || c == ' ' || c == '/' || c == '-' || c == '(' || c == ')'))
                    return "NamaSemester hanya boleh berisi huruf, angka, spasi, garis miring, tanda hubung, dan kurung.";
                return null;
            });
        }

        // ===== Mata kuliah =====

        public static string BacaKodeMataKuliah(string prompt)
        {
            return BacaTeks(prompt, n => PeriksaKode(n, 5, 10, "KodeMataKuliah"));
        }

        public static string BacaNamaMataKuliah(string prompt)
        {
            return BacaTeks(prompt, n => PeriksaNama(n, 5, 50, "NamaMataKuliah"));
        }

        // SKS: 0,5 sampai 8, boleh pecahan.
        public static decimal BacaSks(string prompt)
        {
            while (true)
            {
                decimal sks = BacaDesimal(prompt);
                if (sks >= 0.5m && sks <= 8m)
                {
                    return sks;
                }

                Console.WriteLine("Kesalahan: SKS harus antara 0,5 dan 8 (boleh pecahan, contoh 2,5).");
            }
        }

        // ===== Dosen =====

        // NIDN: tepat 10 digit angka.
        public static string BacaNidn(string prompt)
        {
            return BacaTeks(prompt, n =>
            {
                if (n.Length != 10) return "Nidn harus tepat 10 digit (sekarang " + n.Length + ").";
                if (!n.All(char.IsDigit)) return "Nidn hanya boleh berisi angka.";
                return null;
            });
        }

        // Nama lengkap (dosen atau mahasiswa): 5-50 karakter. Titik, koma, tanda hubung, dan apostrof diizinkan untuk gelar.
        public static string BacaNamaLengkap(string prompt, string namaField)
        {
            return BacaTeks(prompt, n =>
            {
                if (n.Length < 5 || n.Length > 50)
                    return namaField + " harus 5-50 karakter (sekarang " + n.Length + ").";
                if (!n.All(c => char.IsLetter(c) || c == ' ' || c == '.' || c == ',' || c == '-' || c == '\''))
                    return namaField + " hanya boleh berisi huruf, spasi, titik, koma, tanda hubung, dan apostrof.";
                return null;
            });
        }

        public static string BacaJenisKelamin(string prompt)
        {
            while (true)
            {
                string nilai = BacaTeks(prompt);
                if (nilai.Equals("L", StringComparison.OrdinalIgnoreCase)) return "L";
                if (nilai.Equals("P", StringComparison.OrdinalIgnoreCase)) return "P";
                Console.WriteLine("Kesalahan: JenisKelamin hanya boleh L (laki-laki) atau P (perempuan).");
            }
        }

        // Tanggal lahir: format dd-MM-yyyy, tidak boleh di masa depan.
        public static DateTime BacaTanggalLahir(string prompt)
        {
            while (true)
            {
                string nilai = BacaTeks(prompt);
                if (!DateTime.TryParseExact(nilai, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime tanggal))
                {
                    Console.WriteLine("Kesalahan: format tanggal harus dd-MM-yyyy, contoh 25-12-1985.");
                    continue;
                }

                if (tanggal.Year < 1900 || tanggal > DateTime.Today)
                {
                    Console.WriteLine("Kesalahan: tanggal lahir tidak masuk akal (minimal tahun 1900 dan tidak boleh di masa depan).");
                    continue;
                }

                return tanggal;
            }
        }

        // ===== Mahasiswa =====

        // NIM: 8-12 digit angka. Dua digit awal menandai angkatan (26 = 2026).
        public static string BacaNim(string prompt)
        {
            return BacaTeks(prompt, n =>
            {
                if (n.Length < 8 || n.Length > 12) return "NIM harus 8-12 digit (sekarang " + n.Length + ").";
                if (!n.All(char.IsDigit)) return "NIM hanya boleh berisi angka.";
                return null;
            });
        }

        // Angkatan untuk filter: 4 digit tahun, mis. 2026.
        public static int BacaAngkatan(string prompt)
        {
            while (true)
            {
                string nilai = BacaTeks(prompt);
                if (nilai.Length == 4 && int.TryParse(nilai, NumberStyles.None, CultureInfo.InvariantCulture, out int tahun)
                    && tahun >= 2000 && tahun <= 2100)
                {
                    return tahun;
                }

                Console.WriteLine("Kesalahan: angkatan harus tahun 4 digit antara 2000 dan 2100, contoh 2026.");
            }
        }

        // ===== Kelas kuliah =====

        public static string BacaIdKelas(string prompt)
        {
            return BacaTeks(prompt, n => PeriksaKode(n, 3, 10, "IdKelasKuliah"));
        }

        // NamaKelas boleh sependek satu huruf (kelas "A").
        public static string BacaNamaKelas(string prompt)
        {
            return BacaTeks(prompt, n => PeriksaNama(n, 1, 50, "NamaKelas"));
        }

        // Kapasitas: bilangan bulat 1 sampai 500.
        public static int BacaKapasitas(string prompt)
        {
            while (true)
            {
                string nilai = BacaTeks(prompt);
                if (int.TryParse(nilai, NumberStyles.None, CultureInfo.InvariantCulture, out int kapasitas)
                    && kapasitas >= 1 && kapasitas <= 500)
                {
                    return kapasitas;
                }

                Console.WriteLine("Kesalahan: Kapasitas harus berupa bilangan bulat 1 sampai 500.");
            }
        }

        // ===== Pemeriksaan umum =====

        // Kode atau id: panjang dibatasi, hanya huruf dan angka.
        private static string? PeriksaKode(string nilai, int minimum, int maksimum, string namaField)
        {
            if (nilai.Length < minimum || nilai.Length > maksimum)
            {
                return namaField + " harus " + minimum + "-" + maksimum + " karakter (sekarang " + nilai.Length + ").";
            }

            if (!nilai.All(char.IsLetterOrDigit))
            {
                return namaField + " hanya boleh berisi huruf dan angka, tanpa spasi atau simbol.";
            }

            return null;
        }

        // Nama: panjang dibatasi, boleh huruf, angka, dan spasi.
        private static string? PeriksaNama(string nilai, int minimum, int maksimum, string namaField)
        {
            if (nilai.Length < minimum || nilai.Length > maksimum)
            {
                return namaField + " harus " + minimum + "-" + maksimum + " karakter (sekarang " + nilai.Length + ").";
            }

            if (!nilai.All(c => char.IsLetterOrDigit(c) || c == ' '))
            {
                return namaField + " hanya boleh berisi huruf, angka, dan spasi; simbol tidak diperbolehkan.";
            }

            return null;
        }
    }
}
