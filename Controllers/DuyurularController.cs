using Microsoft.AspNetCore.Mvc;
using TKDK.Business.Interfaces;
using TKDK.Models;

namespace TKDK.Controllers
{
    public class DuyurularController : Controller
    {
        private readonly IDuyuruService _duyuruService;

        public DuyurularController(IDuyuruService duyuruService)
        {
            _duyuruService = duyuruService;
        }
        [HttpGet]
        public IActionResult DestekDuyurulari()
        {
            var duyurular = _duyuruService.GetAll()
                .Where(x => x.Aktif)
                .OrderByDescending(x => x.Tarih)
                .ToList();

            return View(duyurular);
        }

        public IActionResult IlDuyurulari()
        {
            var duyurular = _duyuruService
                .GetByKategori("IlDuyurulari");

            return View(duyurular);
        }

        //public IActionResult Detay(int id)
        //{
        //    var duyurular = new List<DuyuruDetayViewModel>
        //    {
        //        new DuyuruDetayViewModel
        //        {
        //            Id = 1,

        //            Baslik = "IPARD I – M7 ÇİFTLİK FAALİYETLERİNİN ÇEŞİTLENDİRİLMESİ VE İŞ GELİŞTİRME TEDBİRİ ÇAĞRI İLANI TARİHİNDE DEĞİŞİKLİK YAPILMASINA İLİŞKİN DUYURU",

        //            Tarih = "30.09.2026",

        //            Saat = "16:59",

        //            Goruntulenme = 1713,

        //            Icerik = @"
        //                <p>
        //Daha önce Eylül ayında çağrı ilanı yayınlanacağı duyurulan
        //                    M7 Çiftlik Faaliyetlerinin Çeşitlendirilmesi ve İş Geliştirme
        //                    (Açık Alanda Bitkisel Üretim, Arıcılık ve Kırsal Turizm hariç)
        //                    tedbirinin çağrı ilanının ileri bir tarihe ertelenmesinin uygun
        //                    görülmüştür.
        //                </p>

        //                <p>
        //                    2026 yılı Çağrı Takviminde yer alan bu tedbir kapsamındaki
        //                    başvuruların bu yıl içinde İl Koordinatörlükleri ve İl İrtibat
        //                    Ofislerince alınması planlanmaktadır.
        //                </p>

        //                <p>
        //                    Kamuoyuna duyurulur.
        //                </p>"
        //        },

        //        new DuyuruDetayViewModel
        //        {
        //            Id = 2,

        //            Baslik = "IPARD II PROGRAMI İLE İLGİLİ DUYURU",

        //            Tarih = "29.09.2026",

        //            Saat = "15:30",

        //            Goruntulenme = 1250,

        //            Icerik = @"
        //<p>
        //    IPARD II Programı kapsamında yapılan çalışmalar ve
        //    başvuru süreçleri hakkında kamuoyuna bilgilendirme yapılmıştır.
        //</p>

        //<p>
        //    Başvuru sahiplerinin ilgili çağrı ilanlarını ve rehberleri
        //    takip etmeleri önem arz etmektedir.
        //</p>

        //<p>
        //    Kamuoyuna duyurulur.
        //</p>"
        //        },

        //        new DuyuruDetayViewModel
        //        {
        //            Id = 3,

        //            Baslik = "BAŞVURU ÇAĞRI İLANLARI HAKKINDA DUYURU",

        //            Tarih = "28.09.2026",

        //            Saat = "14:20",

        //            Goruntulenme = 980,

        //            Icerik = @"
        //<p>
        //    Başvuru çağrı ilanlarına ilişkin güncel bilgiler
        //    yayımlanmıştır.
        //</p>

        //<p>
        //    Başvuru sahiplerinin ilgili duyuruları ve başvuru
        //    çağrı rehberlerini incelemeleri gerekmektedir.
        //</p>

        //<p>
        //    Kamuoyuna duyurulur.
        //</p>"
        //        },
        //         new DuyuruDetayViewModel
        //        {
        //            Id = 4,

        //            Baslik = "BAŞVURU ÇAĞRI İLANLARI HAKKINDA DUYURU",

        //            Tarih = "28.09.2026",

        //            Saat = "14:20",

        //            Goruntulenme = 980,

        //            Icerik = @"
        //                <p>
        //                    Başvuru çağrı ilanlarına ilişkin güncel bilgiler
        //                    yayımlanmıştır.
        //                </p>

        //                <p>
        //                    Başvuru sahiplerinin ilgili duyuruları ve başvuru
        //                    çağrı rehberlerini incelemeleri gerekmektedir.
        //                </p>

        //                <p>
        //                    Kamuoyuna duyurulur.
        //                </p>"
        //        }
        //    };

        //    var duyuru = duyurular.FirstOrDefault(x => x.Id == id);

        //    if (duyuru == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(duyuru);
        //}


        public IActionResult Detay(int id)
        {
            var duyuru = _duyuruService.GetById(id);

            if (duyuru == null)
            {
                return NotFound();
            }

            return View(duyuru);
        }








    }
}
