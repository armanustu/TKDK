using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Entity.Entities
{
    public class BireyselGirisViewModel
    {
        [Required(ErrorMessage = "T.C. kimlik numaranızı giriniz.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "T.C. kimlik numarası 11 rakam olmalıdır.")]
        public string TcKimlik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifrenizi giriniz.")]
        [DataType(DataType.Password)]
        public string Sifre { get; set; } = string.Empty;

        public bool BeniHatirla { get; set; }

    }
}
