using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
    using System.ComponentModel.DataAnnotations;

    
        public class Birim
        {
            public int Id { get; set; }


             [Required]
            [StringLength(100)]
            public string Kategori { get; set; } = string.Empty;

            [Required]
            [StringLength(250)]
            public string Baslik { get; set; } = string.Empty;

            [StringLength(250)]
            public string? AltBaslik { get; set; }

            public string? Aciklama { get; set; }

            public int Sira { get; set; }

            public bool Aktif { get; set; } = true;
        }

}
