
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Business.Services;
using TKDK.Entity.Entities;

namespace TKDK.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DesteklerController : Controller
    {
        private readonly ITarimsalIsletmeSektorService _sektorService;
        private readonly ITarimBalikcilikUrunuService _urunService;
        private readonly ICagriIlaniService _service;
        private readonly IProtokolService _protokolService;
        private readonly ICagriRehberiService _cagriRehberiService;
        private readonly ITarimCevreIklimOrganikTarimService _tarimCevreIklimOrganikTarimService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        private const long MaxPdfSize = 10 * 1024 * 1024;

        public DesteklerController(
            ITarimsalIsletmeSektorService sektorService,
            ITarimBalikcilikUrunuService urunService,
            IWebHostEnvironment webHostEnvironment,
            ITarimCevreIklimOrganikTarimService tarimCevreIklimOrganikTarimService,
            ICagriIlaniService service,
            IProtokolService protokolService,
            ICagriRehberiService cagriRehberiService)
        {
            _sektorService = sektorService;
            _urunService = urunService;
            _webHostEnvironment = webHostEnvironment;
            _tarimCevreIklimOrganikTarimService = tarimCevreIklimOrganikTarimService;
            _service = service;
            _protokolService = protokolService;
            _cagriRehberiService = cagriRehberiService;
        }

        // =========================================
        // ÇAĞRI İLANLARI
        // =========================================

        // Listeleme
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> CagriIlanlariIndex()
        {
            var cagriIlanlari = await _service.GetAllAsync();
            return View(cagriIlanlari);
        }

        // Ekleme - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult CagriIlanıEkle()
        {
            return View(new CagriIlani
            {
                YayinTarihi = DateTime.Today,
                Aktif = true
            });
        }

        // Ekleme - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CagriIlanıEkle(
            CagriIlani ilan,
            IFormFile? pdfDosyasi)
        {
            if (pdfDosyasi == null || pdfDosyasi.Length == 0)
            {
                ModelState.AddModelError(
                    "DosyaUrl",
                    "Lütfen bir PDF dosyası seçin.");
            }
            else
            {
                ValidatePdf(pdfDosyasi);
            }

            if (!ModelState.IsValid)
                return View(ilan);

            ilan.DosyaUrl = await SavePdfAsync(pdfDosyasi!);

            await _service.AddAsync(ilan);

            TempData["Basarili"] =
                "Başvuru çağrı ilanı başarıyla eklendi.";

            return RedirectToAction(nameof(CagriIlanlariIndex));
        }

        // Detay
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> CagriIlanDetay(int id)
        {
            var ilan = await _service.GetByIdAsync(id);

            if (ilan == null)
                return NotFound();

            return View(ilan);
        }

        // Güncelleme - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public async Task<IActionResult> CagriIlanGuncelle(int id)
        {
            var ilan = await _service.GetByIdAsync(id);

            if (ilan == null)
                return NotFound();

            return View(ilan);
        }

        // Güncelleme - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CagriIlanGuncelle(
            CagriIlani ilan,
            IFormFile? pdfDosyasi)
        {
            var mevcut = await _service.GetByIdAsync(ilan.Id);

            if (mevcut == null)
                return NotFound();

            ilan.DosyaUrl = mevcut.DosyaUrl;

            if (pdfDosyasi != null && pdfDosyasi.Length > 0)
                ValidatePdf(pdfDosyasi);

            if (!ModelState.IsValid)
                return View(ilan);

            if (pdfDosyasi != null && pdfDosyasi.Length > 0)
            {
                ilan.DosyaUrl = await SavePdfAsync(pdfDosyasi);
            }

            await _service.UpdateAsync(ilan);

            TempData["Basarili"] =
                "Başvuru çağrı ilanı başarıyla güncellendi.";

            return RedirectToAction(nameof(CagriIlanlariIndex));
        }

        // Silme - Onay sayfası
        [Authorize(Policy = "Delete")]
        [HttpGet]
        public async Task<IActionResult> CagriIlanSil(int id)
        {
            var ilan = await _service.GetByIdAsync(id);

            if (ilan == null)
                return NotFound();

            return View(ilan);
        }

        // Silme - POST
        [Authorize(Policy = "Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CagriIlanSil(int id, bool onay = true)
        {
            var ilan = await _service.GetByIdAsync(id);

            if (ilan == null)
                return NotFound();

            await _service.DeleteAsync(id);

            if (!string.IsNullOrWhiteSpace(ilan.DosyaUrl))
            {
                var dosyaAdi = Path.GetFileName(ilan.DosyaUrl);

                var klasor = Path.GetFullPath(
                    Path.Combine(
                        _webHostEnvironment.WebRootPath,
                        "dosyalar",
                        "cagri-ilanlari"));

                var dosyaYolu = Path.GetFullPath(
                    Path.Combine(klasor, dosyaAdi));

                if (dosyaYolu.StartsWith(
                        klasor + Path.DirectorySeparatorChar,
                        StringComparison.OrdinalIgnoreCase)
                    && System.IO.File.Exists(dosyaYolu))
                {
                    System.IO.File.Delete(dosyaYolu);
                }
            }

            TempData["Basarili"] = "Başvuru çağrı ilanı silindi.";

            return RedirectToAction(nameof(CagriIlanlariIndex));
        }

        // PDF kontrolü
        private void ValidatePdf(IFormFile dosya)
        {
            if (!string.Equals(
                    Path.GetExtension(dosya.FileName),
                    ".pdf",
                    StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    "DosyaUrl",
                    "Yalnızca PDF dosyası yükleyebilirsiniz.");
            }

            if (dosya.Length > MaxPdfSize)
            {
                ModelState.AddModelError(
                    "DosyaUrl",
                    "PDF dosyası en fazla 10 MB olabilir.");
            }
        }

        // PDF kaydetme
        private async Task<string> SavePdfAsync(IFormFile dosya)
        {
            var klasor = Path.Combine(
                _webHostEnvironment.WebRootPath,
                "dosyalar",
                "cagri-ilanlari");

            Directory.CreateDirectory(klasor);

            var dosyaAdi = $"{Guid.NewGuid():N}.pdf";
            var tamYol = Path.Combine(klasor, dosyaAdi);

            await using var stream = new FileStream(
                tamYol,
                FileMode.CreateNew);

            await dosya.CopyToAsync(stream);

            return $"/dosyalar/cagri-ilanlari/{dosyaAdi}";
        }

        // =========================================
        // PROTOKOL İŞLEMLERİ
        // =========================================

        // Listeleme
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> ProtokolIndex()
        {
            var protokoller = await _protokolService.GetAllAsync();
            return View(protokoller);
        }

        // Ekleme - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult ProtokolEkle()
        {
            return View();
        }

        // Ekleme - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProtokolEkle(Protokol protokol)
        {
            if (!ModelState.IsValid)
                return View(protokol);

            await _protokolService.AddAsync(protokol);

            TempData["Basarili"] = "Protokol kaydı başarıyla eklendi.";

            return RedirectToAction(nameof(ProtokolIndex));
        }

        // Detay
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> ProtokolDetay(int id)
        {
            var protokol = await _protokolService.GetByIdAsync(id);

            if (protokol == null)
                return NotFound();

            return View(protokol);
        }

        // Güncelleme - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public async Task<IActionResult> ProtokolGuncelle(int id)
        {
            var protokol = await _protokolService.GetByIdAsync(id);

            if (protokol == null)
                return NotFound();

            return View(protokol);
        }

        // Güncelleme - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProtokolGuncelle(
            int id,
            Protokol protokol)
        {
            if (id != protokol.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(protokol);

            var mevcutKayit = await _protokolService.GetByIdAsync(id);

            if (mevcutKayit == null)
                return NotFound();

            await _protokolService.UpdateAsync(protokol);

            TempData["Basarili"] = "Protokol kaydı başarıyla güncellendi.";

            return RedirectToAction(nameof(ProtokolIndex));
        }

        // Silme - GET
        [Authorize(Policy = "Delete")]
        [HttpGet]
        public async Task<IActionResult> ProtokolSil(int id)
        {
            var protokol = await _protokolService.GetByIdAsync(id);

            if (protokol == null)
                return NotFound();

            return View(protokol);
        }

        // Silme - POST
        [Authorize(Policy = "Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProtokolSil(int id, Protokol protokol)
        {
            var mevcutProtokol = await _protokolService.GetByIdAsync(id);

            if (mevcutProtokol == null)
                return NotFound();

            await _protokolService.DeleteAsync(id);

            TempData["Basarili"] = "Banka protokolü başarıyla silindi.";

            return RedirectToAction(nameof(ProtokolIndex));
        }

        // =========================================
        // TARIMSAL İŞLETME SEKTÖRLERİ
        // =========================================

        // Detay
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> Detay(int id)
        {
            var sektor = await _sektorService.GetByIdAsync(id);

            if (sektor == null)
                return NotFound();

            return View(sektor);
        }

        // Güncelleme - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public async Task<IActionResult> Guncelle(int id)
        {
            var sektor = await _sektorService.GetByIdAsync(id);

            if (sektor == null)
                return NotFound();

            return View(sektor);
        }

        // Güncelleme - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guncelle(
            TarimsalIsletmeSektor model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var mevcutSektor = await _sektorService.GetByIdAsync(model.Id);

            if (mevcutSektor == null)
                return NotFound();

            mevcutSektor.Baslik = model.Baslik;
            mevcutSektor.Sira = model.Sira;
            mevcutSektor.Aktif = model.Aktif;

            await _sektorService.UpdateAsync(mevcutSektor);

            return RedirectToAction("Index");
        }

        // Silme - Onay sayfası
        [Authorize(Policy = "Delete")]
        [HttpGet]
        public async Task<IActionResult> Sil(int id)
        {
            var sektor = await _sektorService.GetByIdAsync(id);

            if (sektor == null)
                return NotFound();

            return View(sektor);
        }

        // Silme - POST
        [Authorize(Policy = "Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SilOnayla(int id)
        {
            var sektor = await _sektorService.GetByIdAsync(id);

            if (sektor == null)
                return NotFound();

            await _sektorService.DeleteAsync(id);

            TempData["BasariliMesaj"] = "Sektör başarıyla silindi.";

            return RedirectToAction("Index");
        }

        // Ekleme - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        // Ekleme - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(TarimsalIsletmeSektor model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _sektorService.AddAsync(model);

            TempData["BasariliMesaj"] = "Sektör başarıyla kaydedildi.";

            return RedirectToAction("Index");
        }

        // =========================================
        // TARIM VE BALIKÇILIK ÜRÜNLERİ
        // =========================================

        // Ekleme - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult TarimBalikcilikUrunleriEkle()
        {
            var model = new TarimBalikcilikUrunu
            {
                Baslik = string.Empty,
                Aciklama = string.Empty,
                ResimUrl = string.Empty,
                Sira = 1,
                Aktif = true
            };

            return View(model);
        }

        // Detay
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> TarimBalikcilikUrunlerDetay(int id)
        {
            var urun = await _urunService.GetByIdAsync(id);

            if (urun == null)
            {
                TempData["HataMesaji"] = "Detayları görüntülenecek sektör bulunamadı.";
                return RedirectToAction(nameof(TarimBalikcilikUrunleriIndex));
            }

            return View(urun);
        }

        // Ekleme - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TarimBalikcilikUrunleriEkle(
            TarimBalikcilikUrunu model)
        {
            if (string.IsNullOrWhiteSpace(model.Baslik))
            {
                ModelState.AddModelError(
                    nameof(model.Baslik),
                    "Sektör başlığı boş bırakılamaz.");
            }

            if (model.Sira < 0)
            {
                ModelState.AddModelError(
                    nameof(model.Sira),
                    "Gösterim sırası negatif olamaz.");
            }

            if (!ModelState.IsValid)
                return View(model);

            model.Baslik = model.Baslik.Trim();
            model.Aciklama ??= string.Empty;
            model.ResimUrl ??= string.Empty;

            await _urunService.AddAsync(model);

            TempData["BasariliMesaj"] =
                "Yeni sektör başarıyla eklendi.";

            return RedirectToAction(nameof(TarimBalikcilikUrunleriIndex));
        }

        // Silme - GET
        [Authorize(Policy = "Delete")]
        [HttpGet]
        public async Task<IActionResult> TarimBalikcilikUrunleriSil(int id)
        {
            var urun = await _urunService.GetByIdAsync(id);

            if (urun == null)
                return NotFound();

            return View(urun);
        }

        // Silme - POST
        [Authorize(Policy = "Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TarimBalikcilikUrunleriSilOnayla(int id)
        {
            var urun = await _urunService.GetByIdAsync(id);

            if (urun == null)
            {
                TempData["HataMesaji"] = "Silinecek sektör bulunamadı.";
                return RedirectToAction(nameof(TarimBalikcilikUrunleriIndex));
            }

            await _urunService.DeleteAsync(id);

            TempData["BasariliMesaj"] = "Sektör başarıyla silindi.";

            return RedirectToAction(nameof(TarimBalikcilikUrunleriIndex));
        }

        // Listeleme
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> TarimBalikcilikUrunleriIndex()
        {
            var urunler = await _urunService.GetAllAsync();

            return View(urunler);
        }

        // Detay
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> TarimBalikcilikUrunleriDetay(int id)
        {
            var urun = await _urunService.GetByIdAsync(id);

            if (urun == null)
                return NotFound();

            return View(urun);
        }

        // Güncelleme - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public async Task<IActionResult> TarimBalikcilikUrunleriGuncelle(int id)
        {
            var urun = await _urunService.GetByIdAsync(id);

            if (urun == null)
            {
                TempData["HataMesaji"] = "Güncellenecek kayıt bulunamadı.";
                return RedirectToAction(nameof(TarimBalikcilikUrunleriIndex));
            }

            return View(urun);
        }

        // Güncelleme - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TarimBalikcilikUrunleriGuncelle(
            int id,
            TarimBalikcilikUrunu model,
            IFormFile? ResimDosyasi)
        {
            var mevcutUrun = await _urunService.GetByIdAsync(id);

            if (mevcutUrun == null)
            {
                TempData["HataMesaji"] = "Güncellenecek kayıt bulunamadı.";
                return RedirectToAction(nameof(TarimBalikcilikUrunleriIndex));
            }

            ModelState.Remove("ResimDosyasi");

            if (!ModelState.IsValid)
            {
                model.Id = id;
                model.ResimUrl = mevcutUrun.ResimUrl;
                return View(model);
            }

            string? yeniResimYolu = null;

            if (ResimDosyasi != null && ResimDosyasi.Length > 0)
            {
                const long maksimumBoyut = 5 * 1024 * 1024;

                var izinVerilenUzantilar = new[]
                {
                    ".jpg", ".jpeg", ".png", ".webp"
                };

                var uzanti = Path.GetExtension(ResimDosyasi.FileName)
                    .ToLowerInvariant();

                if (!izinVerilenUzantilar.Contains(uzanti))
                {
                    ModelState.AddModelError(
                        "ResimDosyasi",
                        "Yalnızca JPG, JPEG, PNG veya WEBP formatında resim yükleyebilirsiniz.");

                    model.Id = id;
                    model.ResimUrl = mevcutUrun.ResimUrl;
                    return View(model);
                }

                if (ResimDosyasi.Length > maksimumBoyut)
                {
                    ModelState.AddModelError(
                        "ResimDosyasi",
                        "Resim boyutu en fazla 5 MB olabilir.");

                    model.Id = id;
                    model.ResimUrl = mevcutUrun.ResimUrl;
                    return View(model);
                }

                var resimKlasoru = Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    "images",
                    "sektorler");

                Directory.CreateDirectory(resimKlasoru);

                var yeniDosyaAdi = $"{Guid.NewGuid():N}{uzanti}";
                var fizikselYol = Path.Combine(resimKlasoru, yeniDosyaAdi);

                try
                {
                    await using (var dosyaAkisi = new FileStream(
                        fizikselYol, FileMode.Create))
                    {
                        await ResimDosyasi.CopyToAsync(dosyaAkisi);
                    }

                    yeniResimYolu = $"/images/sektorler/{yeniDosyaAdi}";
                }
                catch
                {
                    TempData["HataMesaji"] = "Resim yüklenirken bir hata oluştu.";
                    model.Id = id;
                    model.ResimUrl = mevcutUrun.ResimUrl;
                    return View(model);
                }
            }

            mevcutUrun.Baslik = model.Baslik;
            mevcutUrun.Aciklama = model.Aciklama;
            mevcutUrun.Sira = model.Sira;
            mevcutUrun.Aktif = model.Aktif;

            if (!string.IsNullOrWhiteSpace(yeniResimYolu))
            {
                mevcutUrun.ResimUrl = yeniResimYolu;
            }

            try
            {
                await _urunService.UpdateAsync(mevcutUrun);

                if (!string.IsNullOrWhiteSpace(yeniResimYolu) &&
                    !string.IsNullOrWhiteSpace(model.ResimUrl) &&
                    model.ResimUrl.StartsWith(
                        "/images/sektorler/",
                        StringComparison.OrdinalIgnoreCase))
                {
                    var eskiFizikselYol = Path.Combine(
                        _webHostEnvironment.WebRootPath,
                        model.ResimUrl.TrimStart('/')
                            .Replace('/', Path.DirectorySeparatorChar));

                    if (System.IO.File.Exists(eskiFizikselYol) &&
                        !string.Equals(
                            eskiFizikselYol,
                            Path.Combine(
                                _webHostEnvironment.WebRootPath,
                                yeniResimYolu.TrimStart('/')
                                    .Replace('/', Path.DirectorySeparatorChar)),
                            StringComparison.OrdinalIgnoreCase))
                    {
                        System.IO.File.Delete(eskiFizikselYol);
                    }
                }

                TempData["BasariliMesaj"] = "Kayıt başarıyla güncellendi.";
                return RedirectToAction(nameof(TarimBalikcilikUrunleriIndex));
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(yeniResimYolu))
                {
                    var fizikselYol = Path.Combine(
                        _webHostEnvironment.WebRootPath,
                        yeniResimYolu.TrimStart('/')
                            .Replace('/', Path.DirectorySeparatorChar));

                    if (System.IO.File.Exists(fizikselYol))
                    {
                        System.IO.File.Delete(fizikselYol);
                    }
                }

                TempData["HataMesaji"] = "Kayıt güncellenirken bir hata oluştu.";
                model.Id = id;
                model.ResimUrl = mevcutUrun.ResimUrl;
                return View(model);
            }
        }

        // =========================================
        // TARIM-ÇEVRE-İKLİM-ORGANİK TARIM
        // =========================================

        // Listeleme
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> TarimCevreIklimOrganikTarimIndex()
        {
            var kayitlar =
                await _tarimCevreIklimOrganikTarimService.GetAllAsync();

            return View(
                "~/Areas/Admin/Views/Destekler/TarimCevreIklimOrganikTarimIndex.cshtml",
                kayitlar);
        }

        // Silme - GET
        [Authorize(Policy = "Delete")]
        [HttpGet]
        public async Task<IActionResult> TarimCevreIklimOrganikTarimSil(int id)
        {
            var kayit =
                await _tarimCevreIklimOrganikTarimService.GetByIdAsync(id);

            if (kayit == null)
                return NotFound();

            return View(
                "~/Areas/Admin/Views/Destekler/TarimCevreIklimOrganikTarimSil.cshtml",
                kayit);
        }

        // Silme - POST
        [Authorize(Policy = "Delete")]
        [HttpPost]
        [ActionName("TarimCevreIklimOrganikTarimSil")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TarimCevreIklimOrganikTarimSilOnayla(int id)
        {
            var kayit =
                await _tarimCevreIklimOrganikTarimService.GetByIdAsync(id);

            if (kayit == null)
            {
                TempData["Hata"] = "Silinecek kayıt bulunamadı.";
                return RedirectToAction(
                    nameof(TarimCevreIklimOrganikTarimIndex));
            }

            await _tarimCevreIklimOrganikTarimService.DeleteAsync(id);

            TempData["Basarili"] = "Silme işlemi başarılı.";

            return RedirectToAction(
                nameof(TarimCevreIklimOrganikTarimIndex));
        }

        // Detay
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> TarimCevreIklimOrganikTarimDetay(int id)
        {
            var kayit =
                await _tarimCevreIklimOrganikTarimService.GetByIdAsync(id);

            if (kayit == null)
                return NotFound();

            return View(
                "~/Areas/Admin/Views/Destekler/TarimCevreIklimOrganikTarimDetay.cshtml",
                kayit);
        }

        // Güncelleme - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public async Task<IActionResult> TarimCevreIklimOrganikTarimGuncelle(int id)
        {
            var kayit =
                await _tarimCevreIklimOrganikTarimService.GetByIdAsync(id);

            if (kayit == null)
                return NotFound();

            return View(
                "~/Areas/Admin/Views/Destekler/TarimCevreIklimOrganikTarimGuncelle.cshtml",
                kayit);
        }

        // Ekleme - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult TarimCevreIklimOrganikTarimEkle()
        {
            var model = new TarimCevreIklimOrganikTarim();

            return View(
                "~/Areas/Admin/Views/Destekler/TarimCevreIklimOrganikTarimEkle.cshtml",
                model);
        }

        // Ekleme - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TarimCevreIklimOrganikTarimEkle(
            TarimCevreIklimOrganikTarim model,
            IFormFile? ResimDosyasi)
        {
            if (string.IsNullOrWhiteSpace(model.SayfaBasligi))
            {
                ModelState.AddModelError(
                    nameof(model.SayfaBasligi),
                    "Sayfa başlığı boş bırakılamaz.");
            }

            if (model.Sira < 0)
            {
                ModelState.AddModelError(
                    nameof(model.Sira),
                    "Sıra değeri negatif olamaz.");
            }

            if (ResimDosyasi != null && ResimDosyasi.Length > 0)
            {
                var uzanti = Path.GetExtension(ResimDosyasi.FileName)
                    .ToLowerInvariant();

                var izinliUzantilar = new[]
                {
                    ".jpg", ".jpeg", ".png", ".webp"
                };

                if (!izinliUzantilar.Contains(uzanti))
                {
                    ModelState.AddModelError(
                        "ResimDosyasi",
                        "Yalnızca JPG, JPEG, PNG veya WEBP dosyası seçebilirsiniz.");
                }

                if (ResimDosyasi.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "ResimDosyasi",
                        "Görsel en fazla 5 MB olabilir.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(
                    "~/Areas/Admin/Views/Destekler/TarimCevreIklimOrganikTarimEkle.cshtml",
                    model);
            }

            if (ResimDosyasi != null && ResimDosyasi.Length > 0)
            {
                var webRoot = _webHostEnvironment.WebRootPath;

                if (string.IsNullOrWhiteSpace(webRoot))
                {
                    webRoot = Path.Combine(
                        _webHostEnvironment.ContentRootPath,
                        "wwwroot");
                }

                var klasor = Path.Combine(
                    webRoot,
                    "images",
                    "sektorler");

                Directory.CreateDirectory(klasor);

                var uzanti = Path.GetExtension(ResimDosyasi.FileName)
                    .ToLowerInvariant();

                var dosyaAdi = $"{Guid.NewGuid():N}{uzanti}";
                var tamYol = Path.Combine(klasor, dosyaAdi);

                await using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    await ResimDosyasi.CopyToAsync(stream);
                }

                model.ResimUrl = $"/images/sektorler/{dosyaAdi}";
            }
            else
            {
                model.ResimUrl = string.Empty;
            }

            await _tarimCevreIklimOrganikTarimService.AddAsync(model);

            TempData["Basarili"] = "Kayıt ekleme işlemi başarılı.";

            return RedirectToAction(
                nameof(TarimCevreIklimOrganikTarimIndex));
        }

        // Güncelleme - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TarimCevreIklimOrganikTarimGuncelle(
            int id,
            TarimCevreIklimOrganikTarim model,
            IFormFile? ResimDosyasi)
        {
            var mevcut =
                await _tarimCevreIklimOrganikTarimService.GetByIdAsync(id);

            if (mevcut == null)
                return NotFound();

            if (id != model.Id)
                return BadRequest();

            if (string.IsNullOrWhiteSpace(model.SayfaBasligi))
                ModelState.AddModelError(
                    nameof(model.SayfaBasligi),
                    "Sayfa başlığı boş bırakılamaz.");

            if (model.Sira < 0)
                ModelState.AddModelError(
                    nameof(model.Sira),
                    "Sıra değeri negatif olamaz.");

            string? yeniResimYolu = null;

            if (ResimDosyasi != null && ResimDosyasi.Length > 0)
            {
                var uzanti = Path.GetExtension(ResimDosyasi.FileName)
                    .ToLowerInvariant();

                var izinVerilenUzantilar = new[]
                {
                    ".jpg", ".jpeg", ".png", ".webp"
                };

                if (!izinVerilenUzantilar.Contains(uzanti))
                {
                    ModelState.AddModelError(
                        "ResimDosyasi",
                        "Yalnızca JPG, JPEG, PNG veya WEBP dosyaları yükleyebilirsiniz.");
                }

                if (ResimDosyasi.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "ResimDosyasi",
                        "Resim boyutu en fazla 5 MB olabilir.");
                }

                if (ModelState.IsValid)
                {
                    var klasor = Path.Combine(
                        _webHostEnvironment.WebRootPath,
                        "images",
                        "sektorler");

                    Directory.CreateDirectory(klasor);

                    var dosyaAdi = $"{Guid.NewGuid():N}{uzanti}";
                    var tamYol = Path.Combine(klasor, dosyaAdi);

                    await using (var stream = new FileStream(tamYol, FileMode.Create))
                    {
                        await ResimDosyasi.CopyToAsync(stream);
                    }

                    yeniResimYolu = $"/images/sektorler/{dosyaAdi}";
                }
            }

            if (!ModelState.IsValid)
            {
                model.ResimUrl = mevcut.ResimUrl;

                return View(
                    "~/Areas/Admin/Views/Destekler/TarimCevreIklimOrganikTarimGuncelle.cshtml",
                    model);
            }

            mevcut.SayfaEtiketi = model.SayfaEtiketi;
            mevcut.SayfaBasligi = model.SayfaBasligi;
            mevcut.GirisEtiketi = model.GirisEtiketi;
            mevcut.GirisBasligi = model.GirisBasligi;
            mevcut.GirisAciklamasi = model.GirisAciklamasi;

            mevcut.Bolum1Baslik = model.Bolum1Baslik;
            mevcut.Bolum1Aciklama = model.Bolum1Aciklama;
            mevcut.Bolum2Baslik = model.Bolum2Baslik;
            mevcut.Bolum2Aciklama = model.Bolum2Aciklama;
            mevcut.Bolum3Baslik = model.Bolum3Baslik;
            mevcut.Bolum3Aciklama = model.Bolum3Aciklama;

            mevcut.Sira = model.Sira;
            mevcut.Aktif = model.Aktif;

            if (!string.IsNullOrWhiteSpace(yeniResimYolu))
                mevcut.ResimUrl = yeniResimYolu;

            await _tarimCevreIklimOrganikTarimService.UpdateAsync(mevcut);

            TempData["Basarili"] = "Kayıt başarıyla güncellendi.";

            return RedirectToAction(
                nameof(TarimCevreIklimOrganikTarimIndex));
        }

        // =========================================
        // ÇAĞRI REHBERLERİ
        // =========================================

        // Listeleme
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> CagriRehberleriIndex()
        {
            var rehberler = await _cagriRehberiService.GetAllAsync();
            return View(rehberler);
        }

        // Detay
        [Authorize(Policy = "Read")]
        [HttpGet]
        public async Task<IActionResult> CagriRehberleriDetay(int id)
        {
            var rehber = await _cagriRehberiService.GetByIdAsync(id);

            if (rehber == null)
                return NotFound();

            return View(rehber);
        }

        // Güncelleme - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public async Task<IActionResult> CagriRehberleriGuncelle(int id)
        {
            var rehber = await _cagriRehberiService.GetByIdAsync(id);

            if (rehber == null)
                return NotFound();

            return View(rehber);
        }

        // Güncelleme - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CagriRehberleriGuncelle(
            CagriRehberi rehber,
            IFormFile? pdfDosyasi)
        {
            var mevcut = await _cagriRehberiService.GetByIdAsync(rehber.Id);

            if (mevcut == null)
                return NotFound();

            rehber.DosyaUrl = mevcut.DosyaUrl;

            if (pdfDosyasi != null && pdfDosyasi.Length > 0)
            {
                var uzanti = Path.GetExtension(pdfDosyasi.FileName);

                if (!string.Equals(
                        uzanti,
                        ".pdf",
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

                rehber.DosyaUrl =
                    $"/dosyalar/cagri-rehberleri/{dosyaAdi}";
            }

            if (!ModelState.IsValid)
                return View(rehber);

            await _cagriRehberiService.UpdateAsync(rehber);

            TempData["Basarili"] =
                "Başvuru rehberi başarıyla güncellendi.";

            return RedirectToAction(nameof(CagriRehberleriIndex));
        }

        // Silme - POST
        [Authorize(Policy = "Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CagriRehberleriSil(int id)
        {
            var rehber = await _cagriRehberiService.GetByIdAsync(id);

            if (rehber == null)
                return NotFound();

            await _cagriRehberiService.DeleteAsync(id);

            TempData["Basarili"] = "Başvuru rehberi silindi.";

            return RedirectToAction(nameof(CagriRehberleriIndex));
        }

        // Ekleme - GET
        [Authorize(Policy = "Write")]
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

        // Ekleme - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CagriRehberleriEkle(
            CagriRehberi rehber,
            IFormFile? pdfDosyasi)
        {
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
                        uzanti,
                        ".pdf",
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
                return View(rehber);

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

            rehber.DosyaUrl =
                $"/dosyalar/cagri-rehberleri/{dosyaAdi}";

            await _cagriRehberiService.AddAsync(rehber);

            TempData["Basarili"] =
                "Başvuru rehberi başarıyla eklendi.";

            return RedirectToAction(nameof(CagriRehberleriIndex));
        }
    }
}
