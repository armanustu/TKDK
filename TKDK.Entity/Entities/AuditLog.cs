using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{

    
        public class AuditLog
        {
            public int Id { get; set; }

            // İşlemi yapan kullanıcı
            public string YapanKullaniciId { get; set; } = "";

            // İşlemden etkilenen kullanıcı (varsa)
            public string? EtkilenenKullaniciId { get; set; }

            // Örnek: Kullanıcı Oluşturma, Rol Değiştirme
            public string Islem { get; set; } = "";

            // İşlemin açıklaması
            public string Aciklama { get; set; } = "";

            // İşlemin gerçekleştiği tarih
            public DateTime Tarih { get; set; } = DateTime.Now;
        }
    

}
