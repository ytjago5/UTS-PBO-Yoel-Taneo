# SiakadConsole - UTS PBO

Aplikasi konsol C# (.NET 8) untuk pengisian KRS, penilaian, dan penerbitan KHS.
Data disimpan di memori (`List<T>`), jadi hilang saat program ditutup.

## Cara menjalankan

```
cd SiakadConsole
dotnet run
```

Atau buka `SiakadConsole.sln` di Visual Studio / VS Code. Jangan memakai tombol Run pada satu file; jalankan proyek lewat `dotnet run`.

## Data contoh yang dapat dipilih penguji

**Prodi (KodeProdi)**

| KodeProdi | Nama | Alias |
|---|---|---|
| 11001 | Ilmu Komputer | ILKOM |
| 12001 | Sistem Informasi | SI |

**Dosen (NIDN)**

| NIDN | Nama | Prodi |
|---|---|---|
| 0412058801 | Albert Sanjaya | Ilmu Komputer |
| 0420037903 | Citra Lestari | Ilmu Komputer |
| 0431078204 | Dewi Anggraini | Sistem Informasi |

**Mahasiswa (NIM)**

| NIM | Nama | Angkatan | Prodi | Pembimbing |
|---|---|---|---|---|
| 25010001 | Andi Saputra | 2025 | Ilmu Komputer | Citra Lestari |
| 25010002 | Bella Putri | 2025 | Ilmu Komputer | Citra Lestari |
| 26010003 | Candra Wijaya | 2026 | Ilmu Komputer | Albert Sanjaya |
| 26020001 | Dian Pratama | 2026 | Sistem Informasi | Dewi Anggraini |

**Semester:** `20252` Genap 2025/2026 (sebelumnya) dan `20261` Ganjil 2026/2027 (**aktif**).

**Mata kuliah:** STKOM43315 Pemrograman Berorientasi Objek (3 SKS), STKOM43101 Algoritma dan Pemrograman (2 SKS), STKOM43220 Basis Data (2,5 SKS) - ketiganya Ilmu Komputer; SISIN32110 Analisis Sistem (3 SKS) - Sistem Informasi.

**Riwayat:** kelas `K000` (semester 20252, STKOM43101, 2 SKS). Andi Saputra bernilai 75 (B).
Kelas `K001` sengaja **tidak** disiapkan karena dibuka saat demonstrasi.

## Skenario demonstrasi (sesuai soal bagian D.7)

| Langkah | Peran | Aksi | Hasil yang terlihat |
|---|---|---|---|
| 1a | Admin Universitas | Semester > Tampilkan; Dosen > Tampilkan | Semester 20261 AKTIF dan dosen sudah ada |
| 1b | Admin Prodi > 11001 | Kelas kuliah > Buka kelas baru: STKOM43315, Albert Sanjaya, `K001`, nama `A`, kapasitas `2` | Kelas dibuka, peserta 0, nama semester aktif tampil |
| 2a | Mahasiswa > 25010001 | Isi KRS > `K001` | Berhasil, sisa kursi 1 |
| 2b | (sama) | Pilih `K001` lagi | DITOLAK: pendaftaran ganda |
| 2c | Admin Prodi > 11001 | Kelas kuliah > Ubah kelas K001, kapasitas `1` | Berhasil (peserta 1, sisa 0) |
| 2d | Mahasiswa > 25010002 | Isi KRS > `K001` | DITOLAK: kelas penuh |
| 3a | Mahasiswa > 25010001 | Lihat KHS > 20261 | STKOM43315 "Belum dinilai" |
| 3b | Mahasiswa > 25010002 | Lihat KHS > 20261 | K001 tidak muncul |
| 3c | Dosen > 0420037903 | Kelas yang saya ampu | K001 tidak muncul |
| 4 | Dosen > 0412058801 | Peserta kelas dan isi nilai > K001 > NIM 25010001 > `85` | A |
| 4b | Mahasiswa > 25010001 | Lihat KHS > 20261 | A, IPS 4,00, IPK 3,60 |
| 5 | Dosen > 0412058801 | K001 > NIM 25010001 > `75` | "diperbaiki dari 85 (A)" |
| 5b | Mahasiswa > 25010001 | Lihat KHS > 20261 | B, IPS 3,00, IPK 3,00; daftar peserta K001 tetap 1 orang |

