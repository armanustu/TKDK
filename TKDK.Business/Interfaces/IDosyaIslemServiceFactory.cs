using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Enums;

namespace TKDK.Business.Interfaces
{
    public interface IDosyaIslemServiceFactory
    {
        IDosyaIslemService Getir(DosyaTuru tur);
    }
}
