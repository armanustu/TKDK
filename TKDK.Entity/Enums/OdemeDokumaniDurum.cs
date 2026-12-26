using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace TKDK.Entity.Enums
{
//    UPDATE OdemeDokumanlari
//SET Durum = CASE
//    WHEN Aktif = 1 THEN 2
//    WHEN Aktif = 0 THEN 3
//    ELSE 1
//END; veri tabanındaaktif değeri true geçer ama query true değerini 1 olarak kabul ettiği için Durum değerini 2 olara veritabanına yazar
    public enum OdemeDokumaniDurum
    {
    Taslak = 1,
    Aktif = 2,
    Pasif = 3,
    Arsiv = 4
    }
}
