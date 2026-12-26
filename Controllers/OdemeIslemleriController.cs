using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;

namespace TKDK.Controllers
{
    public class OdemeIslemleriController : Controller
    {
        private readonly IOdemeDokumaniService _odemeDokumaniService;

        public OdemeIslemleriController(
            IOdemeDokumaniService odemeDokumaniService)
        {
            _odemeDokumaniService = odemeDokumaniService;
        }

        [HttpGet]
        public async Task<IActionResult> OdemeTalep()
        {
            var dokumanlar =
                await _odemeDokumaniService.AktifleriGetirAsync();

            return View(dokumanlar);
        }

        [HttpGet]
        public async Task<IActionResult> Detay(int id)
        {
            var dokuman =
                await _odemeDokumaniService.IdIleGetirAsync(id);

            if (dokuman == null || !dokuman.Aktif)
                return NotFound();

            return View(dokuman);
        }
    }
}
