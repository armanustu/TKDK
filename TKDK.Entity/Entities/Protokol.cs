using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
    public class Protokol
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Banka adı zorunludur.")]
        [StringLength(250)]
        public string BankaAdi { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Aciklama { get; set; }

        [StringLength(500)]
        public string? WebAdresi { get; set; }

        public bool Aktif { get; set; } = true;

        public int Sira { get; set; }
    }
}
