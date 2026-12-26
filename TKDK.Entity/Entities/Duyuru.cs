using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
    public class Duyuru
    {


        public int Id { get; set; }

        public string Baslik { get; set; } = string.Empty;

        public string Ozet { get; set; } = string.Empty;

        public string Icerik { get; set; } = string.Empty;

        public DateTime Tarih { get; set; }

        public string Saat { get; set; } = string.Empty;

        public int Goruntulenme { get; set; }

        public bool Aktif { get; set; }
        public string Kategori { get; set; } = "Genel";



    }
}
