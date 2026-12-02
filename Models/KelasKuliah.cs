namespace SiakadConsole.Models
{
    public class KelasKuliah
    {
        public string IdKelasKuliah { get; set; } = string.Empty;
        public string IdSemester { get; set; } = string.Empty;
        public string KodeMataKuliah { get; set; } = string.Empty;       // KodeProdi mata kuliah = prodi pemilik kelas
        public string NidnDosenPengajar { get; set; } = string.Empty;
        public string NamaKelas { get; set; } = string.Empty;
        public int Kapasitas { get; set; }
        public int JumlahPeserta { get; set; }                           // selalu sama dengan jumlah Nilai untuk kelas ini
    }
}
