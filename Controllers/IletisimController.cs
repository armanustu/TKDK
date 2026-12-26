using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Entity.Entities;
using TKDK.Models;

namespace TKDK.Controllers
{
    public class IletisimController : Controller
    {
        private readonly IUyeBasvuruService _uyeBasvuruService;
        private readonly IWebHostEnvironment _environment;
        private UserManager<IdentityUser> _userManager;
        private readonly IIrtibatOfisiService _irtibatOfisiService;

        private readonly IIlKoordinatorluguService ilKoordinatorluguService;
        public IletisimController(IUyeBasvuruService uyeBasvuruService, IWebHostEnvironment environment, UserManager<IdentityUser> userManager, IIlKoordinatorluguService _ilKoordinatorluguService, IIrtibatOfisiService irtibatOfisiService)
        {
            _uyeBasvuruService = uyeBasvuruService;
            _environment = environment;
            _userManager = userManager;
            ilKoordinatorluguService = _ilKoordinatorluguService;
            _irtibatOfisiService = irtibatOfisiService;

        }
        [HttpGet]
        public IActionResult IlKoordinatorlukleri()
        {

            var liste = ilKoordinatorluguService.GetAll()
                .OrderBy(x => x.Sira)
                .ThenBy(x => x.Sehir)
                .ToList();

            return View(liste);
        }

    
        public IActionResult IrtibatOfisleri()
        {
            var model = _irtibatOfisiService
                .GetAll()
                .Where(x => x.Aktif)
                .OrderBy(x => x.Sira)
                .ToList();

            return View(model);
        }

        public IActionResult YardimMasasi()
        {
            return View();
        }
        public IActionResult GetYardimMasasiByreferansNo()
        {
            return View();
        }

        public IActionResult SoruSikayet()
        {
            return View();
        }
        public IActionResult YardimMasasiDegerlendirme()
        {
            return View();
        }

        [HttpGet]
        public IActionResult UyeOl()
        {
            return View();
        }

        // Üye Ol formunu işler.


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UyeOl(
            UyeOlViewModel model,
            IFormFile? dosya)
        {
            if (!ModelState.IsValid)
                return View(model);

            // TC kimlik numarasıyla daha önce hesap açılmış mı?
            var mevcutKullanici =
                await _userManager.FindByNameAsync(model.TcKimlikNo);

            if (mevcutKullanici != null)
            {
                ModelState.AddModelError(
                    nameof(model.TcKimlikNo),
                    "Bu TC kimlik numarasıyla daha önce hesap oluşturulmuş.");

                return View(model);
            }

            // E-posta başka bir hesaba ait mi?
            var mevcutEposta =
                await _userManager.FindByEmailAsync(model.EPosta);

            if (mevcutEposta != null)
            {
                ModelState.AddModelError(
                    nameof(model.EPosta),
                    "Bu e-posta adresiyle daha önce hesap oluşturulmuş.");

                return View(model);
            }

            // Dosya kontrolleri
            if (dosya == null || dosya.Length == 0)
            {
                ModelState.AddModelError(
                    "dosya", "Lütfen bir dosya seçin.");

                return View(model);
            }

            if (dosya.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    "dosya", "Dosya boyutu en fazla 5 MB olabilir.");

                return View(model);
            }

            string uzanti =
                Path.GetExtension(dosya.FileName).ToLowerInvariant();

            string[] izinliUzantilar =
            {
        ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx"
    };

            if (!izinliUzantilar.Contains(uzanti))
            {
                ModelState.AddModelError(
                    "dosya",
                    "Yalnızca PDF, JPG, PNG, DOC ve DOCX yüklenebilir.");

                return View(model);
            }

            string klasor = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "UyeBasvurulari");

            Directory.CreateDirectory(klasor);

            string yeniDosyaAdi = $"{Guid.NewGuid():N}{uzanti}";
            string tamDosyaYolu = Path.Combine(klasor, yeniDosyaAdi);

            IdentityUser? yeniKullanici = null;

            try
            {
                // 1. Önce Identity hesabını oluştur.
                yeniKullanici = new IdentityUser
                {
                    UserName = model.TcKimlikNo,
                    Email = model.EPosta,
                    PhoneNumber = model.Telefon
                };

                var sonuc = await _userManager.CreateAsync(
                    yeniKullanici,
                    model.Sifre);

                if (!sonuc.Succeeded)
                {
                    foreach (var hata in sonuc.Errors)
                    {
                        ModelState.AddModelError(
                            string.Empty, hata.Description);
                    }

                    return View(model);
                }

                // 2. Dosyayı sunucuya kaydet.
                await using (var stream = new FileStream(
                    tamDosyaYolu,
                    FileMode.CreateNew,
                    FileAccess.Write))
                {
                    await dosya.CopyToAsync(stream);
                }

                // 3. Başvuru bilgilerini UyeBasvuru tablosuna kaydet.
                model.DosyaUrl = $"UyeBasvurulari/{yeniDosyaAdi}";
                model.OlusturmaTarihi = DateTime.Now;

                await _uyeBasvuruService.EkleAsync(model);

                TempData["BasariliMesaj"] =
                    "Üyeliğiniz oluşturuldu. TC kimlik numaranız ve şifrenizle giriş yapabilirsiniz.";

                return RedirectToAction(nameof(UyeOl));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Üye kayıt hatası: {ex}");

                // Başvuru kaydedilemezse oluşturulan Identity hesabını temizle.
                if (yeniKullanici != null)
                {
                    var kayitliKullanici =
                        await _userManager.FindByIdAsync(yeniKullanici.Id);

                    if (kayitliKullanici != null)
                    {
                        await _userManager.DeleteAsync(kayitliKullanici);
                    }
                }

                if (System.IO.File.Exists(tamDosyaYolu))
                {
                    System.IO.File.Delete(tamDosyaYolu);
                }

                ModelState.AddModelError(
                    string.Empty,
                    "Kayıt sırasında bir hata oluştu. Bilgileri ve sistem kayıtlarını kontrol edip tekrar deneyiniz.");

                return View(model);
            }
        }




    }
}
