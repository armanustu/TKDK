using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
    public class TarimCevreIklimOrganikTarim
    {
        public int Id { get; set; }

        public string SayfaEtiketi { get; set; } = string.Empty;

        public string SayfaBasligi { get; set; } = string.Empty;

        public string GirisEtiketi { get; set; } = string.Empty;

        public string GirisBasligi { get; set; } = string.Empty;

        public string GirisAciklamasi { get; set; } = string.Empty;

        public string ResimUrl { get; set; } = string.Empty;

        public string Bolum1Baslik { get; set; } = string.Empty;

        public string Bolum1Aciklama { get; set; } = string.Empty;

        public string Bolum2Baslik { get; set; } = string.Empty;

        public string Bolum2Aciklama { get; set; } = string.Empty;

        public string Bolum3Baslik { get; set; } = string.Empty;

        public string Bolum3Aciklama { get; set; } = string.Empty;

        public int Sira { get; set; }

        public bool Aktif { get; set; }
    }
    

}

