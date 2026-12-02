namespace SiakadConsole.Models
{
    public class Mahasiswa
    {
        public string Nim { get; set; } = string.Empty;
        public string NamaLengkap { get; set; } = string.Empty;
        public string KodeProdi { get; set; } = string.Empty;
        public string NidnDosenPembimbing { get; set; } = string.Empty;

        // Dua digit awal NIM menandai tahun masuk, mis. 26 berarti angkatan 2026.
        public int Angkatan
        {
            get
            {
                if (Nim.Length >= 2 && int.TryParse(Nim.Substring(0, 2), out int duaDigit))
                {
                    return 2000 + duaDigit;
                }

                return 0;
            }
        }
    }
}
