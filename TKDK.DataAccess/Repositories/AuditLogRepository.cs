using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.DataAccess.Context;
using TKDK.DataAccess.Interfaces;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly TKDKDbContext _context;

        public AuditLogRepository(TKDKDbContext context)
        {
            _context = context;
        }

        public List<AuditLog> GetAll()
        {
            return _context.AuditLogs
                .AsNoTracking()
                .OrderByDescending(x => x.Tarih)
                .ToList();
        }

        public AuditLog? GetById(int id)
        {
            return _context.AuditLogs
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == id);
        }

        public void Add(AuditLog entity)
        {
            _context.AuditLogs.Add(entity);
            _context.SaveChanges();
        }

        public List<AuditLog> Getir(
            string? islem,
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi,
            int sayfa,
            int sayfaBoyutu)
        {
            var query = Filtrele(
                islem,
                baslangicTarihi,
                bitisTarihi);

            return query
                .OrderByDescending(x => x.Tarih)
                .Skip((sayfa - 1) * sayfaBoyutu)
                .Take(sayfaBoyutu)
                .AsNoTracking()
                .ToList();
        }

        public int ToplamKayitSayisi(
            string? islem,
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi)
        {
            return Filtrele(
                islem,
                baslangicTarihi,
                bitisTarihi)
                .Count();
        }

        private IQueryable<AuditLog> Filtrele(
            string? islem,
            DateTime? baslangicTarihi,
            DateTime? bitisTarihi)
        {
            var query = _context.AuditLogs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(islem))
            {
                query = query.Where(x =>
                    x.Islem.Contains(islem));
            }

            if (baslangicTarihi.HasValue)
            {
                var baslangic = baslangicTarihi.Value.Date;

                query = query.Where(x =>
                    x.Tarih >= baslangic);
            }

            if (bitisTarihi.HasValue)
            {
                var bitis = bitisTarihi.Value.Date.AddDays(1);

                query = query.Where(x =>
                    x.Tarih < bitis);
            }

            return query;
        }
    }
}
