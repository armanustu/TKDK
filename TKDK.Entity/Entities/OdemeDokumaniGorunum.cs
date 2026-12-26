using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Enums;

namespace TKDK.Entity.Entities
{
    public class OdemeDokumaniGorunum
    {
        public int Id { get; set; }

        public string Baslik { get; set; } = string.Empty;

        public string? Aciklama { get; set; }

        public string DosyaUrl { get; set; } = string.Empty;

        public string Kategori { get; set; } = string.Empty;

        public DateTime YayinTarihi { get; set; }

        public OdemeDokumaniDurum Durum { get; set; }

        public int Sira { get; set; }
    }
}
