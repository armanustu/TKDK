
    using System.ComponentModel.DataAnnotations;
    namespace TKDK.Areas.Admin.Models
    {
        public class KullaniciListeViewModel
        {
            public string Id { get; set; } = "";

            public string? KullaniciAdi { get; set; }

            public string? Email { get; set; }

            public string Rol { get; set; } = "";

            public bool Kilitli { get; set; }
        }

        public class KullaniciEkleViewModel
        {
            [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
            public string KullaniciAdi { get; set; } = "";

            [Required(ErrorMessage = "E-posta zorunludur.")]
            [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
            public string Email { get; set; } = "";

            [Required(ErrorMessage = "Şifre zorunludur.")]
            [MinLength(8, ErrorMessage = "Şifre en az 8 karakter olmalıdır.")]
            [DataType(DataType.Password)]
            public string Sifre { get; set; } = "";

            [Required(ErrorMessage = "Rol seçiniz.")]
            public string Rol { get; set; } = "";
        }


    public class KullaniciRolViewModel
    {
        public string Id { get; set; } = "";

        [Required(ErrorMessage = "Rol seçiniz.")]
        public string Rol { get; set; } = "";
    }

    public class KullaniciSifreViewModel
    {
        public string Id { get; set; } = "";

        [Required(ErrorMessage = "Yeni şifre zorunludur.")]
        [MinLength(8, ErrorMessage = "Şifre en az 8 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        public string YeniSifre { get; set; } = "";

        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [DataType(DataType.Password)]
        [Compare(nameof(YeniSifre), ErrorMessage = "Şifreler eşleşmiyor.")]
        public string YeniSifreTekrar { get; set; } = "";
    }

}

