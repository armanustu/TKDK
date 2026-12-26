using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.Business.Interfaces
{
    public interface IDokumanIslemService
    {
        Task<string?> PdfKontrolEtAsync(IFormFile? dosya);

        Task<string> PdfKaydetAsync(IFormFile dosya);

        void PdfSil(string? dosyaUrl);
    }
}
