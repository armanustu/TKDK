using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Business.Interfaces;
using TKDK.DataAccess.Interfaces;
using TKDK.Entity.Entities;

namespace TKDK.Business.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditLogService(
            IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        public List<AuditLog> GetAll()
        {
            return _auditLogRepository.GetAll();
        }

        public AuditLog? GetById(int id)
        {
            return _auditLogRepository.GetById(id);
        }

        public void Add(AuditLog entity)
        {
            _auditLogRepository.Add(entity);
        }

        public List<AuditLog> Getir(
            string? islem,
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi,
            int sayfa,
            int sayfaBoyutu)
        {
            return _auditLogRepository.Getir(
                islem,
                baslangicTarihi,
                bitisTarihi,
                sayfa,
                sayfaBoyutu);
        }

        public int ToplamKayitSayisi(
            string? islem,
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi)
        {
            return _auditLogRepository.ToplamKayitSayisi(
                islem,
                baslangicTarihi,
                bitisTarihi);
        }
    }
}
