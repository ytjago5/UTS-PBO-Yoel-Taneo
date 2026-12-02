namespace SiakadConsole.Models
{
    public class MataKuliah
    {
        public string KodeMataKuliah { get; set; } = string.Empty;
        public string NamaMataKuliah { get; set; } = string.Empty;
        public decimal Sks { get; set; }                           // boleh pecahan, mis. 2,5
        public string KodeProdi { get; set; } = string.Empty;      // prodi pemilik mata kuliah
    }
}
