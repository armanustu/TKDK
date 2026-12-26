using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
    public class TarimsalIsletmeSektor
    {


        public int Id { get; set; }

        public string Baslik { get; set; } = string.Empty;

        public string Aciklama { get; set; } = string.Empty;

        // Örnek: /Resimler/farm.jpg
        public string ResimUrl { get; set; } = string.Empty;

        public int Sira { get; set; }

        public bool Aktif { get; set; } = true;




    }
}
