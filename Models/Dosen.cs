using System;

namespace SiakadConsole.Models
{
    public class Dosen
    {
        public string Nidn { get; set; } = string.Empty;
        public string NamaLengkap { get; set; } = string.Empty;
        public string JenisKelamin { get; set; } = string.Empty;   // "L" atau "P"
        public DateTime TanggalLahir { get; set; }
        public string KodeProdi { get; set; } = string.Empty;
    }
}
