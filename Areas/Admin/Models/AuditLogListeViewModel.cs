namespace TKDK.Areas.Admin.Models
{
    public class AuditLogSatirViewModel
    {
        public int Id { get; set; }
        public string YapanKullanici { get; set; } = "";
        public string EtkilenenKullanici { get; set; } = "";
        public string Islem { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public DateTime Tarih { get; set; }
    }

    public class AuditLogListeViewModel
    {
        public List<AuditLogSatirViewModel> Kayitlar { get; set; } = new();

        public string? Islem { get; set; }
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }

        public int MevcutSayfa { get; set; } = 1;
        public int SayfaBoyutu { get; set; } = 20;
        public int ToplamKayit { get; set; }
        public int ToplamSayfa { get; set; }
    }
}
