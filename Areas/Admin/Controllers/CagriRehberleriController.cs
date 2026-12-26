using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Entity.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
namespace TKDK.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CagriRehberleriController : Controller
    {
        private readonly ICagriRehberiService _service;

        public CagriRehberleriController(
            ICagriRehberiService service)
        {
            _service = service;
        }


        // LİSTELEME
        public async Task<IActionResult> CagriRehberleriIndex()
        {
            var rehberler = await _service.GetAllAsync();
            return View(rehberler);
        }

        // DETAY
        public async Task<IActionResult> CagriRehberleriDetay(int id)
        {
            var rehber = await _service.GetByIdAsync(id);

            if (rehber == null)
                return NotFound();

            return View(rehber);
        }

        // GÜNCELLE - Sayfayı aç
        [HttpGet]
        public async Task<IActionResult> CagriRehberleriGuncelle(int id)
        {
            var rehber = await _service.GetByIdAsync(id);

            if (rehber == null)
                return NotFound();

            return View(rehber);
        }

        // GÜNCELLE - Formu kaydet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CagriRehberleriGuncelle(
    CagriRehberi rehber,
    IFormFile? pdfDosyasi)
        {
            // Önce veritabanındaki mevcut kaydı bul.
            var mevcut = await _service.GetByIdAsync(rehber.Id);

            if (mevcut == null)
                return NotFound();

            // Formdan boş gelse bile mevcut PDF yolunu koru.
            rehber.DosyaUrl = mevcut.DosyaUrl;

            // Yeni PDF seçilmişse dosyayı doğrula ve yükle.
            if (pdfDosyasi != null && pdfDosyasi.Length > 0)
            {
                var uzanti = Path.GetExtension(pdfDosyasi.FileName);

                if (!string.Equals(
                        uzanti, ".pdf",
                        StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(
                        "DosyaUrl",
                        "Yalnızca PDF dosyası yükleyebilirsiniz.");
                }

                if (pdfDosyasi.Length > 10 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "DosyaUrl",
                        "PDF dosyası en fazla 10 MB olabilir.");
                }

                if (!ModelState.IsValid)
                    return View(rehber);

                var klasor = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "dosyalar",
                    "cagri-rehberleri");

                Directory.CreateDirectory(klasor);

                var dosyaAdi = $"{Guid.NewGuid():N}.pdf";
                var tamDosyaYolu = Path.Combine(klasor, dosyaAdi);

                await using (var stream = new FileStream(
                    tamDosyaYolu, FileMode.Create))
                {
                    await pdfDosyasi.CopyToAsync(stream);
                }

                // Yeni PDF'nin yolu veritabanına yazılacak.
                rehber.DosyaUrl =
                    $"/dosyalar/cagri-rehberleri/{dosyaAdi}";
            }

            if (!ModelState.IsValid)
                return View(rehber);

            await _service.UpdateAsync(rehber);

            TempData["Basarili"] =
                "Başvuru rehberi başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        // SİL
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CagriRehberleriSil(int id)
        {
            var rehber = await _service.GetByIdAsync(id);

            if (rehber == null)
                return NotFound();

            await _service.DeleteAsync(id);

            TempData["Basarili"] = "Başvuru rehberi silindi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult CagriRehberleriEkle()
        {
            var rehber = new CagriRehberi
            {
                YayinTarihi = DateTime.Today,
                Aktif = true,
                Sira = 1
            };

            return View(rehber);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CagriRehberleriEkle(
            CagriRehberi rehber,
            IFormFile? pdfDosyasi)
        {
            // PDF dosyası seçilmediyse hata ver.
            if (pdfDosyasi == null || pdfDosyasi.Length == 0)
            {
                ModelState.AddModelError(
                    "DosyaUrl",
                    "Lütfen yüklenecek PDF dosyasını seçin.");
            }
            else
            {
                string uzanti = Path.GetExtension(pdfDosyasi.FileName);

                if (!string.Equals(
                        uzanti, ".pdf",
                        StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(
                        "DosyaUrl",
                        "Yalnızca PDF dosyası yükleyebilirsiniz.");
                }

                if (pdfDosyasi.Length > 10 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "DosyaUrl",
                        "PDF dosyası en fazla 10 MB olabilir.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(rehber);
            }

            var klasor = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "dosyalar",
                "cagri-rehberleri");

            Directory.CreateDirectory(klasor);

            var dosyaAdi = $"{Guid.NewGuid():N}.pdf";
            var dosyaYolu = Path.Combine(klasor, dosyaAdi);

            await using (var stream = new FileStream(
                dosyaYolu, FileMode.Create))
            {
                await pdfDosyasi!.CopyToAsync(stream);
            }

            rehber.DosyaUrl = $"/dosyalar/cagri-rehberleri/{dosyaAdi}";

            await _service.AddAsync(rehber);

            TempData["Basarili"] =
                "Başvuru rehberi başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
