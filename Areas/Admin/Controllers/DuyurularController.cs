using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TKDK.Business.Interfaces;
using TKDK.DataAccess.Context;
using TKDK.Entity.Entities;

namespace TKDK.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class DuyurularController : Controller
    {
        private readonly IDuyuruService _duyuruService;

        public DuyurularController(IDuyuruService duyuruService)
        {
            _duyuruService = duyuruService;
        }

        // DUYURU LİSTESİ
        [Authorize(Policy = "Read")]
        [HttpGet]
        public IActionResult DuyuruIndex()
        {
            var duyurular = _duyuruService.GetAll();
            return View(duyurular);
        }

        // DUYURU EKLE - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult DuyuruEkle()
        {
            return View();
        }

        // DUYURU EKLE - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DuyuruEkle(Duyuru duyuru)
        {
            if (!ModelState.IsValid)
            {
                return View(duyuru);
            }

            _duyuruService.Add(duyuru);

            TempData["Basari"] = "Duyuru başarıyla kaydedildi.";

            return RedirectToAction(nameof(DuyuruEkle));
        }

        // DUYURU DETAY
        [Authorize(Policy = "Read")]
        [HttpGet]
        public IActionResult DuyuruDetay(int id)
        {
            var duyuru = _duyuruService.GetById(id);

            if (duyuru == null)
            {
                return NotFound();
            }

            return View(duyuru);
        }

        // DUYURU GÜNCELLE - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult DuyuruGuncelle(int id)
        {
            var duyuru = _duyuruService.GetById(id);

            if (duyuru == null)
                return NotFound();

            return View(duyuru);
        }

        // DUYURU GÜNCELLE - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DuyuruGuncelle(Duyuru duyuru)
        {
            if (!ModelState.IsValid)
            {
                return View(duyuru);
            }

            _duyuruService.Update(duyuru);

            TempData["Basari"] = "Duyuru başarıyla güncellendi.";

            return RedirectToAction(nameof(DuyuruIndex));
        }

        // DUYURU SİL - POST
        [Authorize(Policy = "Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DuyuruSil(int id)
        {
            var duyuru = _duyuruService.GetById(id);

            if (duyuru == null)
            {
                return NotFound();
            }

            _duyuruService.Delete(duyuru);

            return RedirectToAction(nameof(DuyuruIndex));
        }

        // İL DUYURULARI LİSTESİ
        [Authorize(Policy = "Read")]
        [HttpGet]
        public IActionResult IlDuyuruIndex()
        {
            var duyurular = _duyuruService
                .GetByKategori("IlDuyurulari")
                .OrderByDescending(x => x.Tarih)
                .ToList();

            return View(duyurular);
        }

        // İL DUYURUSU EKLE - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult IlDuyuruEkle()
        {
            return View(new Duyuru
            {
                Tarih = DateTime.Today,
                Saat = DateTime.Now.ToString("HH:mm"),
                Aktif = true,
                Kategori = "IlDuyurulari"
            });
        }

        // İL DUYURUSU EKLE - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IlDuyuruEkle(Duyuru model)
        {
            // Kategori kullanıcıdan değil, action üzerinden belirlenir.
            model.Kategori = "IlDuyurulari";

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _duyuruService.Add(model);

            TempData["Basari"] = "İl duyurusu başarıyla eklendi.";

            return RedirectToAction(nameof(IlDuyuruIndex));
        }

        // İL DUYURUSU DETAY
        [Authorize(Policy = "Read")]
        [HttpGet]
        public IActionResult IlDuyuruDetay(int id)
        {
            var duyuru = _duyuruService.GetById(id);

            if (duyuru == null || duyuru.Kategori != "IlDuyurulari")
            {
                return NotFound();
            }

            return View(duyuru);
        }

        // İL DUYURUSU GÜNCELLE - GET
        [Authorize(Policy = "Write")]
        [HttpGet]
        public IActionResult IlDuyuruGuncelle(int id)
        {
            var duyuru = _duyuruService.GetById(id);

            if (duyuru == null || duyuru.Kategori != "IlDuyurulari")
            {
                return NotFound();
            }

            return View(duyuru);
        }

        // İL DUYURUSU GÜNCELLE - POST
        [Authorize(Policy = "Write")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IlDuyuruGuncelle(Duyuru model)
        {
            var mevcutDuyuru = _duyuruService.GetById(model.Id);

            if (mevcutDuyuru == null ||
                mevcutDuyuru.Kategori != "IlDuyurulari")
            {
                return NotFound();
            }

            // Kayıt il duyurusu kategorisinde kalır.
            model.Kategori = "IlDuyurulari";

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Mevcut görüntülenme sayısını koru.
            model.Goruntulenme = mevcutDuyuru.Goruntulenme;

            _duyuruService.Update(model);

            TempData["Basari"] = "İl duyurusu başarıyla güncellendi.";

            return RedirectToAction(nameof(IlDuyuruIndex));
        }

        // İL DUYURUSU SİL - POST
        [Authorize(Policy = "Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IlDuyuruSil(int id)
        {
            var duyuru = _duyuruService.GetById(id);

            if (duyuru == null || duyuru.Kategori != "IlDuyurulari")
            {
                return NotFound();
            }

            _duyuruService.Delete(duyuru);

            TempData["Basari"] = "İl duyurusu başarıyla silindi.";

            return RedirectToAction(nameof(IlDuyuruIndex));
        }
    }
}
