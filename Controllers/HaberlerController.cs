using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Entity.Entities;
using TKDK.Models;

namespace TKDK.Controllers
{
    public class HaberlerController : Controller
    {

        private readonly IHaberService _haberService;
        public HaberlerController(IHaberService haberService)
        {

        _haberService=haberService;

        }
        [HttpGet]
        public IActionResult Index()
        {
            var haberler = _haberService.GetAll()
                .Where(x => x.Aktif)
                .OrderByDescending(x => x.Tarih)
                .ToList();

            return View(haberler);
        }
        [HttpGet]
        public IActionResult Detay(int id)
        {
            // Haberi veritabanından getir
            var haber = _haberService.GetById(id);

            // Haber yoksa veya yayında değilse
            if (haber == null || !haber.Aktif)
            {
                return NotFound();
            }

            // Veritabanındaki entity'yi detay ViewModel'ine aktar
            var model = new HaberDetayViewModel
            {
                Id = haber.Id,
                Tarih = haber.Tarih.ToString("dd.MM.yyyy"),
                Baslik = haber.Baslik,
                Icerik = haber.Icerik
            };

            // Detay partial view'ını döndür
            return PartialView("_HaberDetay", model);
        }



        [HttpGet]
        public IActionResult Guncelle(int id)
        {
            var haber = _haberService.GetById(id);

            if (haber == null)
                return NotFound();

            return View(haber);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guncelle(Haber haber)
        {
            if (!ModelState.IsValid)
                return View(haber);

            _haberService.Update(haber);

            return RedirectToAction(nameof(Index));
        }




    }
}
