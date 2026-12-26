using TKDK.Business.Interfaces;

namespace TKDK.Services
{
    public class DokumanDosyaService : IDokumanDosyaService
    {
        private readonly IWebHostEnvironment _environment;

        public DokumanDosyaService(
            IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        // PDF DOSYASINI KONTROL ET
        public async Task<string?> PdfKontrolEtAsync(
            IFormFile? dosya)
        {
            if (dosya == null || dosya.Length == 0)
                return "Lütfen bir PDF dosyası seçiniz.";

            if (dosya.Length > 10 * 1024 * 1024)
                return "PDF dosyası en fazla 10 MB olabilir.";

            string uzanti = Path.GetExtension(dosya.FileName);

            if (!uzanti.Equals(
                ".pdf",
                StringComparison.OrdinalIgnoreCase))
            {
                return "Yalnızca PDF dosyası yükleyebilirsiniz.";
            }

            using var stream = dosya.OpenReadStream();

            byte[] imza = new byte[5];

            int okunan = await stream.ReadAsync(
                imza, 0, imza.Length);

            if (okunan != 5 ||
                System.Text.Encoding.ASCII.GetString(imza) != "%PDF-")
            {
                return "Seçilen dosya geçerli bir PDF dosyası değil.";
            }

            return null;
        }

        // PDF DOSYASINI SUNUCUYA KAYDET
        public async Task<string> PdfKaydetAsync(IFormFile dosya)
        {
            string klasor = Path.Combine(
                _environment.WebRootPath,
                "dosyalar",
                "odemeler");

            Directory.CreateDirectory(klasor);

            string dosyaAdi = $"{Guid.NewGuid():N}.pdf";

            string tamYol = Path.Combine(klasor, dosyaAdi);

            using (var stream = new FileStream(
                tamYol,
                FileMode.CreateNew))
            {
                await dosya.CopyToAsync(stream);
            }

            return $"/dosyalar/odemeler/{dosyaAdi}";
        }

        // PDF DOSYASINI GÜVENLİ ŞEKİLDE SİL
        public void PdfSil(string? dosyaUrl)
        {
            if (string.IsNullOrWhiteSpace(dosyaUrl))
                return;

            const string klasorYolu = "/dosyalar/odemeler/";

            if (!dosyaUrl.StartsWith(
                klasorYolu,
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string dosyaAdi = Path.GetFileName(dosyaUrl);

            if (string.IsNullOrWhiteSpace(dosyaAdi))
                return;

            string tamYol = Path.Combine(
                _environment.WebRootPath,
                "dosyalar",
                "odemeler",
                dosyaAdi);

            if (File.Exists(tamYol))
            {
                File.Delete(tamYol);
            }
        }
    }
}

