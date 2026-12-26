using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface IAuditLogService
    {
        List<AuditLog> GetAll();

        AuditLog? GetById(int id);

        void Add(AuditLog entity);

        List<AuditLog> Getir(
            string? islem,
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi,
            int sayfa,
            int sayfaBoyutu);

        int ToplamKayitSayisi(
            string? islem,
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi);
    }
}
