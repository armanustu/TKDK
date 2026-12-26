using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Entity.Entities;

namespace TKDK.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Route("Admin/Haberler")]
    public class HaberlerController : Controller
    {
        private readonly IHaberService _haberService;

        public HaberlerController(IHaberService haberService)
        {
            _haberService = haberService;
        }

        // GET: /Admin/Haberler
        [Authorize(Policy = "Read")]
        [HttpGet("Index")]
        public IActionResult Index()
        {
            var haberler = _haberService.GetAll()
                .OrderByDescending(x => x.Tarih)
                .ToList();

            return View(haberler);
        }

        // GET: /Admin/Haberler/Ekle
        [Authorize(Policy = "Write")]
        [HttpGet("Ekle")]
        public IActionResult Ekle()
        {
            return View(new Haber
            {
                Tarih = DateTime.Today,
                Aktif = true
            });
        }

        // POST: /Admin/Haberler/Ekle
        [Authorize(Policy = "Write")]
        [HttpPost("Ekle")]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(Haber haber)
        {
            if (!ModelState.IsValid)
                return View(haber);

            _haberService.Add(haber);

            TempData["BasariliMesaj"] = "Haber başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Haberler/Guncelle/5
        [Authorize(Policy = "Write")]
        [HttpGet("Guncelle/{id:int}")]
        public IActionResult Guncelle(int id)
        {
            var haber = _haberService.GetById(id);

            if (haber == null)
                return NotFound();

            return View(haber);
        }

        // POST: /Admin/Haberler/Guncelle/5
        [Authorize(Policy = "Write")]
        [HttpPost("Guncelle/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Guncelle(int id, Haber haber)
        {
            if (id != haber.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(haber);

            var mevcutHaber = _haberService.GetById(id);

            if (mevcutHaber == null)
                return NotFound();

            _haberService.Update(haber);

            TempData["BasariliMesaj"] = "Haber başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Haberler/Detay/5
        [Authorize(Policy = "Read")]
        [HttpGet("Detay/{id:int}")]
        public IActionResult Detay(int id)
        {
            var haber = _haberService.GetById(id);

            if (haber == null)
                return NotFound();

            return View(haber);
        }

        // POST: /Admin/Haberler/Sil/5
        [Authorize(Policy = "Delete")]
        [HttpPost("Sil/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            var haber = _haberService.GetById(id);

            if (haber == null)
                return NotFound();

            _haberService.Delete(id);

            TempData["BasariliMesaj"] = "Haber silindi.";

            return RedirectToAction(nameof(Index));
        }
    }

}
