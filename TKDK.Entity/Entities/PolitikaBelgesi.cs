using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
    public class PolitikaBelgesi
    {
        public int Id { get; set; }

        [Required]
        [StringLength(250)]
        public string Baslik { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Aciklama { get; set; }

        [StringLength(1000)]
        public string? DosyaUrl { get; set; }

        public int Sira { get; set; }

        public bool Aktif { get; set; } = true;
    }
}
