using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Models;

namespace TKDK.Controllers
{
    public class BasvuruController : Controller
    {

        private readonly IBasvuruService _basvuruService;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ISozlesmeDokumaniService _sozlesmeService;
        private readonly UserManager<IdentityUser> _userManager;
       
        public BasvuruController(IBasvuruService basvuruService, SignInManager<IdentityUser> signInManager, ISozlesmeDokumaniService sozlesmeService, UserManager<IdentityUser> userManager)
        {
            _basvuruService = basvuruService;
            _signInManager = signInManager;
            _sozlesmeService = sozlesmeService;
            _userManager = userManager;
        }


        //[HttpGet]
        //public IActionResult BireyselGiris()
        //{
        //    return View();
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> BireyselGiris(
        //    string tcKimlik,
        //    string sifre)
        //{
        //    if (string.IsNullOrWhiteSpace(tcKimlik) ||
        //        tcKimlik.Length != 11 ||
        //        !tcKimlik.All(char.IsDigit) ||
        //        string.IsNullOrWhiteSpace(sifre))
        //    {
        //        TempData["Hata"] = "Lütfen geçerli bilgileri giriniz.";
        //        return RedirectToAction(nameof(BireyselGiris));
        //    }

        //    // Gerçek kullanıcı doğrulaması burada yapılmalı.
        //    // Şifreyi düz metin olarak veritabanında saklama.

        //    TempData["Hata"] = "Giriş sistemi henüz yapılandırılmadı.";
        //    return RedirectToAction(nameof(BireyselGiris));
        //}






        [HttpGet]
        public IActionResult BireyselGiris()
        {
            return View(new BireyselGirisViewModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BireyselGiris(
            BireyselGirisViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Üye TC kimlik numarası, Admin kullanıcı adı ile giriş yapabilir.
            var user = await _userManager.FindByNameAsync(model.TcKimlik);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Kullanıcı adı veya şifre hatalı.");

                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
    model.TcKimlik,
    model.Sifre,
    model.BeniHatirla,
    lockoutOnFailure: true);

            if (result.Succeeded)
            {
                // Admin giriş yaptıysa yönetim paneline yönlendir.
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction(
                        "Index",
                        "Dashboard",
                        new { area = "Admin" });
                }

                // Diğer kullanıcılar ana sayfaya yönlendirilir.
                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Çok fazla başarısız giriş yapıldı. Lütfen daha sonra tekrar deneyiniz.");
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Kullanıcı adı veya şifre hatalı.");
            }

            return View(model);
        }







        // Sözleşme İşlemleri
        [HttpGet]
        public async Task<IActionResult> SozlesmeIslemleri()
        {
            var sozlesmeler = await _sozlesmeService.GetAllAsync();

            return View(sozlesmeler);
        }


        [HttpPost]
        public IActionResult OnlineBasvuru(string tcKimlik, string sifre)
        {
            // Şimdilik demo. Gerçek giriş işlemi daha sonra servis/kimlik doğrulama
            // katmanına bağlanabilir.
            return View();
        }
    }
}

