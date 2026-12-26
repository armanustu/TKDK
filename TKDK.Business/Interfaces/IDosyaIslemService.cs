using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Enums;

namespace TKDK.Business.Interfaces
{
    public interface IDosyaIslemService
    {
        Task<string?> DosyaKontrolEtAsync(IFormFile? dosya);

        Task<string> DosyaKaydetAsync(IFormFile dosya);

        void DosyaSil(string? dosyaUrl);
        DosyaTuru Tur { get; }

       
    }
}
