using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Business.Services;
using TKDK.Entity.Entities;

namespace TKDK.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BaskanlikController : Controller
    {
        



        private readonly IBaskanlikService _service;
        
        private readonly IWebHostEnvironment _environment;
        public BaskanlikController(
 IBaskanlikService service,
 IWebHostEnvironment environment)
        {
            _service = service;
            _environment = environment;
        }

        public IActionResult Index()
            {
                var baskanliklar = _service.GetAll();

                return View(baskanliklar);
            }
        public IActionResult Baskanlik()
        {
            var baskanlik = _service.GetAktif();

            if (baskanlik == null)
            {
                return NotFound();
            }

            return View(baskanlik);
        }
        public IActionResult Ekle()
            {
                return View();
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(
 TKDK.Entity.Entities.Baskanlik baskanlik,
 IFormFile? resim)
        {
            // Resim URL formdan gelmediği için ModelState'ten çıkar
            ModelState.Remove(nameof(TKDK.Entity.Entities.Baskanlik.ResimUrl));

            if (!ModelState.IsValid)
            {
                return View(baskanlik);
            }

            // wwwroot/resimler klasörü
            string klasorYolu = Path.Combine(
                _environment.WebRootPath,
                "resimler"
            );

            // Klasör yoksa oluştur
            if (!Directory.Exists(klasorYolu))
            {
                Directory.CreateDirectory(klasorYolu);
            }

            // Resim seçildiyse
            if (resim != null && resim.Length > 0)
            {
                string uzanti = Path.GetExtension(resim.FileName);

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

                // Veritabanına kaydedilecek yol
                baskanlik.ResimUrl = "/resimler/" + dosyaAdi;
            }

            _service.Add(baskanlik);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Detay(int id)
            {
                var baskanlik = _service.GetById(id);

                if (baskanlik == null)
                {
                    return NotFound();
                }

                return View(baskanlik);
            }

            public IActionResult Guncelle(int id)
            {
                var baskanlik = _service.GetById(id);

                if (baskanlik == null)
                {
                    return NotFound();
                }

                return View(baskanlik);
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guncelle(
    TKDK.Entity.Entities.Baskanlik baskanlik,
    IFormFile? resim)
        {
            // Önce veritabanındaki mevcut kaydı bul
            var mevcut = _service.GetById(baskanlik.Id);

            if (mevcut == null)
            {
                return NotFound();
            }

            // Resim formdan gelmediği için ModelState'ten çıkar
            ModelState.Remove(nameof(TKDK.Entity.Entities.Baskanlik.ResimUrl));

            // Burada ModelState hatalarını temizliyoruz.
            // Böylece resim seçilmemesi güncellemeyi engellemeyecek.
            ModelState.Clear();

            // Formdan gelen değerleri mevcut kayda aktar
            mevcut.Baslik = baskanlik.Baslik;
            mevcut.AdSoyad = baskanlik.AdSoyad;
            mevcut.Unvan = baskanlik.Unvan;
            mevcut.Aciklama = baskanlik.Aciklama;
            mevcut.Aciklama2 = baskanlik.Aciklama2;
            mevcut.GorevYetkiSorumluluklar = baskanlik.GorevYetkiSorumluluklar;
            mevcut.Aktif = baskanlik.Aktif;

            // YENİ RESİM SEÇİLDİYSE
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

                string uzanti = Path.GetExtension(resim.FileName);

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

                // Yeni resim seçildiyse değiştir
                mevcut.ResimUrl = "/resimler/" + dosyaAdi;
            }

            // Resim seçilmediyse:
            // mevcut.ResimUrl olduğu gibi korunur.

            _service.Update(mevcut);

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Sil(int id)
            {
                _service.Delete(id);

                return RedirectToAction(nameof(Index));
            }
        }
    }
