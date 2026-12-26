using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Business.Services;
using TKDK.Entity.Entities;

namespace TKDK.Areas.Admin.Controllers
{
   

        [Area("Admin")]
        public class YonetimController : Controller
        {
            private readonly IYonetimService _service;
            private readonly IWebHostEnvironment _environment;

            public YonetimController(
                IYonetimService service,
                IWebHostEnvironment environment)
            {
                _service = service;
                _environment = environment;
            }

     

        // =========================
        // LİSTE
        // =========================
        public IActionResult Index()
            {
                var yonetimler = _service.GetAll();

                return View(yonetimler);
            }
        

        // =========================
        // DETAY
        // =========================
        public IActionResult Detay(int id)
            {
                var yonetim = _service.GetById(id);

                if (yonetim == null)
                {
                    return NotFound();
                }

                return View(yonetim);
            }


            // =========================
            // EKLE - GET
            // =========================
            [HttpGet]
            public IActionResult Ekle()
            {
                var model = new Yonetim
                {
                    Aktif = true
                };

                return View(model);
            }


            // =========================
            // EKLE - POST
            // =========================
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Ekle(
                Yonetim yonetim,
                IFormFile? resim)
            {
                // Resim URL formdan gelmediği için
                // ModelState kontrolünden çıkarıyoruz.
                ModelState.Remove(nameof(Yonetim.ResimUrl));

                if (!ModelState.IsValid)
                {
                    return View(yonetim);
                }

                // wwwroot/resimler
                string klasorYolu = Path.Combine(
                    _environment.WebRootPath,
                    "resimler"
                );

                if (!Directory.Exists(klasorYolu))
                {
                    Directory.CreateDirectory(klasorYolu);
                }

                // Resim seçildiyse
                if (resim != null && resim.Length > 0)
                {
                    string uzanti =
                        Path.GetExtension(resim.FileName);

                    string dosyaAdi =
                        Guid.NewGuid().ToString() + uzanti;

                    string dosyaYolu =
                        Path.Combine(klasorYolu, dosyaAdi);

                    using (var stream = new FileStream(
                        dosyaYolu,
                        FileMode.Create))
                    {
                        resim.CopyTo(stream);
                    }

                    yonetim.ResimUrl =
                        "/resimler/" + dosyaAdi;
                }

                _service.Add(yonetim);

                return RedirectToAction(nameof(Index));
            }


            // =========================
            // GÜNCELLE - GET
            // =========================
            [HttpGet]
            public IActionResult Guncelle(int id)
            {
                var yonetim = _service.GetById(id);

                if (yonetim == null)
                {
                    return NotFound();
                }

                return View(yonetim);
            }


            // =========================
            // GÜNCELLE - POST
            // =========================
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Guncelle(
                Yonetim yonetim,
                IFormFile? resim)
            {
                // Önce veritabanındaki mevcut kaydı bul
                var mevcut = _service.GetById(yonetim.Id);

                if (mevcut == null)
                {
                    return NotFound();
                }

                // Resim formdan gelmediği için
                // ResimUrl validasyonunu kaldır.
                ModelState.Remove(nameof(Yonetim.ResimUrl));

                // Formdan gelen değerleri mevcut kayda aktar
                mevcut.Baslik = yonetim.Baslik;
                mevcut.AdSoyad = yonetim.AdSoyad;
                mevcut.Unvan = yonetim.Unvan;
                mevcut.Aciklama = yonetim.Aciklama;
                mevcut.Aciklama2 = yonetim.Aciklama2;
                mevcut.GorevYetkiSorumluluklar =
                    yonetim.GorevYetkiSorumluluklar;
                mevcut.Aktif = yonetim.Aktif;

                // Yeni resim seçildiyse
                if (resim != null && resim.Length > 0)
                {
                    string klasorYolu = Path.Combine(
                        _environment.WebRootPath,
                        "resimler"
                    );

                    if (!Directory.Exists(klasorYolu))
                    {
                        Directory.CreateDirectory(klasorYolu);
                    }

                    string uzanti =
                        Path.GetExtension(resim.FileName);

                    string dosyaAdi =
                        Guid.NewGuid().ToString() + uzanti;

                    string dosyaYolu =
                        Path.Combine(klasorYolu, dosyaAdi);

                    using (var stream = new FileStream(
                        dosyaYolu,
                        FileMode.Create))
                    {
                        resim.CopyTo(stream);
                    }

                    // Yeni resim
                    mevcut.ResimUrl =
                        "/resimler/" + dosyaAdi;
                }

                // Yeni resim seçilmezse
                // mevcut ResimUrl olduğu gibi korunur.

                _service.Update(mevcut);

                return RedirectToAction(nameof(Index));
            }


            // =========================
            // SİL
            // =========================
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Sil(int id)
            {
                var yonetim = _service.GetById(id);

                if (yonetim == null)
                {
                    return NotFound();
                }

                _service.Delete(id);

                return RedirectToAction(nameof(Index));
            }
        }


    
}
