
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Entity.Entities;
//Bu controller'da artık bütün yönetim işlemleri ilgili policy ile korunuyor.policy ugulananlarda korunma bulunur
namespace TKDK.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class IletisimController : Controller
    {
        private readonly IIlKoordinatorluguService _ilKoordinatorluguService;
        private readonly IIrtibatOfisiService _irtibatOfisiService;

        public IletisimController(
            IIlKoordinatorluguService ilKoordinatorluguService,
            IIrtibatOfisiService irtibatOfisiService)
        {
            _ilKoordinatorluguService = ilKoordinatorluguService;
            _irtibatOfisiService = irtibatOfisiService;
        }

        // =========================================
        // İL KOORDİNATÖRLÜKLERİ
        // =========================================

        // Listeleme: Admin, Editor, Okuyucu
        [Authorize(Policy = "Read")]
        [HttpGet]
        public IActionResult IlKoordinatorlukleri()
        {
            var liste = _ilKoordinatorluguService.GetAll()
                .OrderBy(x => x.Sira)
                .ThenBy(x => x.Sehir)
                .ToList();

            return View(liste);
        }

        // Ekleme sayfası: Admin, Editor
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult IlKoordinatorluguEkle()
        {
            return View(new IlKoordinatorlugu
            {
                Aktif = true,
                Sira = 1
            });
        }

        // Ekleme işlemi: Admin, Editor
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IlKoordinatorluguEkle(IlKoordinatorlugu model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _ilKoordinatorluguService.Add(model);

            TempData["BasariliMesaj"] =
                "İl koordinatörlüğü başarıyla eklendi.";

            return RedirectToAction(nameof(IlKoordinatorlukleri));
        }

        // Detay: Admin, Editor, Okuyucu
        [Authorize(Policy = "Read")]
        [HttpGet]
        public IActionResult IlKoordinatorluguDetay(int id)
        {
            var kayit = _ilKoordinatorluguService.GetById(id);

            if (kayit == null)
                return NotFound();

            return View(kayit);
        }

        // Güncelleme sayfası: Admin, Editor
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult IlKoordinatorluguGuncelle(int id)
        {
            var kayit = _ilKoordinatorluguService.GetById(id);

            if (kayit == null)
                return NotFound();

            return View(kayit);
        }

        // Güncelleme işlemi: Admin, Editor
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IlKoordinatorluguGuncelle(
            int id,
            IlKoordinatorlugu model)
        {
            if (id != model.Id)
                return BadRequest();

            var mevcut = _ilKoordinatorluguService.GetById(id);

            if (mevcut == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            mevcut.Sehir = model.Sehir;
            mevcut.Telefon = model.Telefon;
            mevcut.Faks = model.Faks;
            mevcut.Adres = model.Adres;
            mevcut.WebSitesi = model.WebSitesi;
            mevcut.Sira = model.Sira;
            mevcut.Aktif = model.Aktif;

            _ilKoordinatorluguService.Update(mevcut);

            TempData["BasariliMesaj"] =
                "İl koordinatörlüğü başarıyla güncellendi.";

            return RedirectToAction(nameof(IlKoordinatorlukleri));
        }

        // Silme işlemi: Yalnızca Admin
        [Authorize(Policy = "Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("IlKoordinatorluguSil")]
        public IActionResult IlKoordinatorluguSil(int id)
        {
            var kayit = _ilKoordinatorluguService.GetById(id);

            if (kayit == null)
                return NotFound();

            _ilKoordinatorluguService.Delete(id);

            TempData["BasariliMesaj"] =
                "İl koordinatörlüğü kaydı silindi.";

            return RedirectToAction(nameof(IlKoordinatorlukleri));
        }

        // =========================================
        // İRTİBAT OFİSLERİ
        // =========================================

        // Listeleme: Admin, Editor, Okuyucu
        [Authorize(Policy = "Read")]
        [HttpGet]
        public IActionResult IrtibatOfisleri()
        {
            var model = _irtibatOfisiService
                .GetAll()
                .OrderBy(x => x.Sira)
                .ThenBy(x => x.Sehir)
                .ToList();

            return View(model);
        }

        // Ekleme sayfası: Admin, Editor
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult IrtibatOfisiEkle()
        {
            return View(new IrtibatOfisi
            {
                Aktif = true,
                Sira = 1
            });
        }

        // Ekleme işlemi: Admin, Editor
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IrtibatOfisiEkle(IrtibatOfisi model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _irtibatOfisiService.Add(model);

            TempData["BasariliMesaj"] =
                "İrtibat ofisi başarıyla eklendi.";

            return RedirectToAction(nameof(IrtibatOfisleri));
        }

        // Detay: Admin, Editor, Okuyucu
        [Authorize(Policy = "Read")]
        [HttpGet]
        public IActionResult IrtibatOfisiDetay(int id)
        {
            var kayit = _irtibatOfisiService.GetById(id);

            if (kayit == null)
                return NotFound();

            return View(kayit);
        }

        // Güncelleme sayfası: Admin, Editor
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult IrtibatOfisiGuncelle(int id)
        {
            var kayit = _irtibatOfisiService.GetById(id);

            if (kayit == null)
                return NotFound();

            return View(kayit);
        }

        // Güncelleme işlemi: Admin, Editor
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IrtibatOfisiGuncelle(
            int id,
            IrtibatOfisi model)
        {
            if (id != model.Id)
                return BadRequest();

            var mevcutKayit = _irtibatOfisiService.GetById(id);

            if (mevcutKayit == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            mevcutKayit.Sehir = model.Sehir;
            mevcutKayit.Telefon = model.Telefon;
            mevcutKayit.Faks = model.Faks;
            mevcutKayit.Adres = model.Adres;
            mevcutKayit.WebSitesi = model.WebSitesi;
            mevcutKayit.Sira = model.Sira;
            mevcutKayit.Aktif = model.Aktif;

            _irtibatOfisiService.Update(mevcutKayit);

            TempData["BasariliMesaj"] =
                "İrtibat ofisi başarıyla güncellendi.";

            return RedirectToAction(nameof(IrtibatOfisleri));
        }

        // Silme işlemi: Yalnızca Admin
        [Authorize(Policy = "Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IrtibatOfisiSil(int id)
        {
            var kayit = _irtibatOfisiService.GetById(id);

            if (kayit == null)
                return NotFound();

            _irtibatOfisiService.Delete(kayit);

            TempData["BasariliMesaj"] =
                "İrtibat ofisi başarıyla silindi.";

            return RedirectToAction(nameof(IrtibatOfisleri));
        }
    }
}
