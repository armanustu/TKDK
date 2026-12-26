using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
    public class IlKoordinatorlugu
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Sehir { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Telefon { get; set; }

        [StringLength(30)]
        public string? Faks { get; set; }

        [StringLength(500)]
        public string? Adres { get; set; }

        [StringLength(250)]
        public string? WebSitesi { get; set; }

        public bool Aktif { get; set; } = true;

        public int Sira { get; set; }
    }
}
