using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
    
        public class Yonetim
        {
            public int Id { get; set; }

            public string Baslik { get; set; }

            public string AdSoyad { get; set; }

            public string Unvan { get; set; }

            public string Aciklama { get; set; }

            public string Aciklama2 { get; set; }

            public string GorevYetkiSorumluluklar { get; set; }

            public string ResimUrl { get; set; }

            public bool Aktif { get; set; }
        }
    
}
