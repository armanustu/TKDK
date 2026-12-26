using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TKDK.Areas.Admin.Models;
using TKDK.Business.Interfaces;
using TKDK.Entity.Entities;
//using TKDK.Areas.Admin.Models;
//using global::TKDK.Business.Interfaces;
//using global::TKDK.Entity.Entities;



namespace TKDK.Areas.Admin.Controllers
    {
        [Area("Admin")]
        [Authorize(Policy = "ManageUsers")]
        public class KullaniciController : Controller
        {
            private readonly UserManager<IdentityUser> _userManager;
            private readonly RoleManager<IdentityRole> _roleManager;
            private readonly ILogger<KullaniciController> _logger;
            private readonly IAuditLogService _auditLogService;

            public KullaniciController(
                UserManager<IdentityUser> userManager,
                RoleManager<IdentityRole> roleManager,
                ILogger<KullaniciController> logger,
                IAuditLogService auditLogService)
            {
                _userManager = userManager;
                _roleManager = roleManager;
                _logger = logger;
                _auditLogService = auditLogService;
            }

            // AUDIT LOG KAYIT METODU

            private void AuditKaydiEkle(
                string? etkilenenKullaniciId,
                string islem,
                string aciklama)
            {
                var auditLog = new AuditLog
                {
                    YapanKullaniciId = _userManager.GetUserId(User) ?? "Bilinmiyor",
                    EtkilenenKullaniciId = etkilenenKullaniciId,
                    Islem = islem,
                    Aciklama = aciklama,
                    Tarih = DateTime.Now
                };

                _auditLogService.Add(auditLog);
            }

            // KULLANICI LİSTELEME

            [HttpGet]
            public async Task<IActionResult> Index()
            {
                var users = await _userManager.Users
                    .OrderBy(x => x.UserName)
                    .ToListAsync();

                var model = new List<KullaniciListeViewModel>();

                foreach (var user in users)
                {
                    bool admin = await _userManager.IsInRoleAsync(user, "Admin");
                    bool editor = await _userManager.IsInRoleAsync(user, "Editor");
                    bool okuyucu = await _userManager.IsInRoleAsync(user, "Okuyucu");

                    if (!admin && !editor && !okuyucu)
                        continue;

                    var kilitli = user.LockoutEnd == DateTimeOffset.MaxValue;

                    model.Add(new KullaniciListeViewModel
                    {
                        Id = user.Id,
                        KullaniciAdi = user.UserName,
                        Email = user.Email,
                        Rol = admin ? "Admin" : editor ? "Editor" : "Okuyucu",
                        Kilitli = kilitli
                    });
                }

                _logger.LogInformation(
                    "Kullanıcı yönetimi listesi görüntülendi. Listelenen kullanıcı sayısı: {UserCount}",
                    model.Count);

                return View(model);
            }

            // KULLANICI EKLEME SAYFASI

            [HttpGet]
            public IActionResult Ekle()
            {
                return View(new KullaniciEkleViewModel());
            }

            // KULLANICI EKLEME İŞLEMİ

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Ekle(KullaniciEkleViewModel model)
            {
                if (model.Rol != "Editor" && model.Rol != "Okuyucu")
                {
                    ModelState.AddModelError(
                        nameof(model.Rol),
                        "Geçersiz kullanıcı rolü.");
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning(
                        "Kullanıcı ekleme formu geçersiz gönderildi.");

                    return View(model);
                }

                var mevcutKullanici =
                    await _userManager.FindByNameAsync(model.KullaniciAdi);

                if (mevcutKullanici != null)
                {
                    _logger.LogWarning(
                        "Kullanıcı oluşturulamadı. Kullanıcı adı zaten mevcut.");

                    ModelState.AddModelError(
                        nameof(model.KullaniciAdi),
                        "Bu kullanıcı adı zaten kullanılıyor.");

                    return View(model);
                }

                var mevcutEmail =
                    await _userManager.FindByEmailAsync(model.Email);

                if (mevcutEmail != null)
                {
                    _logger.LogWarning(
                        "Kullanıcı oluşturulamadı. E-posta adresi zaten mevcut.");

                    ModelState.AddModelError(
                        nameof(model.Email),
                        "Bu e-posta adresi zaten kullanılıyor.");

                    return View(model);
                }

                if (!await _roleManager.RoleExistsAsync(model.Rol))
                {
                    _logger.LogWarning(
                        "Kullanıcı oluşturulamadı. Rol sistemde bulunamadı: {Role}",
                        model.Rol);

                    ModelState.AddModelError(
                        nameof(model.Rol),
                        "Seçilen rol sistemde bulunamadı.");

                    return View(model);
                }

                var user = new IdentityUser
                {
                    UserName = model.KullaniciAdi,
                    Email = model.Email,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(
                    user,
                    model.Sifre);

                if (!result.Succeeded)
                {
                    _logger.LogWarning(
                        "Kullanıcı oluşturulamadı. Hata sayısı: {ErrorCount}",
                        result.Errors.Count());

                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }

                var roleResult = await _userManager.AddToRoleAsync(
                    user,
                    model.Rol);

                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);

                    _logger.LogError(
                        "Kullanıcıya rol atanamadı. Kullanıcı ID: {UserId}, Rol: {Role}",
                        user.Id,
                        model.Rol);

                    foreach (var error in roleResult.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }

                _logger.LogInformation(
                    "Yeni kullanıcı oluşturuldu. Kullanıcı ID: {UserId}, Rol: {Role}",
                    user.Id,
                    model.Rol);

                AuditKaydiEkle(
                    user.Id,
                    "Kullanıcı Oluşturma",
                    $"Yeni kullanıcı oluşturuldu. Kullanıcı adı: {user.UserName}, Rol: {model.Rol}");

                TempData["BasariliMesaj"] =
                    "Kullanıcı başarıyla oluşturuldu.";

                return RedirectToAction(nameof(Index));
            }

            // ROL DEĞİŞTİRME SAYFASI

            [HttpGet]
            public async Task<IActionResult> RolDegistir(string id)
            {
                if (string.IsNullOrEmpty(id))
                    return NotFound();

                var user = await _userManager.FindByIdAsync(id);

                if (user == null)
                    return NotFound();

                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    _logger.LogWarning(
                        "Admin kullanıcısının rol değiştirme isteği engellendi.");

                    return Forbid();
                }

                var editor = await _userManager.IsInRoleAsync(user, "Editor");
                var okuyucu = await _userManager.IsInRoleAsync(user, "Okuyucu");

                if (!editor && !okuyucu)
                    return Forbid();

                var model = new KullaniciRolViewModel
                {
                    Id = user.Id,
                    Rol = editor ? "Editor" : "Okuyucu"
                };

                return View(model);
            }

            // ROL DEĞİŞTİRME İŞLEMİ

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> RolDegistir(
                KullaniciRolViewModel model)
            {
                if (model.Rol != "Editor" && model.Rol != "Okuyucu")
                {
                    ModelState.AddModelError(
                        nameof(model.Rol),
                        "Geçersiz rol seçimi.");
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning(
                        "Rol değiştirme formu geçersiz gönderildi.");

                    return View(model);
                }

                var user = await _userManager.FindByIdAsync(model.Id);

                if (user == null)
                    return NotFound();

                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return Forbid();

                var mevcutRoller = await _userManager.GetRolesAsync(user);

                if (!mevcutRoller.Contains("Editor") &&
                    !mevcutRoller.Contains("Okuyucu"))
                    return Forbid();

                if (!await _roleManager.RoleExistsAsync(model.Rol))
                {
                    ModelState.AddModelError("", "Seçilen rol bulunamadı.");
                    return View(model);
                }

                var personelRolleri = mevcutRoller
                    .Where(r => r == "Editor" || r == "Okuyucu")
                    .ToList();

                if (personelRolleri.Contains(model.Rol) &&
                    personelRolleri.Count == 1)
                {
                    _logger.LogInformation(
                        "Rol değiştirme yapılmadı. Kullanıcının rolü zaten {Role}.",
                        model.Rol);

                    TempData["BasariliMesaj"] =
                        "Kullanıcının rolü zaten seçilen rol.";

                    return RedirectToAction(nameof(Index));
                }

                var eskiRol = string.Join(", ", personelRolleri);

                var silmeSonucu = await _userManager.RemoveFromRolesAsync(
                    user,
                    personelRolleri);

                if (!silmeSonucu.Succeeded)
                {
                    _logger.LogError(
                        "Kullanıcının mevcut rolü kaldırılamadı. Kullanıcı ID: {UserId}",
                        user.Id);

                    foreach (var error in silmeSonucu.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }

                var eklemeSonucu = await _userManager.AddToRoleAsync(
                    user,
                    model.Rol);

                if (!eklemeSonucu.Succeeded)
                {
                    if (personelRolleri.Any())
                    {
                        await _userManager.AddToRolesAsync(
                            user,
                            personelRolleri);
                    }

                    _logger.LogError(
                        "Kullanıcıya yeni rol atanamadı. Kullanıcı ID: {UserId}, Rol: {Role}",
                        user.Id,
                        model.Rol);

                    foreach (var error in eklemeSonucu.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }

                _logger.LogInformation(
                    "Kullanıcı rolü değiştirildi. Kullanıcı ID: {UserId}, Yeni Rol: {Role}",
                    user.Id,
                    model.Rol);

                AuditKaydiEkle(
                    user.Id,
                    "Rol Değiştirme",
                    $"Kullanıcının rolü {eskiRol} rolünden {model.Rol} rolüne değiştirildi.");

                TempData["BasariliMesaj"] =
                    "Kullanıcının rolü başarıyla değiştirildi.";

                return RedirectToAction(nameof(Index));
            }

            // ŞİFRE SIFIRLAMA SAYFASI

            [HttpGet]
            public async Task<IActionResult> SifreSifirla(string id)
            {
                if (string.IsNullOrEmpty(id))
                    return NotFound();

                var user = await _userManager.FindByIdAsync(id);

                if (user == null)
                    return NotFound();

                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return Forbid();

                var model = new KullaniciSifreViewModel
                {
                    Id = user.Id
                };

                return View(model);
            }

            // ŞİFRE SIFIRLAMA İŞLEMİ

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> SifreSifirla(
                KullaniciSifreViewModel model)
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning(
                        "Şifre sıfırlama formu geçersiz gönderildi.");

                    return View(model);
                }

                var user = await _userManager.FindByIdAsync(model.Id);

                if (user == null)
                    return NotFound();

                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return Forbid();

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var result = await _userManager.ResetPasswordAsync(
                    user,
                    token,
                    model.YeniSifre);

                if (!result.Succeeded)
                {
                    _logger.LogWarning(
                        "Kullanıcı şifresi sıfırlanamadı. Kullanıcı ID: {UserId}",
                        user.Id);

                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }

                _logger.LogInformation(
                    "Kullanıcı şifresi sıfırlandı. Kullanıcı ID: {UserId}",
                    user.Id);

                AuditKaydiEkle(
                    user.Id,
                    "Şifre Sıfırlama",
                    $"Kullanıcının şifresi sıfırlandı. Kullanıcı adı: {user.UserName}");

                TempData["BasariliMesaj"] =
                    "Kullanıcının şifresi başarıyla sıfırlandı.";

                return RedirectToAction(nameof(Index));
            }

            // HESABI PASİFLEŞTİRME / AKTİFLEŞTİRME

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DurumDegistir(string id)
            {
                if (string.IsNullOrEmpty(id))
                    return NotFound();

                var user = await _userManager.FindByIdAsync(id);

                if (user == null)
                    return NotFound();

                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return Forbid();

                var pasif = user.LockoutEnd == DateTimeOffset.MaxValue;

                await _userManager.SetLockoutEnabledAsync(user, true);

                IdentityResult result;

                if (pasif)
                {
                    result = await _userManager.SetLockoutEndDateAsync(
                        user,
                        null);
                }
                else
                {
                    result = await _userManager.SetLockoutEndDateAsync(
                        user,
                        DateTimeOffset.MaxValue);
                }

                if (!result.Succeeded)
                {
                    _logger.LogError(
                        "Kullanıcı hesap durumu değiştirilemedi. Kullanıcı ID: {UserId}",
                        user.Id);

                    TempData["HataMesaji"] =
                        "Hesap durumu değiştirilemedi.";

                    return RedirectToAction(nameof(Index));
                }

                var yeniDurum = pasif ? "Aktif" : "Pasif";

                _logger.LogInformation(
                    "Kullanıcı hesap durumu değiştirildi. Kullanıcı ID: {UserId}, Yeni Durum: {Status}",
                    user.Id,
                    yeniDurum);

                AuditKaydiEkle(
                    user.Id,
                    "Hesap Durumu Değiştirme",
                    $"Kullanıcının hesap durumu {yeniDurum} olarak değiştirildi. Kullanıcı adı: {user.UserName}");

                TempData["BasariliMesaj"] = pasif
                    ? "Kullanıcı hesabı aktifleştirildi."
                    : "Kullanıcı hesabı pasifleştirildi.";

                return RedirectToAction(nameof(Index));
            }
        }
    }




