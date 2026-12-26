
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Business.Services;
using TKDK.Entity.Entities;
using TKDK.Entity.Enums;
namespace TKDK.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OdemeDokumanlariController : Controller
    {
        private readonly IOdemeDokumaniService _odemeDokumaniService;
        private readonly IDosyaIslemServiceFactory _dosyaIslemServiceFactory;

        // Factory üzerinden PDF servisini seçiyoruz.
        private IDosyaIslemService PdfServisi =>_dosyaIslemServiceFactory.Getir(DosyaTuru.Pdf);
        private IDosyaIslemService ExcelServisi =>_dosyaIslemServiceFactory.Getir(DosyaTuru.Excel);
        public OdemeDokumanlariController(
            IOdemeDokumaniService odemeDokumaniService,
            IDosyaIslemServiceFactory dosyaIslemServiceFactory)
        {
            _odemeDokumaniService = odemeDokumaniService;
            _dosyaIslemServiceFactory = dosyaIslemServiceFactory;
        }





        private IDosyaIslemService? DosyaServisiGetir(IFormFile? dosya)//Buraya pdf yada excel uzantılı dosya gelir sonuc olarak PdfSevisi ya ExcelServisi olarak geri döndürürür PdfServisi ve ExcelServiside IDosyaIslemService metodları içerir 
        {
            if (dosya == null || dosya.Length == 0)
                return null;

            string uzanti = Path.GetExtension(dosya.FileName)
                .ToLowerInvariant();

            return uzanti switch
            {
                ".pdf" => PdfServisi,
                ".xlsx" => ExcelServisi,
                _ => null
            };
        }


        // TÜM DOKÜMANLARI LİSTELE
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var dokumanlar =
                await _odemeDokumaniService.TumunuGetirAsync();

            return View(dokumanlar);
        }

        // DOKÜMAN DETAYI
        [HttpGet]
        public async Task<IActionResult> Detay(int id)
        {
            var dokuman =
                await _odemeDokumaniService.IdIleGetirAsync(id);

            if (dokuman == null)
                return NotFound();

            return View(dokuman);
        }

        // YENİ DOKÜMAN EKLEME SAYFASI
        [HttpGet]
        public IActionResult Ekle()
        {
            return View(new OdemeDokumani());
        }

        // YENİ DOKÜMAN KAYDET

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(
            OdemeDokumani model,
            IFormFile? dosya)
        {
            var dosyaServisi = DosyaServisiGetir(dosya);//Dosya türünü alır yani dosyayı alır.Aynı zamanda DosyaServisiGetir sonuçta IDosyaIslemService metodlarını içerirki dosyaServisi DosyaKontrolEtAsync,DosyaKaydetAsync,DosyaSil metodlarını içerir

            if (dosyaServisi == null)
            {
                ModelState.AddModelError(
                    "",
                    "Lütfen PDF veya Excel (.xlsx) dosyası seçiniz.");

                return View(model);
            }

            var dosyaHatasi =
                await dosyaServisi.DosyaKontrolEtAsync(dosya);

            if (dosyaHatasi != null)
            {
                ModelState.AddModelError("", dosyaHatasi);
                return View(model);
            }

            ModelState.Remove(nameof(model.DosyaUrl));

            if (!ModelState.IsValid)
                return View(model);

            model.DosyaUrl =
                await dosyaServisi.DosyaKaydetAsync(dosya!);

            try
            {
                await _odemeDokumaniService.EkleAsync(model);
            }
            catch
            {
                dosyaServisi.DosyaSil(model.DosyaUrl);
                throw;
            }

            TempData["Basarili"] =
                "Ödeme dokümanı başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }


        // GÜNCELLEME SAYFASI
        [HttpGet]
        public async Task<IActionResult> Guncelle(int id)
        {
            var dokuman =
                await _odemeDokumaniService.IdIleGetirAsync(id);

            if (dokuman == null)
                return NotFound();

            return View(dokuman);
        }

        private IDosyaIslemService? DosyaServisiUzantidanGetir(
      string? dosyaUrl)
        {
            if (string.IsNullOrWhiteSpace(dosyaUrl))
                return null;

            string uzanti =
                Path.GetExtension(dosyaUrl).ToLowerInvariant();

            return uzanti switch
            {
                ".pdf" => PdfServisi,
                ".xlsx" => ExcelServisi,
                _ => null
            };
        }
        // GÜNCELLEMEYİ KAYDET
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guncelle(
    int id,
    OdemeDokumani model,
    IFormFile? dosya)
        {
            if (id != model.Id)
                return BadRequest();

            var mevcut =
                await _odemeDokumaniService.IdIleGetirAsync(id);

            if (mevcut == null)
                return NotFound();

            // Mevcut dosya yolunu koruyoruz.
            model.DosyaUrl = mevcut.DosyaUrl;
            ModelState.Remove(nameof(model.DosyaUrl));

            IDosyaIslemService? dosyaServisi = null;

            // Yeni dosya seçilmişse uygun servisi bul.
            if (dosya != null && dosya.Length > 0)
            {
                dosyaServisi = DosyaServisiGetir(dosya);

                if (dosyaServisi == null)
                {
                    ModelState.AddModelError(
                        "",
                        "Lütfen PDF veya Excel (.xlsx) dosyası seçiniz.");
                }
                else
                {
                    var dosyaHatasi =
                        await dosyaServisi.DosyaKontrolEtAsync(dosya);

                    if (dosyaHatasi != null)
                        ModelState.AddModelError("", dosyaHatasi);
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            string eskiDosyaUrl = mevcut.DosyaUrl;
            string? yeniDosyaUrl = null;

            // Yeni dosyayı kaydet.
            if (dosyaServisi != null)
            {
                yeniDosyaUrl =
                    await dosyaServisi.DosyaKaydetAsync(dosya!);
            }

            mevcut.Baslik = model.Baslik;
            mevcut.Aciklama = model.Aciklama;
            mevcut.Kategori = model.Kategori;
            mevcut.Aktif = model.Aktif;
            mevcut.Sira = model.Sira;

            if (yeniDosyaUrl != null)
                mevcut.DosyaUrl = yeniDosyaUrl;

            try
            {
                await _odemeDokumaniService.GuncelleAsync(mevcut);
            }
            catch
            {
                // Veritabanı işlemi başarısız olursa yeni dosyayı sil.
                if (yeniDosyaUrl != null)
                    dosyaServisi!.DosyaSil(yeniDosyaUrl);

                throw;
            }

            // Veritabanı güncellemesi başarılıysa eski dosyayı sil.
            if (yeniDosyaUrl != null)
            {
                var eskiDosyaServisi =
                    DosyaServisiUzantidanGetir(eskiDosyaUrl);

                eskiDosyaServisi?.DosyaSil(eskiDosyaUrl);
            }

            TempData["Basarili"] =
                "Ödeme dokümanı başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        // SİLME ONAY SAYFASI
        [HttpGet]
        public async Task<IActionResult> Sil(int id)
        {
            var dokuman =
                await _odemeDokumaniService.IdIleGetirAsync(id);

            if (dokuman == null)
                return NotFound();

            return View(dokuman);
        }

        // SİLME İŞLEMİ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SilOnayla(int id)
        {
            var dokuman =
                await _odemeDokumaniService.IdIleGetirAsync(id);

            if (dokuman == null)
                return NotFound();

            string dosyaUrl = dokuman.DosyaUrl;

            await _odemeDokumaniService.SilAsync(id);

            PdfServisi.DosyaSil(dosyaUrl);

            TempData["Basarili"] =
                "Ödeme dokümanı başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }
    }

}
