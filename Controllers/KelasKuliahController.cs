using System;
using System.Collections.Generic;
using System.Linq;
using SiakadConsole.Data;
using SiakadConsole.Helpers;
using SiakadConsole.Models;

namespace SiakadConsole.Controllers
{
    public static class KelasKuliahController
    {
        // ===== Kueri kelas =====

        // Prodi pemilik kelas ditentukan oleh KodeProdi milik mata kuliah kelas itu.
        public static string KodeProdiKelas(KelasKuliah kelas)
        {
            MataKuliah? mk = DataStore.CariMataKuliah(kelas.KodeMataKuliah);
            return mk == null ? string.Empty : mk.KodeProdi;
        }

        // Kelas pada semester aktif yang dimiliki sebuah prodi.
        public static List<KelasKuliah> KelasProdiSemesterAktif(string kodeProdi)
        {
            return DataStore.DaftarKelas
                .Where(k => DataStore.Sama(k.IdSemester, DataStore.IdSemesterAktif)
                         && DataStore.Sama(KodeProdiKelas(k), kodeProdi))
                .ToList();
        }

        // Kelas pada semester aktif yang diajar oleh dosen tertentu (NidnDosenPengajar = NIDN dosen).
        public static List<KelasKuliah> KelasDosenSemesterAktif(string nidn)
        {
            return DataStore.DaftarKelas
                .Where(k => DataStore.Sama(k.IdSemester, DataStore.IdSemesterAktif)
                         && DataStore.Sama(k.NidnDosenPengajar, nidn))
                .ToList();
        }

        // Kombinasi Semester + Mata Kuliah + NamaKelas tidak boleh kembar.
        // kecualiId dipakai saat Ubah, supaya kelas itu sendiri tidak dihitung.
        private static bool KombinasiAda(string idSemester, string kodeMataKuliah, string namaKelas, string? kecualiId)
        {
            return DataStore.DaftarKelas.Any(k =>
                DataStore.Sama(k.IdSemester, idSemester)
                && DataStore.Sama(k.KodeMataKuliah, kodeMataKuliah)
                && DataStore.Sama(k.NamaKelas, namaKelas)
                && (kecualiId == null || !DataStore.Sama(k.IdKelasKuliah, kecualiId)));
        }

        private static bool AdaKrs(string idKelasKuliah)
        {
            return DataStore.DaftarNilai.Any(n => DataStore.Sama(n.IdKelasKuliah, idKelasKuliah));
        }

        // ===== Tampilan =====

        public static void TampilkanTabel(IEnumerable<KelasKuliah> sumber)
        {
            List<KelasKuliah> daftar = sumber.ToList();
            Console.WriteLine();
            if (daftar.Count == 0)
            {
                Console.WriteLine("Belum ada kelas kuliah.");
                return;
            }

            List<string[]> baris = daftar.Select((k, i) =>
            {
                MataKuliah? mk = DataStore.CariMataKuliah(k.KodeMataKuliah);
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
                    k.JumlahPeserta.ToString(),
                    (k.Kapasitas - k.JumlahPeserta).ToString()
                };
            }).ToList();

            Tabel.Cetak(new[]
            {
                "No", "IdKelas", "KodeMK", "NamaMataKuliah", "SKS", "Kelas", "Pengajar",
                "Kapasitas", "JumlahPeserta", "SisaKursi"
            }, baris);
        }

        // Kelas semester aktif milik prodi (menu Admin Prodi > Kelas Kuliah > Tampilkan).
        public static void TampilkanKelasProdi(Prodi prodi)
        {
            Console.WriteLine();
            SemesterController.TampilkanSemesterAktif();
            TampilkanTabel(KelasProdiSemesterAktif(prodi.KodeProdi));
        }

        // Kelas semester aktif yang diampu dosen terpilih (menu Dosen).
        public static void TampilkanKelasDosen(Dosen dosen)
        {
            Console.WriteLine();
            SemesterController.TampilkanSemesterAktif();
            TampilkanTabel(KelasDosenSemesterAktif(dosen.Nidn));
        }

