using System;
using System.Collections.Generic;
using System.Linq;
using SiakadConsole.Data;
using SiakadConsole.Helpers;
using SiakadConsole.Models;

namespace SiakadConsole.Controllers
{
    // NilaiController memegang seluruh perjalanan satu data:
    //   pilih kelas (KRS) -> objek Nilai dibuat -> dosen mengisi angka -> huruf diturunkan -> KHS -> IPS/IPK.
    public static class NilaiController
    {
        // ======================================================================
        // 1. SKALA NILAI
        // ======================================================================

        // A (80-100), B (70 s.d. <80), C (60 s.d. <70), D (50 s.d. <60), E (<50).
        public static string HurufDariAngka(decimal angka)
        {
            if (angka >= 80m) return "A";
            if (angka >= 70m) return "B";
            if (angka >= 60m) return "C";
            if (angka >= 50m) return "D";
            return "E";
        }

        // Bobot: A=4, B=3, C=2, D=1, E=0.
        public static int BobotHuruf(string huruf)
        {
            switch (huruf)
            {
                case "A": return 4;
                case "B": return 3;
                case "C": return 2;
                case "D": return 1;
                default: return 0;
            }
        }

        // ======================================================================
        // 2. KRS (peran Mahasiswa)
        // ======================================================================

        // Memeriksa semua syarat dulu; koleksi baru diubah jika semuanya lolos,
        // sehingga jika ditolak, DaftarNilai dan JumlahPeserta tetap seperti sebelumnya.
        public static Hasil AmbilKrs(string nim, string idKelasKuliah)
        {
            Mahasiswa? mahasiswa = DataStore.CariMahasiswa(nim);
            if (mahasiswa == null)
            {
                return Hasil.Tolak("Mahasiswa dengan NIM " + nim + " tidak ditemukan.");
            }

            KelasKuliah? kelas = DataStore.CariKelas(idKelasKuliah);
            if (kelas == null)
            {
                return Hasil.Tolak("Kelas " + idKelasKuliah + " tidak ditemukan.");
            }

            // Syarat 1: kelas harus pada semester aktif.
            if (!DataStore.Sama(kelas.IdSemester, DataStore.IdSemesterAktif))
            {
                return Hasil.Tolak("Kelas " + kelas.IdKelasKuliah + " bukan milik semester aktif.");
            }

            // Syarat 2: kelas harus milik prodi mahasiswa (KodeProdi mata kuliah = KodeProdi mahasiswa).
            MataKuliah? mk = DataStore.CariMataKuliah(kelas.KodeMataKuliah);
            if (mk == null)
            {
                return Hasil.Tolak("Mata kuliah kelas " + kelas.IdKelasKuliah + " tidak ditemukan.");
            }

            if (!DataStore.Sama(mk.KodeProdi, mahasiswa.KodeProdi))
            {
                return Hasil.Tolak("Kelas " + kelas.IdKelasKuliah + " milik prodi lain, bukan prodi " + DataStore.NamaProdi(mahasiswa.KodeProdi) + ".");
            }

            // Syarat 3: belum diambil oleh NIM yang sama (pilihan berulang ditolak).
            if (DataStore.CariNilai(mahasiswa.Nim, kelas.IdKelasKuliah) != null)
            {
                return Hasil.Tolak(mahasiswa.NamaLengkap + " sudah mengambil kelas " + kelas.IdKelasKuliah + " (pendaftaran ganda).");
            }

            // Syarat 4: masih ada kursi.
            if (kelas.JumlahPeserta >= kelas.Kapasitas)
            {
                return Hasil.Tolak("Kelas " + kelas.IdKelasKuliah + " penuh (" + kelas.JumlahPeserta + " dari " + kelas.Kapasitas + " kursi).");
            }

            // Semua syarat lolos: catat KRS sebagai satu objek Nilai, lalu naikkan JumlahPeserta.
            DataStore.DaftarNilai.Add(new Nilai
            {
                Nim = mahasiswa.Nim,
                IdKelasKuliah = kelas.IdKelasKuliah,
                KodeMataKuliah = mk.KodeMataKuliah,
                NamaMataKuliah = mk.NamaMataKuliah,
                SksMatakuliah = Format.SksKeString(mk.Sks),
                NilaiAngka = null,
                NilaiHuruf = string.Empty
            });
            kelas.JumlahPeserta++;

            int sisa = kelas.Kapasitas - kelas.JumlahPeserta;
            return Hasil.Ok(mahasiswa.NamaLengkap + " berhasil mengambil kelas " + kelas.IdKelasKuliah + " (" + mk.NamaMataKuliah
                + "). Peserta " + kelas.JumlahPeserta + " dari " + kelas.Kapasitas + ", sisa kursi " + sisa + ".");
        }