Fitur tambahan (bagian F): **Mahasiswa > Batalkan KRS** membatalkan KRS yang nilainya masih kosong. Peserta berkurang dan kursi kembali tersedia.

## Struktur proyek

```
SiakadConsole/
  Program.cs                 menu 4 peran, memanggil controller
  Models/                    Prodi, Semester, MataKuliah, Dosen, Mahasiswa, KelasKuliah, Nilai
  Controllers/               satu controller per model (Nilai juga memegang KRS, penilaian, KHS, IPS, IPK)
  Data/DataStore.cs          koleksi List<T>, pencarian, semester aktif, data contoh
  Helpers/                   Masukan (input + validasi format), Tabel, Menu, Hasil, Format
```

Pola setiap controller: method `Tambah/Ubah/Hapus` membaca masukan, lalu memanggil method logika (`TambahProdi`, `UbahKelas`, `HapusMataKuliah`, ...) yang mengembalikan `Hasil` (berhasil atau ditolak, beserta pesan).
Perlindungan relasi ada di method `AlasanTidakBisaHapus` pada tiap controller.

## Relasi KelasKuliah dengan Nilai

- Satu objek `Nilai` = satu catatan KRS = pasangan `Nim` + `IdKelasKuliah`.
- `KelasKuliah.JumlahPeserta` selalu sama dengan jumlah `Nilai` untuk kelas itu: naik satu di `NilaiController.AmbilKrs`, turun satu di `BatalkanKrs`, tidak berubah di `IsiNilai`.
- Prodi pemilik kelas = `KodeProdi` milik mata kuliah kelas itu.
- `Nilai` menyalin KodeMataKuliah, NamaMataKuliah, dan SKS (sebagai string) saat KRS diambil; `NilaiAngka` dan `NilaiHuruf` dibiarkan kosong sampai dosen mengisinya.

## Perjalanan satu data (untuk dijelaskan saat demo)

1. Admin Prodi membuka kelas: `KelasKuliahController.BukaKelas` membuat `KelasKuliah` di semester aktif dengan `JumlahPeserta = 0`.
2. Mahasiswa memilih kelas: `NilaiController.AmbilKrs` memeriksa semester aktif, prodi, pendaftaran ganda, dan sisa kursi (berurutan). Jika lolos, objek `Nilai` ditambahkan dan `JumlahPeserta++`. Jika ditolak, tidak ada koleksi yang berubah.
3. Dosen mengisi nilai: `NilaiController.IsiNilai` memeriksa kelas milik dosen itu dan angka 0-100, lalu memperbarui `Nilai` yang sama dan menurunkan huruf lewat `HurufDariAngka`.
4. KHS: `NilaiController.TampilkanKhs` membaca `Nilai` mahasiswa pada semester pilihan (semester diambil dari `KelasKuliah`).
5. IPS dan IPK: `HitungIndeks` menjumlahkan SKS x bobot dan membaginya dengan total SKS dari catatan yang sudah dinilai.

## Aturan validasi singkat

| Data | Aturan |
|---|---|
| KodeProdi | tepat 5 digit, unik, tetap saat diubah |
| NIDN | tepat 10 digit, unik |
| NIM | 8-12 digit, unik; dua digit awal = angkatan |
| IdSemester | 3-10 huruf/angka, unik |
| KodeMataKuliah | 5-10 huruf/angka, unik |
| IdKelasKuliah | 3-10 huruf/angka, unik |
| Kapasitas | bilangan bulat 1-500; tidak boleh di bawah jumlah peserta |
| NilaiAngka | 0-100 (di luar itu ditolak) |

## Catatan

Kode ini ditulis tanpa kompiler .NET di lingkungan pembuatnya, jadi **jalankan `dotnet build` lebih dulu** dan perbaiki jika ada pesan error.
