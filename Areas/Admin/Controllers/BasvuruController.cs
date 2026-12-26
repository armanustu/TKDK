
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using TKDK.Business.Interfaces;
using TKDK.Entity.Entities;

namespace TKDK.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BasvuruController : Controller
    {
        private readonly ISozlesmeDokumaniService _sozlesmeService;
        private readonly IWebHostEnvironment _environment;

        public BasvuruController(
            ISozlesmeDokumaniService sozlesmeService,
            IWebHostEnvironment environment)
        {
            _sozlesmeService = sozlesmeService;
            _environment = environment;
        }

        // SÖZLEŞME LİSTESİ
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> SozlesmeIndex()
        {
            var belgeler = await _sozlesmeService.GetAllAsync();

            return View("SozlesmeIndex", belgeler
                .OrderBy(x => x.Sira)
                .ThenByDescending(x => x.YayinTarihi)
                .ToList());
        }

        // SÖZLEŞME DETAYI
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> SozlesmeDetay(int id)
        {
            var belge = await _sozlesmeService.GetByIdAsync(id);

            if (belge == null)
                return NotFound();

            return View("SozlesmeDetay", belge);
        }

        // YENİ SÖZLEŞME - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult SozlesmeEkle()
        {
            return View("SozlesmeEkle", new SozlesmeDokumani());
        }

        // YENİ SÖZLEŞME - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SozlesmeEkle(
            SozlesmeDokumani model,
            IFormFile? pdfDosyasi)
        {
            if (pdfDosyasi == null || pdfDosyasi.Length == 0)
            {
                ModelState.AddModelError(
                    "DosyaUrl", "Lütfen bir PDF dosyası seçin.");
            }
            else if (!PdfGecerliMi(pdfDosyasi))
            {
                ModelState.AddModelError(
                    "DosyaUrl", "Geçerli bir PDF dosyası seçin (en fazla 10 MB).");
            }

            if (!ModelState.IsValid)
                return View("SozlesmeEkle", model);

            string? dosyaUrl = null;

            try
            {
                dosyaUrl = await PdfKaydetAsync(pdfDosyasi!);
                model.DosyaUrl = dosyaUrl;
                model.YayinTarihi = DateTime.Now;

                await _sozlesmeService.AddAsync(model);

                TempData["Basarili"] = "Sözleşme dokümanı eklendi.";

                return RedirectToAction(nameof(SozlesmeIndex));
            }
            catch
            {
                if (dosyaUrl != null)
                    DosyaSil(dosyaUrl);

                ModelState.AddModelError(
                    string.Empty, "Kayıt sırasında bir hata oluştu.");

                return View("SozlesmeEkle", model);
            }
        }

        // SÖZLEŞME GÜNCELLE - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public async Task<IActionResult> SozlesmeGuncelle(int id)
        {
            var belge = await _sozlesmeService.GetByIdAsync(id);

            if (belge == null)
                return NotFound();

            return View("SozlesmeGuncelle", belge);
        }

        // SÖZLEŞME GÜNCELLE - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SozlesmeGuncelle(
            SozlesmeDokumani model,
            IFormFile? pdfDosyasi)
        {
            var mevcut = await _sozlesmeService.GetByIdAsync(model.Id);

            if (mevcut == null)
                return NotFound();

            if (pdfDosyasi != null && pdfDosyasi.Length > 0
                && !PdfGecerliMi(pdfDosyasi))
            {
                ModelState.AddModelError(
                    "DosyaUrl", "Geçerli bir PDF dosyası seçin (en fazla 10 MB).");
            }

            if (!ModelState.IsValid)
            {
                model.DosyaUrl = mevcut.DosyaUrl;
                model.YayinTarihi = mevcut.YayinTarihi;

                return View("SozlesmeGuncelle", model);
            }

            string eskiDosya = mevcut.DosyaUrl;
            string? yeniDosya = null;

            try
            {
                mevcut.Baslik = model.Baslik;
                mevcut.Aciklama = model.Aciklama;
                mevcut.Sira = model.Sira;
                mevcut.Aktif = model.Aktif;

                if (pdfDosyasi != null && pdfDosyasi.Length > 0)
                {
                    yeniDosya = await PdfKaydetAsync(pdfDosyasi);
                    mevcut.DosyaUrl = yeniDosya;
                }

                await _sozlesmeService.UpdateAsync(mevcut);

                if (yeniDosya != null)
                    DosyaSil(eskiDosya);

                TempData["Basarili"] = "Sözleşme dokümanı güncellendi.";

                return RedirectToAction(nameof(SozlesmeIndex));
            }
            catch
            {
                if (yeniDosya != null)
                    DosyaSil(yeniDosya);

                model.DosyaUrl = eskiDosya;
                model.YayinTarihi = mevcut.YayinTarihi;

                ModelState.AddModelError(
                    string.Empty, "Güncelleme sırasında bir hata oluştu.");

                return View("SozlesmeGuncelle", model);
            }
        }

        // SÖZLEŞME SİL - ONAY SAYFASI
        [Authorize(Policy = "Delete")]
        [HttpGet]
        public async Task<IActionResult> SozlesmeSil(int id)
        {
            var belge = await _sozlesmeService.GetByIdAsync(id);

            if (belge == null)
                return NotFound();

            return View("SozlesmeSil", belge);
        }

        // SÖZLEŞME SİL - POST
        [Authorize(Policy = "Delete")]
        [HttpPost]
        [ActionName("SozlesmeSil")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SozlesmeSilOnayla(int id)
        {
            var belge = await _sozlesmeService.GetByIdAsync(id);

            if (belge == null)
                return NotFound();

            try
            {
                await _sozlesmeService.DeleteAsync(belge);
                DosyaSil(belge.DosyaUrl);

                TempData["Basarili"] = "Sözleşme dokümanı silindi.";
            }
            catch
            {
                TempData["Hata"] = "Silme işlemi başarısız oldu.";
            }

            return RedirectToAction(nameof(SozlesmeIndex));
        }

        // PDF KAYDET
        private async Task<string> PdfKaydetAsync(IFormFile dosya)
        {
            const long maksimumBoyut = 10 * 1024 * 1024;

            if (dosya.Length == 0 || dosya.Length > maksimumBoyut)
                throw new InvalidOperationException("PDF boyutu geçersiz.");

            string klasor = Path.Combine(
                _environment.WebRootPath, "uploads", "sozlesme");

            Directory.CreateDirectory(klasor);

            string dosyaAdi = $"{Guid.NewGuid():N}.pdf";
            string tamYol = Path.Combine(klasor, dosyaAdi);

            await using var stream = new FileStream(
                tamYol, FileMode.CreateNew);

            await dosya.CopyToAsync(stream);

            return $"/uploads/sozlesme/{dosyaAdi}";
        }

        // PDF KONTROLÜ
        private static bool PdfGecerliMi(IFormFile dosya)
        {
            const long maksimumBoyut = 10 * 1024 * 1024;

            if (dosya.Length < 5 || dosya.Length > maksimumBoyut)
                return false;

            if (!string.Equals(
                Path.GetExtension(dosya.FileName),
                ".pdf",
                StringComparison.OrdinalIgnoreCase))
                return false;

            using var stream = dosya.OpenReadStream();
            byte[] imza = new byte[5];

            return stream.Read(imza, 0, 5) == 5
                && imza[0] == 0x25
                && imza[1] == 0x50
                && imza[2] == 0x44
                && imza[3] == 0x46
                && imza[4] == 0x2D;
        }

        // PDF DOSYASINI SİL
        private void DosyaSil(string? dosyaUrl)
        {
            const string onEk = "/uploads/sozlesme/";

            if (string.IsNullOrWhiteSpace(dosyaUrl)
                || !dosyaUrl.StartsWith(
                    onEk, StringComparison.OrdinalIgnoreCase))
                return;

            string dosyaAdi = dosyaUrl.Substring(onEk.Length);

            if (string.IsNullOrWhiteSpace(dosyaAdi)
                || dosyaAdi != Path.GetFileName(dosyaAdi))
                return;

            string tamYol = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "sozlesme",
                dosyaAdi);

            if (System.IO.File.Exists(tamYol))
                System.IO.File.Delete(tamYol);
        }
    }
}
