using TKDK.Business.Interfaces;
using TKDK.Entity.Enums;

namespace TKDK.Services
{
    public class ExcelDosyaService : IDosyaIslemService
    {
        private readonly IWebHostEnvironment _environment;

        public ExcelDosyaService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public DosyaTuru Tur => DosyaTuru.Excel;

        public async Task<string?> DosyaKontrolEtAsync(IFormFile? dosya)
        {
            if (dosya == null || dosya.Length == 0)
                return "Lütfen bir Excel dosyası seçiniz.";

            if (dosya.Length > 10 * 1024 * 1024)
                return "Excel dosyası en fazla 10 MB olabilir.";

            string uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();

            if (uzanti != ".xlsx")
                return "Yalnızca .xlsx uzantılı Excel dosyaları yüklenebilir.";

            return await Task.FromResult<string?>(null);
        }

        public async Task<string> DosyaKaydetAsync(IFormFile dosya)
        {
            string klasor = Path.Combine(
                _environment.WebRootPath,
                "dosyalar",
                "odemeler");

            Directory.CreateDirectory(klasor);

            string dosyaAdi = Guid.NewGuid().ToString("N") + ".xlsx";

            string tamYol = Path.Combine(klasor, dosyaAdi);

            using (var stream = new FileStream(tamYol, FileMode.Create))
            {
                await dosya.CopyToAsync(stream);
            }

            return "/dosyalar/odemeler/" + dosyaAdi;
        }

        public void DosyaSil(string? dosyaUrl)
        {
            if (string.IsNullOrWhiteSpace(dosyaUrl))
                return;

            if (!dosyaUrl.StartsWith(
                "/dosyalar/odemeler/",
                StringComparison.OrdinalIgnoreCase))
                return;

            string dosyaAdi = Path.GetFileName(dosyaUrl);

            string tamYol = Path.Combine(
                _environment.WebRootPath,
                "dosyalar",
                "odemeler",
                dosyaAdi);

            if (System.IO.File.Exists(tamYol))
                System.IO.File.Delete(tamYol);
        }
    }
}
