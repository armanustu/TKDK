using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;

namespace TKDK.Controllers
{
    public class KurumsalController : Controller
    {
        private readonly IBaskanlikService _baskanlikService;
        private readonly IDuyuruService _duyuruService;
        private readonly IYonetimService _yonetimService;
        private readonly IBirimService _birimService;
        private readonly IMevzuatService _mevzuatService;
        private readonly IPolitikaBelgesiService _politikaBelgesiService;
        public KurumsalController(
    IBaskanlikService baskanlikService,
    IDuyuruService duyuruService, IYonetimService yonetimService, IBirimService birimService, IMevzuatService mevzuatService, IPolitikaBelgesiService politikaBelgesiService)
        {
            _baskanlikService = baskanlikService;
            _duyuruService = duyuruService;
            _yonetimService = yonetimService;
            _birimService = birimService;
            _mevzuatService = mevzuatService;
            _politikaBelgesiService = politikaBelgesiService;
        }

        public async Task<IActionResult> PolitikaBelgeleri()
        {
            var politikalar = await _politikaBelgesiService.GetAktifAsync();

            return View(politikalar);
        }
        public async Task<IActionResult> Birimler()
        {
            var birimler = await _birimService.GetAktifBirimlerAsync();

            return View(birimler);
        }

        public IActionResult Baskanlik()
        {

            var baskanlik = _baskanlikService.GetAktif();

            if (baskanlik == null)
            {
                return NotFound();
            }

            return View(baskanlik);
            
        }

        // Yönetim
        public IActionResult Yonetim()
        {
            var baskan = _baskanlikService.GetAktif();

            var yonetimler = _yonetimService.GetAll()
                .Where(x => x.Aktif)
                .ToList();

            ViewBag.Baskan = baskan;

            return View(yonetimler);
        }




        // Organizasyon Şeması
        public IActionResult Organizasyon()
        {
            return View();
        }

        // Mevzuat
        public async Task<IActionResult> Mevzuat()
        {
            var mevzuatlar = await _mevzuatService.GetAktifMevzuatlarAsync();

            return View(mevzuatlar);
        }

        // Politika Belgeleri
       
    }
}