        // Peserta sebuah kelas: nama dan NIM diambil dari catatan Nilai (KRS) kelas tersebut.
        public static void TampilkanPeserta(KelasKuliah kelas)
        {
            List<Nilai> daftar = DataStore.NilaiKelas(kelas.IdKelasKuliah);
            MataKuliah? mk = DataStore.CariMataKuliah(kelas.KodeMataKuliah);

            Console.WriteLine();
            Console.WriteLine("Peserta kelas " + kelas.NamaKelas + " (" + kelas.IdKelasKuliah + ") - "
                + (mk == null ? kelas.KodeMataKuliah : mk.KodeMataKuliah + " " + mk.NamaMataKuliah)
                + ": " + daftar.Count + " dari " + kelas.Kapasitas + " kursi.");

            if (daftar.Count == 0)
            {
                Console.WriteLine("Belum ada peserta.");
                return;
            }

            Tabel.Cetak(new[] { "No", "NIM", "NamaMahasiswa", "NilaiAngka", "NilaiHuruf" },
                daftar.Select((n, i) =>
                {
                    Mahasiswa? m = DataStore.CariMahasiswa(n.Nim);
                    return new[]
                    {
                        (i + 1).ToString(),
                        n.Nim,
                        m == null ? "-" : m.NamaLengkap,
                        n.SudahDinilai ? Format.Angka(n.NilaiAngka.GetValueOrDefault()) : "-",
                        n.SudahDinilai ? n.NilaiHuruf : "Belum dinilai"
                    };
                }).ToList());
        }

        // Memilih satu kelas dari daftar yang diberikan. "0" berarti batal (hasil null).
        public static KelasKuliah? Pilih(List<KelasKuliah> daftar)
        {
            if (daftar.Count == 0)
            {
                Console.WriteLine("Belum ada kelas kuliah yang bisa dipilih.");
                return null;
            }

            TampilkanTabel(daftar);
            while (true)
            {
                string id = Masukan.BacaTeks("Pilih IdKelasKuliah (0 = batal): ");
                if (id == "0")
                {
                    return null;
                }

                KelasKuliah? kelas = daftar.FirstOrDefault(k => DataStore.Sama(k.IdKelasKuliah, id));
                if (kelas != null)
                {
                    return kelas;
                }

                Console.WriteLine("Kesalahan: IdKelasKuliah " + id + " tidak ada di daftar.");
            }
        }

        // ===== Tambah (buka kelas) =====

        public static void Tambah(Prodi prodi)
        {
            Console.WriteLine();
            Console.WriteLine("-- Buka Kelas Kuliah (" + prodi.NamaProdi + ") --");

            if (DataStore.SemesterAktif() == null)
            {
                Hasil.Tolak("Belum ada semester aktif. Tetapkan semester aktif lewat Admin Universitas.").Cetak();
                return;
            }

            SemesterController.TampilkanSemesterAktif();

            Console.WriteLine("Pilih mata kuliah dari prodi " + prodi.NamaProdi + ":");
            MataKuliah? mk = MataKuliahController.Pilih(prodi);
            if (mk == null)
            {
                Console.WriteLine("Pembukaan kelas dibatalkan.");
                return;
            }

            Console.WriteLine("Pilih dosen pengajar:");
            Dosen? dosen = DosenController.Pilih();
            if (dosen == null)
            {
                Console.WriteLine("Pembukaan kelas dibatalkan.");
                return;
            }

            string idKelas;
            while (true)
            {
                idKelas = Masukan.BacaIdKelas("IdKelasKuliah (3-10 huruf/angka, contoh K001): ");
                if (DataStore.CariKelas(idKelas) == null)
                {
                    break;
                }

                Console.WriteLine("Kesalahan: IdKelasKuliah " + idKelas + " sudah terdaftar.");
            }

            string namaKelas = Masukan.BacaNamaKelas("NamaKelas (contoh A): ");
            int kapasitas = Masukan.BacaKapasitas("Kapasitas (minimal 1 kursi): ");

            BukaKelas(idKelas, mk.KodeMataKuliah, dosen.Nidn, namaKelas, kapasitas).Cetak();
        }

