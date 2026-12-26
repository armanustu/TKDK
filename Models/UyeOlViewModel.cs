using System.ComponentModel.DataAnnotations;
using TKDK.Entity.Entities;

namespace TKDK.Models
{
    public class UyeOlViewModel : UyeBasvuru
    {
        [Required(ErrorMessage = "Şifre giriniz.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Şifre en az 8 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        public string Sifre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre tekrarını giriniz.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Sifre),
            ErrorMessage = "Şifreler birbiriyle eşleşmiyor.")]
        public string SifreTekrar { get; set; } = string.Empty;
    }

}
