using System;
using System.Collections.Generic;
using System.Linq;
using SiakadConsole.Helpers;
using SiakadConsole.Models;

namespace SiakadConsole.Data
{
    // Penyimpanan di memori. Keempat peran memakai koleksi yang sama,
    // sehingga data tetap ada saat pengguna kembali ke menu awal dan berganti peran.
    public static class DataStore
    {
        public static readonly List<Prodi> DaftarProdi = new List<Prodi>();
        public static readonly List<Dosen> DaftarDosen = new List<Dosen>();
        public static readonly List<Semester> DaftarSemester = new List<Semester>();
        public static readonly List<MataKuliah> DaftarMataKuliah = new List<MataKuliah>();
        public static readonly List<Mahasiswa> DaftarMahasiswa = new List<Mahasiswa>();
        public static readonly List<KelasKuliah> DaftarKelas = new List<KelasKuliah>();
        public static readonly List<Nilai> DaftarNilai = new List<Nilai>();

        // Satu IdSemester terdaftar yang ditetapkan sebagai semester aktif.
        public static string IdSemesterAktif { get; set; } = string.Empty;

        // Pembanding teks: huruf besar dan kecil dianggap sama.
        public static bool Sama(string? a, string? b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        // ===== Pencarian (hasil null jika tidak ada) =====

        public static Prodi? CariProdi(string kodeProdi)
        {
            return DaftarProdi.FirstOrDefault(p => Sama(p.KodeProdi, kodeProdi));
        }

        public static Dosen? CariDosen(string nidn)
        {
            return DaftarDosen.FirstOrDefault(d => Sama(d.Nidn, nidn));
        }

        public static Semester? CariSemester(string idSemester)
        {
            return DaftarSemester.FirstOrDefault(s => Sama(s.IdSemester, idSemester));
        }

        public static MataKuliah? CariMataKuliah(string kode)
        {
            return DaftarMataKuliah.FirstOrDefault(m => Sama(m.KodeMataKuliah, kode));
        }

        public static Mahasiswa? CariMahasiswa(string nim)
        {
            return DaftarMahasiswa.FirstOrDefault(m => Sama(m.Nim, nim));
        }

        public static KelasKuliah? CariKelas(string idKelasKuliah)
        {
            return DaftarKelas.FirstOrDefault(k => Sama(k.IdKelasKuliah, idKelasKuliah));
        }

        // Catatan KRS untuk pasangan Nim + IdKelasKuliah.
        public static Nilai? CariNilai(string nim, string idKelasKuliah)
        {
            return DaftarNilai.FirstOrDefault(n => Sama(n.Nim, nim) && Sama(n.IdKelasKuliah, idKelasKuliah));
        }

        public static Semester? SemesterAktif()
        {
            return CariSemester(IdSemesterAktif);
        }

        // ===== Nama untuk tampilan =====

        public static string NamaProdi(string kodeProdi)
        {
            Prodi? p = CariProdi(kodeProdi);
            return p == null ? "-" : p.NamaProdi;
        }

        public static string NamaDosen(string nidn)
        {
            Dosen? d = CariDosen(nidn);
            return d == null ? "-" : d.NamaLengkap;
        }

        // Semua catatan KRS (Nilai) untuk sebuah kelas.
        public static List<Nilai> NilaiKelas(string idKelasKuliah)
        {
            return DaftarNilai.Where(n => Sama(n.IdKelasKuliah, idKelasKuliah)).ToList();
        }

        // ===== Data contoh =====

        public static void IsiDataContoh()
        {
            DaftarProdi.Clear();
            DaftarDosen.Clear();
            DaftarSemester.Clear();
            DaftarMataKuliah.Clear();
            DaftarMahasiswa.Clear();
            DaftarKelas.Clear();
            DaftarNilai.Clear();

            // Prodi
            DaftarProdi.Add(new Prodi { KodeProdi = "11001", NamaProdi = "Ilmu Komputer", Alias = "ILKOM" });
            DaftarProdi.Add(new Prodi { KodeProdi = "12001", NamaProdi = "Sistem Informasi", Alias = "SI" });

            // Dosen
            DaftarDosen.Add(new Dosen
            {
                Nidn = "0412058801", NamaLengkap = "Albert Sanjaya", JenisKelamin = "L",
                TanggalLahir = new DateTime(1988, 5, 12), KodeProdi = "11001"
            });
            DaftarDosen.Add(new Dosen
            {
                Nidn = "0420037903", NamaLengkap = "Citra Lestari", JenisKelamin = "P",
                TanggalLahir = new DateTime(1979, 3, 20), KodeProdi = "11001"
            });
            DaftarDosen.Add(new Dosen
            {
                Nidn = "0431078204", NamaLengkap = "Dewi Anggraini", JenisKelamin = "P",
                TanggalLahir = new DateTime(1982, 7, 31), KodeProdi = "12001"
            });

            // Semester: 20252 adalah semester sebelumnya, 20261 adalah semester aktif.
            DaftarSemester.Add(new Semester { IdSemester = "20252", NamaSemester = "Genap 2025/2026" });
            DaftarSemester.Add(new Semester { IdSemester = "20261", NamaSemester = "Ganjil 2026/2027" });
            IdSemesterAktif = "20261";

            // Mata kuliah (SKS bertipe decimal, boleh pecahan)
            DaftarMataKuliah.Add(new MataKuliah
            {
                KodeMataKuliah = "STKOM43315", NamaMataKuliah = "Pemrograman Berorientasi Objek",
                Sks = 3m, KodeProdi = "11001"
            });
            DaftarMataKuliah.Add(new MataKuliah
            {
                KodeMataKuliah = "STKOM43101", NamaMataKuliah = "Algoritma dan Pemrograman",
                Sks = 2m, KodeProdi = "11001"
            });
            DaftarMataKuliah.Add(new MataKuliah
            {
                KodeMataKuliah = "STKOM43220", NamaMataKuliah = "Basis Data",
                Sks = 2.5m, KodeProdi = "11001"
            });
            DaftarMataKuliah.Add(new MataKuliah
            {
                KodeMataKuliah = "SISIN32110", NamaMataKuliah = "Analisis Sistem",
                Sks = 3m, KodeProdi = "12001"
            });

            // Mahasiswa (dua digit awal NIM = angkatan)
            DaftarMahasiswa.Add(new Mahasiswa
            {
                Nim = "25010001", NamaLengkap = "Andi Saputra", KodeProdi = "11001", NidnDosenPembimbing = "0420037903"
            });
            DaftarMahasiswa.Add(new Mahasiswa
            {
                Nim = "25010002", NamaLengkap = "Bella Putri", KodeProdi = "11001", NidnDosenPembimbing = "0420037903"
            });
            DaftarMahasiswa.Add(new Mahasiswa
            {
                Nim = "26010003", NamaLengkap = "Candra Wijaya", KodeProdi = "11001", NidnDosenPembimbing = "0412058801"
            });
            DaftarMahasiswa.Add(new Mahasiswa
            {
                Nim = "26020001", NamaLengkap = "Dian Pratama", KodeProdi = "12001", NidnDosenPembimbing = "0431078204"
            });

            // Riwayat semester sebelumnya: kelas K000 (20252) dan nilai B untuk Andi pada mata kuliah 2 SKS.
            // JumlahPeserta = 1 karena ada satu catatan Nilai untuk kelas ini.
            DaftarKelas.Add(new KelasKuliah
            {
                IdKelasKuliah = "K000", IdSemester = "20252", KodeMataKuliah = "STKOM43101",
                NidnDosenPengajar = "0420037903", NamaKelas = "A", Kapasitas = 40, JumlahPeserta = 1
            });
            DaftarNilai.Add(new Nilai
            {
                Nim = "25010001", IdKelasKuliah = "K000", KodeMataKuliah = "STKOM43101",
                NamaMataKuliah = "Algoritma dan Pemrograman", SksMatakuliah = Format.SksKeString(2m),
                NilaiAngka = 75m, NilaiHuruf = "B"
            });

            // Catatan: kelas K001 (semester aktif) sengaja TIDAK disiapkan di sini,
            // karena dibuka saat demonstrasi lewat Admin Prodi.
        }
    }
}
