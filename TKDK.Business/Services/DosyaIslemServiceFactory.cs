using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static TKDK.Business.Services.DosyaIslemServiceFactory;
using TKDK.Business.Interfaces;
using TKDK.Entity.Enums;

namespace TKDK.Business.Services
{
   
        public class DosyaIslemServiceFactory : IDosyaIslemServiceFactory
        {
            private readonly IEnumerable<IDosyaIslemService> _servisler;

            public DosyaIslemServiceFactory(
                IEnumerable<IDosyaIslemService> servisler)
            {
                _servisler = servisler;
            }

            public IDosyaIslemService Getir(DosyaTuru tur)
            {
                var servis = _servisler.FirstOrDefault(x => x.Tur == tur);

                if (servis == null)
                {
                    throw new InvalidOperationException(
                        $"{tur} türü için dosya servisi bulunamadı.");
                }

                return servis;
            }
        }
    

}