        // Fitur tambahan: pembatalan KRS sebelum nilai diisi. Kursi kembali tersedia.
        public static Hasil BatalkanKrs(string nim, string idKelasKuliah)
        {
            Nilai? nilai = DataStore.CariNilai(nim, idKelasKuliah);
            if (nilai == null)
            {
                return Hasil.Tolak("Tidak ada catatan KRS untuk NIM " + nim + " pada kelas " + idKelasKuliah + ".");
            }

            KelasKuliah? kelas = DataStore.CariKelas(idKelasKuliah);
            if (kelas == null)
            {
                return Hasil.Tolak("Kelas " + idKelasKuliah + " tidak ditemukan.");
            }

            if (nilai.SudahDinilai)
            {
                return Hasil.Tolak("KRS tidak dapat dibatalkan karena nilai sudah diisi dosen.");
            }

            if (!DataStore.Sama(kelas.IdSemester, DataStore.IdSemesterAktif))
            {
                return Hasil.Tolak("Hanya KRS pada semester aktif yang dapat dibatalkan.");
            }

            DataStore.DaftarNilai.Remove(nilai);
            kelas.JumlahPeserta--;

            int sisa = kelas.Kapasitas - kelas.JumlahPeserta;
            return Hasil.Ok("KRS kelas " + kelas.IdKelasKuliah + " dibatalkan. Peserta " + kelas.JumlahPeserta
                + " dari " + kelas.Kapasitas + ", sisa kursi " + sisa + ".");
        }

        // Tampilan KRS: kelas semester aktif dari prodi mahasiswa, lalu mahasiswa memilih kelas.
        public static void IsiKrs(Mahasiswa mahasiswa)
        {
            Console.WriteLine();
            Console.WriteLine("-- KRS: " + mahasiswa.NamaLengkap + " (" + mahasiswa.Nim + "), prodi " + DataStore.NamaProdi(mahasiswa.KodeProdi) + " --");

            if (DataStore.SemesterAktif() == null)
            {
                Hasil.Tolak("Belum ada semester aktif.").Cetak();
                return;
            }

            SemesterController.TampilkanSemesterAktif();

            List<KelasKuliah> tersedia = KelasKuliahController.KelasProdiSemesterAktif(mahasiswa.KodeProdi);
            if (tersedia.Count == 0)
            {
                Console.WriteLine("Belum ada kelas yang ditawarkan oleh prodi " + DataStore.NamaProdi(mahasiswa.KodeProdi) + " pada semester ini.");
                return;
            }

            while (true)
            {
                TampilkanTabelKrs(mahasiswa, tersedia);
                string id = Masukan.BacaTeks("Pilih IdKelasKuliah untuk diambil (0 = selesai): ");
                if (id == "0")
                {
                    return;
                }

                AmbilKrs(mahasiswa.Nim, id).Cetak();
            }
        }

        private static void TampilkanTabelKrs(Mahasiswa mahasiswa, List<KelasKuliah> kelasTersedia)
        {
            Console.WriteLine();
            List<string[]> baris = kelasTersedia.Select((k, i) =>
            {
                MataKuliah? mk = DataStore.CariMataKuliah(k.KodeMataKuliah);
                int sisa = k.Kapasitas - k.JumlahPeserta;

                string status;
                if (DataStore.CariNilai(mahasiswa.Nim, k.IdKelasKuliah) != null) status = "Sudah diambil";
                else if (sisa <= 0) status = "Penuh";
                else status = "Tersedia";

                return new[]
                {
                    (i + 1).ToString(),
                    k.IdKelasKuliah,
                    k.KodeMataKuliah,
                    mk == null ? "-" : mk.NamaMataKuliah,
                    mk == null ? "-" : Format.Sks(mk.Sks),
                    k.NamaKelas,
                    DataStore.NamaDosen(k.NidnDosenPengajar),
                    k.Kapasitas.ToString(),
                    sisa.ToString(),
                    status
                };
            }).ToList();

            Tabel.Cetak(new[]
            {
                "No", "IdKelas", "KodeMK", "NamaMataKuliah", "SKS", "Kelas", "Pengajar",
                "Kapasitas", "SisaKursi", "Status"
            }, baris);
        }

