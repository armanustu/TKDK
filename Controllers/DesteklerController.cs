using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Business.Services;
using TKDK.Entity.Entities;

namespace TKDK.Controllers
{
    public class DesteklerController : Controller
    {

        private readonly ITarimCevreIklimOrganikTarimService _tarimCevreIklimOrganikTarimService;
        private readonly ITarimBalikcilikUrunuService _urunService;
        private readonly ITarimsalIsletmeSektorService _sektorService;
        private readonly ICagriIlaniService _cagriIlaniService;
        private readonly ICagriRehberiService _cagriRehberiService;
        public DesteklerController(
          ITarimsalIsletmeSektorService sektorService, ITarimBalikcilikUrunuService urunService, ITarimCevreIklimOrganikTarimService tarimCevreIklimOrganikTarimService, ICagriIlaniService cagriIlaniService, ICagriRehberiService cagriRehberiService)
        {
            _sektorService = sektorService;
            _urunService = urunService;
            _tarimCevreIklimOrganikTarimService = tarimCevreIklimOrganikTarimService;
            _cagriIlaniService = cagriIlaniService;
            _cagriRehberiService = cagriRehberiService;
        }
      
        public async Task<IActionResult> TarimsalIsletmeler()
        {
            var sektorler =
                await _sektorService.GetAktifSektorlerAsync();

            return View(sektorler);
        }
        public async Task<IActionResult> TarimBalikcilikUrunleri()
        {
            var urunler = await _urunService.GetAktifUrunlerAsync();

            return View(urunler);
        }
        public IActionResult Protokol()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> TarimCevreIklimOrganikTarim()
        {
            var kayitlar = await _tarimCevreIklimOrganikTarimService.GetAktifAsync();

            var sayfa = kayitlar.FirstOrDefault();

            if (sayfa == null)
            {
                return NotFound("201 Nolu Tedbir sayfa içeriği bulunamadı.");
            }

            return View(sayfa);
        }



        public async Task<IActionResult> CagriIlanlariIndex()//CagrıiIlanlari sayfası action gibi değiştirilecek kontrol et
        {
            var ilanlar = await _cagriIlaniService.GetAktifAsync();

            return View(ilanlar);
        }


        public async Task<IActionResult> CagriRehberleriIndex()
        {
           var  CagriRehberi = await _cagriRehberiService.GetAktifAsync();
            return View(CagriRehberi);
        }

    }
}