        // Kelas baru selalu masuk ke semester aktif dan dimulai dengan nol peserta.
        public static Hasil BukaKelas(string idKelas, string kodeMataKuliah, string nidnDosen, string namaKelas, int kapasitas)
        {
            Semester? aktif = DataStore.SemesterAktif();
            if (aktif == null)
            {
                return Hasil.Tolak("Belum ada semester aktif.");
            }

            if (DataStore.CariKelas(idKelas) != null)
            {
                return Hasil.Tolak("IdKelasKuliah " + idKelas + " sudah terdaftar.");
            }

            MataKuliah? mk = DataStore.CariMataKuliah(kodeMataKuliah);
            if (mk == null)
            {
                return Hasil.Tolak("Mata kuliah " + kodeMataKuliah + " belum terdaftar.");
            }

            Dosen? dosen = DataStore.CariDosen(nidnDosen);
            if (dosen == null)
            {
                return Hasil.Tolak("Dosen dengan NIDN " + nidnDosen + " belum terdaftar.");
            }

            if (kapasitas < 1)
            {
                return Hasil.Tolak("Kapasitas minimal satu kursi.");
            }

            if (KombinasiAda(aktif.IdSemester, kodeMataKuliah, namaKelas, null))
            {
                return Hasil.Tolak("Sudah ada kelas " + namaKelas + " untuk mata kuliah " + kodeMataKuliah + " pada semester ini.");
            }

            DataStore.DaftarKelas.Add(new KelasKuliah
            {
                IdKelasKuliah = idKelas,
                IdSemester = aktif.IdSemester,
                KodeMataKuliah = kodeMataKuliah,
                NidnDosenPengajar = nidnDosen,
                NamaKelas = namaKelas,
                Kapasitas = kapasitas,
                JumlahPeserta = 0
            });

            return Hasil.Ok("Kelas " + namaKelas + " (" + idKelas + ") untuk " + mk.KodeMataKuliah + " " + mk.NamaMataKuliah
                + " (" + Format.Sks(mk.Sks) + " SKS) dibuka pada semester " + aktif.NamaSemester
                + ", pengajar " + dosen.NamaLengkap + ", kapasitas " + kapasitas + " kursi, peserta 0.");
        }

        // ===== Ubah =====

        public static void Ubah(Prodi prodi)
        {
            Console.WriteLine();
            Console.WriteLine("-- Ubah Kelas Kuliah (" + prodi.NamaProdi + ") --");
            SemesterController.TampilkanSemesterAktif();

            KelasKuliah? kelas = Pilih(KelasProdiSemesterAktif(prodi.KodeProdi));
            if (kelas == null)
            {
                return;
            }

            Console.WriteLine("Kelas " + kelas.NamaKelas + " (" + kelas.IdKelasKuliah + ") saat ini memiliki "
                + kelas.JumlahPeserta + " peserta dari kapasitas " + kelas.Kapasitas + ".");

            // Kelas yang sudah diambil mahasiswa tidak boleh dipindah ke mata kuliah lain.
            string kodeMataKuliah = kelas.KodeMataKuliah;
            if (kelas.JumlahPeserta == 0)
            {
                if (Masukan.BacaYT("Ganti mata kuliah? (Y/T): "))
                {
                    MataKuliah? mkBaru = MataKuliahController.Pilih(prodi);
                    if (mkBaru != null)
                    {
                        kodeMataKuliah = mkBaru.KodeMataKuliah;
                    }
                }
            }
            else
            {
                Console.WriteLine("Mata kuliah dan semester dikunci karena kelas sudah diambil mahasiswa.");
            }

            Console.WriteLine("Pilih dosen pengajar (ketik 0 untuk tetap):");
            Dosen? dosen = DosenController.Pilih();
            string nidn = dosen == null ? kelas.NidnDosenPengajar : dosen.Nidn;

            string namaKelas = Masukan.BacaNamaKelas("NamaKelas baru (contoh A): ");
            int kapasitas = Masukan.BacaKapasitas("Kapasitas baru (minimal 1 kursi): ");

            UbahKelas(kelas.IdKelasKuliah, kodeMataKuliah, nidn, namaKelas, kapasitas).Cetak();
        }

