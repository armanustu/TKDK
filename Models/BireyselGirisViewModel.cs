using System.ComponentModel.DataAnnotations;

namespace TKDK.Models
{
    public class BireyselGirisViewModel
    {
        [Required(ErrorMessage = "T.C. kimlik numarası zorunludur.")]
        [RegularExpression(
          @"^[0-9]{11}$",
          ErrorMessage = "T.C. kimlik numarası 11 haneli olmalıdır.")]
        public string TcKimlik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        public string Sifre { get; set; } = string.Empty;

        public bool BeniHatirla { get; set; }
    }
}
