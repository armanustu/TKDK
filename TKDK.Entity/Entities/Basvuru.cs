using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
    public class Basvuru
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string BasvuruNo { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string ProjeAdi { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string TedbirKodu { get; set; } = string.Empty;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        public string Durum { get; set; } = "Taslak";
    }
}
