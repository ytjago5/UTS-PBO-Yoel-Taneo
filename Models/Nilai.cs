namespace SiakadConsole.Models
{
    // Satu objek Nilai = satu catatan KRS (pasangan Nim + IdKelasKuliah).
    // Saat KRS diambil, NilaiAngka dan NilaiHuruf masih kosong; dosen mengisinya kemudian.
    public class Nilai
    {
        public string Nim { get; set; } = string.Empty;
        public string IdKelasKuliah { get; set; } = string.Empty;
        public string KodeMataKuliah { get; set; } = string.Empty;
        public string NamaMataKuliah { get; set; } = string.Empty;
        public string SksMatakuliah { get; set; } = string.Empty;        // string sesuai soal, mis. "3" atau "2.5"
        public decimal? NilaiAngka { get; set; }                         // null = belum dinilai
        public string NilaiHuruf { get; set; } = string.Empty;           // kosong = belum dinilai

        public bool SudahDinilai
        {
            get { return NilaiAngka.HasValue; }
        }
    }
}