        public static Hasil UbahKelas(string idKelas, string kodeMataKuliahBaru, string nidnBaru, string namaBaru, int kapasitasBaru)
        {
            KelasKuliah? kelas = DataStore.CariKelas(idKelas);
            if (kelas == null)
            {
                return Hasil.Tolak("Kelas " + idKelas + " tidak ditemukan.");
            }

            if (!DataStore.Sama(kelas.IdSemester, DataStore.IdSemesterAktif))
            {
                return Hasil.Tolak("Hanya kelas pada semester aktif yang dapat diubah.");
            }

            if (kapasitasBaru < 1)
            {
                return Hasil.Tolak("Kapasitas minimal satu kursi.");
            }

            // JumlahPeserta mengikuti jumlah catatan KRS; kapasitas tidak boleh lebih kecil dari itu.
            if (kapasitasBaru < kelas.JumlahPeserta)
            {
                return Hasil.Tolak("Kapasitas baru (" + kapasitasBaru + ") lebih kecil dari jumlah peserta (" + kelas.JumlahPeserta + ").");
            }

            MataKuliah? mkBaru = DataStore.CariMataKuliah(kodeMataKuliahBaru);
            if (mkBaru == null)
            {
                return Hasil.Tolak("Mata kuliah " + kodeMataKuliahBaru + " belum terdaftar.");
            }

            if (!DataStore.Sama(kelas.KodeMataKuliah, kodeMataKuliahBaru))
            {
                if (kelas.JumlahPeserta > 0 || AdaKrs(kelas.IdKelasKuliah))
                {
                    return Hasil.Tolak("Mata kuliah tidak dapat dipindah karena kelas sudah diambil mahasiswa.");
                }

                if (!DataStore.Sama(mkBaru.KodeProdi, KodeProdiKelas(kelas)))
                {
                    return Hasil.Tolak("Mata kuliah baru milik prodi lain, kelas tidak dapat dipindahkan ke sana.");
                }
            }

            if (DataStore.CariDosen(nidnBaru) == null)
            {
                return Hasil.Tolak("Dosen dengan NIDN " + nidnBaru + " belum terdaftar.");
            }

            if (KombinasiAda(kelas.IdSemester, kodeMataKuliahBaru, namaBaru, kelas.IdKelasKuliah))
            {
                return Hasil.Tolak("Sudah ada kelas " + namaBaru + " untuk mata kuliah " + kodeMataKuliahBaru + " pada semester ini.");
            }

            kelas.KodeMataKuliah = kodeMataKuliahBaru;
            kelas.NidnDosenPengajar = nidnBaru;
            kelas.NamaKelas = namaBaru;
            kelas.Kapasitas = kapasitasBaru;
            return Hasil.Ok("Kelas " + idKelas + " berhasil diubah: kelas " + namaBaru + ", kapasitas " + kapasitasBaru
                + ", peserta " + kelas.JumlahPeserta + ", sisa kursi " + (kapasitasBaru - kelas.JumlahPeserta) + ".");
        }

        // ===== Hapus =====

        // Kelas yang telah diambil mahasiswa tidak boleh dihapus.
        public static string? AlasanTidakBisaHapus(string idKelas)
        {
            KelasKuliah? kelas = DataStore.CariKelas(idKelas);
            if (kelas != null && (kelas.JumlahPeserta > 0 || AdaKrs(idKelas)))
            {
                return "Kelas tidak dapat dihapus karena sudah diambil mahasiswa.";
            }

            return null;
        }

        public static void Hapus(Prodi prodi)
        {
            Console.WriteLine();
            Console.WriteLine("-- Hapus Kelas Kuliah (" + prodi.NamaProdi + ") --");
            SemesterController.TampilkanSemesterAktif();

            KelasKuliah? kelas = Pilih(KelasProdiSemesterAktif(prodi.KodeProdi));
            if (kelas == null)
            {
                return;
            }

            string? alasan = AlasanTidakBisaHapus(kelas.IdKelasKuliah);
            if (alasan != null)
            {
                Hasil.Tolak(alasan).Cetak();
                return;
            }

            if (!Masukan.BacaYT("Yakin menghapus kelas " + kelas.NamaKelas + " (" + kelas.IdKelasKuliah + ")? (Y/T): "))
            {
                Console.WriteLine("Penghapusan dibatalkan.");
                return;
            }

            HapusKelas(kelas.IdKelasKuliah).Cetak();
        }

        public static Hasil HapusKelas(string idKelas)
        {
            KelasKuliah? kelas = DataStore.CariKelas(idKelas);
            if (kelas == null)
            {
                return Hasil.Tolak("Kelas " + idKelas + " tidak ditemukan.");
            }

            string? alasan = AlasanTidakBisaHapus(idKelas);
            if (alasan != null)
            {
                return Hasil.Tolak(alasan);
            }

            DataStore.DaftarKelas.Remove(kelas);
            return Hasil.Ok("Kelas " + kelas.NamaKelas + " (" + idKelas + ") berhasil dihapus.");
        }

        // Lihat peserta kelas (menu Admin Prodi).
        public static void LihatPeserta(Prodi prodi)
        {
            Console.WriteLine();
            Console.WriteLine("-- Peserta Kelas (" + prodi.NamaProdi + ") --");
            SemesterController.TampilkanSemesterAktif();

            KelasKuliah? kelas = Pilih(KelasProdiSemesterAktif(prodi.KodeProdi));
            if (kelas == null)
            {
                return;
            }

            TampilkanPeserta(kelas);
        }
    }
}
