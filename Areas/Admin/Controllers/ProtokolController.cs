using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Entity.Entities;

namespace TKDK.Areas.Admin.Controllers
{
    public class ProtokolController : Controller
    {
        public IActionResult ProtokolIndex()
        {
            return View();
        }

        [Area("Admin")]
        public class DesteklerController : Controller
        {
            private readonly IProtokolService _protokolService;

            public DesteklerController(IProtokolService protokolService)
            {
                _protokolService = protokolService;
            }

            // PROTOKOL LİSTELEME
            public async Task<IActionResult> ProtokolIndex()
            {
                var protokoller = await _protokolService.GetAllAsync();
                return View(protokoller);
            }

            // PROTOKOL EKLE - GET
            [HttpGet]
            public IActionResult ProtokolEkle()
            {
                return View();
            }

            // PROTOKOL EKLE - POST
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

            // PROTOKOL DETAY
            [HttpGet]
            public async Task<IActionResult> ProtokolDetay(int id)
            {
                var protokol = await _protokolService.GetByIdAsync(id);

                if (protokol == null)
                    return NotFound();

                return View(protokol);
            }

            // PROTOKOL GÜNCELLE - GET
            [HttpGet]
            public async Task<IActionResult> ProtokolGuncelle(int id)
            {
                var protokol = await _protokolService.GetByIdAsync(id);

                if (protokol == null)
                    return NotFound();

                return View(protokol);
            }

            // PROTOKOL GÜNCELLE - POST
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> ProtokolGuncelle(
       int id, Protokol protokol)
            {
                if (id != protokol.Id)
                    return BadRequest();

                if (!ModelState.IsValid)
                    return View(protokol);

                await _protokolService.UpdateAsync(protokol);

                TempData["Basarili"] =
                    "Banka protokolü başarıyla güncellendi.";

                return RedirectToAction(nameof(ProtokolIndex));
            }
        }




    }
}
