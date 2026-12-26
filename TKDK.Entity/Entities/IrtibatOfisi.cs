using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
    public class IrtibatOfisi
    {
        public int Id { get; set; }

        public string Sehir { get; set; }

        public string? Telefon { get; set; }

        public string? Faks { get; set; }

        public string? Adres { get; set; }

        public string? WebSitesi { get; set; }

        public int Sira { get; set; }

        public bool Aktif { get; set; } = true;
    }
}
