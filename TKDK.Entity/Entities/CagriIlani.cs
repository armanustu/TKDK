using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
 
        public class CagriIlani
        {
        public int Id { get; set; }

        [Required(ErrorMessage = "İlan başlığı zorunludur.")]
        [StringLength(250)]
        public string Baslik { get; set; } = string.Empty;

        [StringLength(500)]
        public string? DosyaUrl { get; set; }

        public DateTime YayinTarihi { get; set; } = DateTime.Now;

        public bool Aktif { get; set; } = true;

        public int Sira { get; set; }
    }
    }
