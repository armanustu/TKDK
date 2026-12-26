using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TKDK.Areas.Admin.Models;
//Bu controller'da artık bütün yönetim işlemleri ilgili policy ile korunuyor
namespace TKDK.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
       
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // =====================================
        // ADMIN GİRİŞ SAYFASI
        // =====================================

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AdminGiris()
        {
            return View();
        }

        // =====================================
        // ADMIN GİRİŞ İŞLEMİ
        // =====================================

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminGiris(
            AdminGirisViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            //KullanıcıAdı Rol olarak giriyor
            var user = await _userManager.FindByNameAsync(
                model.KullaniciAdi);

            // Kullanıcı yoksa veya Admin rolünde değilse giriş yapma.
            if (user == null ||
    !await _userManager.IsInRoleAsync(user, "Admin") &&
    !await _userManager.IsInRoleAsync(user, "Editor") &&
    !await _userManager.IsInRoleAsync(user, "Okuyucu"))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Kullanıcı adı veya şifre hatalı.");

                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Sifre,
                model.BeniHatirla,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard",
                    new { area = "Admin" });
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Çok fazla başarısız giriş yapıldı. Daha sonra tekrar deneyiniz.");
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Kullanıcı adı veya şifre hatalı.");
            }

            return View(model);
        }

        // =====================================
        // ADMIN ÇIKIŞ İŞLEMİ
        // =====================================

        [Authorize(Policy = "Read")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction(
                nameof(AdminGiris),
                "Account",
                new { area = "Admin" });
        }
    }
}