        // Menu pembatalan KRS (fitur tambahan).
        public static void BatalkanKrsInteraktif(Mahasiswa mahasiswa)
        {
            Console.WriteLine();
            Console.WriteLine("-- Batalkan KRS: " + mahasiswa.NamaLengkap + " (" + mahasiswa.Nim + ") --");
            SemesterController.TampilkanSemesterAktif();

            // Hanya KRS semester aktif yang nilainya masih kosong yang bisa dibatalkan.
            List<Nilai> bisaDibatalkan = DataStore.DaftarNilai
                .Where(n => DataStore.Sama(n.Nim, mahasiswa.Nim) && !n.SudahDinilai)
                .Where(n =>
                {
                    KelasKuliah? kelas = DataStore.CariKelas(n.IdKelasKuliah);
                    return kelas != null && DataStore.Sama(kelas.IdSemester, DataStore.IdSemesterAktif);
                })
                .ToList();

            if (bisaDibatalkan.Count == 0)
            {
                Console.WriteLine("Tidak ada KRS yang dapat dibatalkan.");
                return;
            }

            Tabel.Cetak(new[] { "No", "IdKelas", "KodeMK", "NamaMataKuliah", "SKS" },
                bisaDibatalkan
                    .Select((n, i) => new[]
                    {
                        (i + 1).ToString(),
                        n.IdKelasKuliah,
                        n.KodeMataKuliah,
                        n.NamaMataKuliah,
                        Format.Sks(Format.SksDariString(n.SksMatakuliah))
                    })
                    .ToList());

            string id = Masukan.BacaTeks("Pilih IdKelasKuliah yang dibatalkan (0 = batal): ");
            if (id == "0")
            {
                return;
            }

            if (!Masukan.BacaYT("Yakin membatalkan KRS kelas " + id + "? (Y/T): "))
            {
                Console.WriteLine("Pembatalan dibatalkan.");
                return;
            }

            BatalkanKrs(mahasiswa.Nim, id).Cetak();
        }

        // ======================================================================
        // 3. PENILAIAN (peran Dosen)
        // ======================================================================

        // Mengisi atau memperbaiki NilaiAngka. Catatan Nilai yang sudah ada diperbarui (tidak dibuat baru),
        // lalu NilaiHuruf diturunkan dari angka tersebut. JumlahPeserta tidak berubah.
        public static Hasil IsiNilai(string nidnDosen, string idKelasKuliah, string nim, decimal angka)
        {
            Dosen? dosen = DataStore.CariDosen(nidnDosen);
            if (dosen == null)
            {
                return Hasil.Tolak("Dosen dengan NIDN " + nidnDosen + " tidak ditemukan.");
            }

            KelasKuliah? kelas = DataStore.CariKelas(idKelasKuliah);
            if (kelas == null)
            {
                return Hasil.Tolak("Kelas " + idKelasKuliah + " tidak ditemukan.");
            }

            // Dosen hanya boleh menilai kelas yang diampunya.
            if (!DataStore.Sama(kelas.NidnDosenPengajar, dosen.Nidn))
            {
                return Hasil.Tolak("Kelas " + kelas.IdKelasKuliah + " bukan kelas " + dosen.NamaLengkap + " (pengajar: "
                    + DataStore.NamaDosen(kelas.NidnDosenPengajar) + ").");
            }

            if (!DataStore.Sama(kelas.IdSemester, DataStore.IdSemesterAktif))
            {
                return Hasil.Tolak("Penilaian hanya untuk kelas pada semester aktif.");
            }

            Nilai? nilai = DataStore.CariNilai(nim, idKelasKuliah);
            if (nilai == null)
            {
                return Hasil.Tolak("NIM " + nim + " bukan peserta kelas " + kelas.IdKelasKuliah + ".");
            }

            if (angka < 0m || angka > 100m)
            {
                return Hasil.Tolak("Nilai angka " + Format.Angka(angka) + " di luar rentang 0 sampai 100.");
            }

            string keterangan;
            if (nilai.SudahDinilai)
            {
                keterangan = "diperbaiki dari " + Format.Angka(nilai.NilaiAngka.GetValueOrDefault()) + " (" + nilai.NilaiHuruf + ")";
            }
            else
            {
                keterangan = "diisi pertama kali";
            }

            nilai.NilaiAngka = angka;
            nilai.NilaiHuruf = HurufDariAngka(angka);

            Mahasiswa? mahasiswa = DataStore.CariMahasiswa(nim);
            string namaMahasiswa = mahasiswa == null ? nim : mahasiswa.NamaLengkap;
            return Hasil.Ok("Nilai " + namaMahasiswa + " pada kelas " + kelas.IdKelasKuliah + " " + keterangan + " menjadi "
                + Format.Angka(angka) + " (" + nilai.NilaiHuruf + ").");
        }

