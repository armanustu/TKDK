    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using TKDK.Areas.Admin.Models;
    using TKDK.Business.Interfaces;
    namespace TKDK.Areas.Admin.Controllers
    {
        [Area("Admin")]
        [Authorize(Policy = "ManageUsers")]
        public class AuditLogController : Controller
        {
            private readonly IAuditLogService _auditLogService;
            private readonly UserManager<IdentityUser> _userManager;

            public AuditLogController(
                IAuditLogService auditLogService,
                UserManager<IdentityUser> userManager)
            {
                _auditLogService = auditLogService;
                _userManager = userManager;
            }

            [HttpGet]
            public async Task<IActionResult> Index(
                string? islem,
                DateTime? baslangicTarihi,
                DateTime? bitisTarihi,
                int sayfa = 1)
            {
                if (sayfa < 1)
                    sayfa = 1;

                if (baslangicTarihi.HasValue &&
                    bitisTarihi.HasValue &&
                    baslangicTarihi.Value.Date > bitisTarihi.Value.Date)
                {
                    ModelState.AddModelError(
                        "",
                        "Başlangıç tarihi bitiş tarihinden sonra olamaz.");

                    return View(new AuditLogListeViewModel
                    {
                        Islem = islem,
                        BaslangicTarihi = baslangicTarihi,
                        BitisTarihi = bitisTarihi
                    });
                }

                const int sayfaBoyutu = 20;

                var toplamKayit = _auditLogService.ToplamKayitSayisi(
                    islem,
                    baslangicTarihi,
                    bitisTarihi);

                var toplamSayfa = Math.Max(
                    1,
                    (int)Math.Ceiling(toplamKayit / (double)sayfaBoyutu));

                if (sayfa > toplamSayfa)
                    sayfa = toplamSayfa;

                var kayitlar = _auditLogService.Getir(
                    islem,
                    baslangicTarihi,
                    bitisTarihi,
                    sayfa,
                    sayfaBoyutu);

                // Kullanıcı ID'lerini kullanıcı adlarıyla eşleştiriyoruz.
                var kullanicilar = await _userManager.Users
                    .AsNoTracking()
                    .ToDictionaryAsync(
                        x => x.Id,
                        x => x.UserName ?? x.Email ?? x.Id);

                var model = new AuditLogListeViewModel
                {
                    Islem = islem,
                    BaslangicTarihi = baslangicTarihi,
                    BitisTarihi = bitisTarihi,
                    MevcutSayfa = sayfa,
                    SayfaBoyutu = sayfaBoyutu,
                    ToplamKayit = toplamKayit,
                    ToplamSayfa = toplamSayfa
                };

                foreach (var kayit in kayitlar)
                {
                    model.Kayitlar.Add(new AuditLogSatirViewModel
                    {
                        Id = kayit.Id,

                        YapanKullanici =
                            kullanicilar.TryGetValue(
                                kayit.YapanKullaniciId,
                                out var yapan)
                            ? yapan
                            : "Kullanıcı bulunamadı",

                        EtkilenenKullanici =
                            !string.IsNullOrEmpty(kayit.EtkilenenKullaniciId) &&
                            kullanicilar.TryGetValue(
                                kayit.EtkilenenKullaniciId,
                                out var etkilenen)
                            ? etkilenen
                            : "—",

                        Islem = kayit.Islem,
                        Aciklama = kayit.Aciklama,
                        Tarih = kayit.Tarih
                    });
                }

                return View(model);
            }
        }
    }


