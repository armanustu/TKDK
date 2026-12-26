using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
 
        public class UyeBasvuru
        {
            public int Id { get; set; }

            [Required]
            [StringLength(20)]
            public string KisiTuru { get; set; } = "GercekKisi";

            [Required]
            [StringLength(11, MinimumLength = 11)]
            public string TcKimlikNo { get; set; } = string.Empty;

            [Required]
            [StringLength(100)]
            public string Ad { get; set; } = string.Empty;

            [Required]
            [StringLength(100)]
            public string Soyad { get; set; } = string.Empty;

            public DateTime? DogumTarihi { get; set; }

            [Required]
            [StringLength(20)]
            public string Telefon { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            [StringLength(150)]
            public string EPosta { get; set; } = string.Empty;

            [Required]
            [StringLength(100)]
            public string Il { get; set; } = string.Empty;

            [StringLength(100)]
            public string? Ilce { get; set; }

            [Required]
            [StringLength(1000)]
            public string Adres { get; set; } = string.Empty;

            [Required]
            [StringLength(30)]
            public string BasvuruTuru { get; set; } = string.Empty;

            [StringLength(150)]
            public string? IlKoordinatorlugu { get; set; }

            [Required]
            [StringLength(3000)]
            public string Mesaj { get; set; } = string.Empty;

            [StringLength(500)]
            public string? DosyaUrl { get; set; }

        [Column("KayitTarihi")]
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public bool Aktif { get; set; } = true;

        public string Durum { get; set; } = "Beklemede";

        
    }
   
}