        // Menu penilaian: dosen memilih kelas yang diampunya, lalu mengisi nilai peserta satu per satu.
        public static void IsiNilaiInteraktif(Dosen dosen)
        {
            Console.WriteLine();
            Console.WriteLine("-- Penilaian: " + dosen.NamaLengkap + " --");
            SemesterController.TampilkanSemesterAktif();

            KelasKuliah? kelas = KelasKuliahController.Pilih(KelasKuliahController.KelasDosenSemesterAktif(dosen.Nidn));
            if (kelas == null)
            {
                return;
            }

            while (true)
            {
                KelasKuliahController.TampilkanPeserta(kelas);
                if (DataStore.NilaiKelas(kelas.IdKelasKuliah).Count == 0)
                {
                    return;
                }

                string nim = Masukan.BacaTeks("NIM peserta yang dinilai (0 = selesai): ");
                if (nim == "0")
                {
                    return;
                }

                decimal angka = Masukan.BacaDesimal("NilaiAngka (0-100): ");
                IsiNilai(dosen.Nidn, kelas.IdKelasKuliah, nim, angka).Cetak();
            }
        }

        // ======================================================================
        // 4. KHS, IPS, IPK (peran Mahasiswa)
        // ======================================================================

        private static string IdSemesterNilai(Nilai nilai)
        {
            KelasKuliah? kelas = DataStore.CariKelas(nilai.IdKelasKuliah);
            return kelas == null ? string.Empty : kelas.IdSemester;
        }

        // Rumus: jumlah (SKS x bobot) dibagi jumlah SKS, hanya dari catatan yang sudah dinilai.
        // Nilai E tetap ikut dihitung (bobot 0). Hasil null jika belum ada SKS yang dinilai.
        private static decimal? HitungIndeks(IEnumerable<Nilai> daftar)
        {
            decimal totalSks = 0m;
            decimal totalMutu = 0m;

            foreach (Nilai nilai in daftar)
            {
                if (!nilai.SudahDinilai)
                {
                    continue;
                }

                decimal sks = Format.SksDariString(nilai.SksMatakuliah);
                totalSks += sks;
                totalMutu += sks * BobotHuruf(nilai.NilaiHuruf);
            }

            if (totalSks == 0m)
            {
                return null;
            }

            return totalMutu / totalSks;
        }

        // IPS: mata kuliah yang sudah dinilai pada semester pilihan.
        public static decimal? HitungIps(string nim, string idSemester)
        {
            return HitungIndeks(DataStore.DaftarNilai
                .Where(n => DataStore.Sama(n.Nim, nim) && DataStore.Sama(IdSemesterNilai(n), idSemester)));
        }

        // IPK: seluruh catatan yang sudah dinilai milik mahasiswa, lintas semester.
        public static decimal? HitungIpk(string nim)
        {
            return HitungIndeks(DataStore.DaftarNilai.Where(n => DataStore.Sama(n.Nim, nim)));
        }

        public static void TampilkanKhs(Mahasiswa mahasiswa)
        {
            Console.WriteLine();
            Console.WriteLine("-- KHS: " + mahasiswa.NamaLengkap + " (" + mahasiswa.Nim + ") --");
            Console.WriteLine("Pilih semester:");

            Semester? semester = SemesterController.Pilih();
            if (semester == null)
            {
                return;
            }

            List<Nilai> daftar = DataStore.DaftarNilai
                .Where(n => DataStore.Sama(n.Nim, mahasiswa.Nim) && DataStore.Sama(IdSemesterNilai(n), semester.IdSemester))
                .OrderBy(n => n.KodeMataKuliah)
                .ToList();

            Console.WriteLine();
            Console.WriteLine("KHS " + mahasiswa.NamaLengkap + " - semester " + semester.NamaSemester + " (" + semester.IdSemester + ")");

            if (daftar.Count == 0)
            {
                Console.WriteLine("Tidak ada mata kuliah pada semester ini.");
            }
            else
            {
                Tabel.Cetak(new[] { "No", "KodeMataKuliah", "NamaMataKuliah", "SKS", "NilaiAngka", "NilaiHuruf" },
                    daftar.Select((n, i) => new[]
                    {
                        (i + 1).ToString(),
                        n.KodeMataKuliah,
                        n.NamaMataKuliah,
                        Format.Sks(Format.SksDariString(n.SksMatakuliah)),
                        n.SudahDinilai ? Format.Angka(n.NilaiAngka.GetValueOrDefault()) : "-",
                        n.SudahDinilai ? n.NilaiHuruf : "Belum dinilai"
                    }).ToList());
            }

            Console.WriteLine("IPS semester ini : " + Format.Indeks(HitungIps(mahasiswa.Nim, semester.IdSemester)));
            Console.WriteLine("IPK (semua semester): " + Format.Indeks(HitungIpk(mahasiswa.Nim)));
        }
    }
}
