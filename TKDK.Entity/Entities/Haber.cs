using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
    public class Haber
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Haber başlığı zorunludur.")]
        [StringLength(250)]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Haber içeriği zorunludur.")]
        public string Icerik { get; set; } = string.Empty;

        public DateTime Tarih { get; set; } = DateTime.Today;

        // Haberin listede gösterilip gösterilmeyeceği
        public bool Aktif { get; set; } = true;

        // İleride haber görseli eklemek için
        [StringLength(500)]
        public string? ResimYolu { get; set; }

        // Haberin kaç kez görüntülendiği
        public int Goruntulenme { get; set; } = 0;
    }
}
