using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Enums;

namespace TKDK.Entity.Entities
{
  
        public class OdemeDokumani
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Doküman başlığı zorunludur.")]
            [StringLength(250)]
            public string Baslik { get; set; } = string.Empty;

            [StringLength(500)]
            public string? Aciklama { get; set; }

            [Required(ErrorMessage = "Dosya yolu zorunludur.")]
            [StringLength(500)]
            public string DosyaUrl { get; set; } = string.Empty;

            [StringLength(100)]
            public string Kategori { get; set; } = "Ödeme İşlemleri";

            public DateTime YayinTarihi { get; set; } = DateTime.Now;

            // Yeni enum özelliğimiz
            public OdemeDokumaniDurum Durum { get; set; }
                = OdemeDokumaniDurum.Taslak;

            // Şimdilik mevcut kullanım bozulmasın diye tutuyoruz.
            public bool Aktif { get; set; } = true;

            public int Sira { get; set; } = 0;
        }
    
}
