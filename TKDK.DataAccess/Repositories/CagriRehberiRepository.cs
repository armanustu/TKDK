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
    public class CagriRehberiRepository : ICagriRehberiRepository
    {
        private readonly TKDKDbContext _context;

        public CagriRehberiRepository(TKDKDbContext context)
        {
            _context = context;
        }

        public async Task<List<CagriRehberi>> GetAktifAsync()
        {
            return await _context.CagriRehberleri
                .AsNoTracking()
                .Where(x => x.Aktif)
                .OrderBy(x => x.Sira)
                .ThenByDescending(x => x.YayinTarihi)
                .ToListAsync();
        }

        public async Task<List<CagriRehberi>> GetAllAsync()
        {
            return await _context.CagriRehberleri
                .AsNoTracking()
                .OrderBy(x => x.Sira)
                .ThenByDescending(x => x.YayinTarihi)
                .ToListAsync();
        }

        // Id değerine göre tek kayıt getirir.
        public async Task<CagriRehberi?> GetByIdAsync(int id)
        {
            return await _context.CagriRehberleri
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsync(CagriRehberi rehber)
        {
            var mevcut = await _context.CagriRehberleri
                .FirstOrDefaultAsync(x => x.Id == rehber.Id);

            if (mevcut == null)
                return;

            mevcut.Baslik = rehber.Baslik;
            mevcut.Aciklama = rehber.Aciklama;
            mevcut.DosyaUrl = rehber.DosyaUrl;
            mevcut.YayinTarihi = rehber.YayinTarihi;
            mevcut.Aktif = rehber.Aktif;
            mevcut.Sira = rehber.Sira;

            await _context.SaveChangesAsync();
        }

        // Silme.
        public async Task DeleteAsync(int id)
        {
            var rehber = await _context.CagriRehberleri
                .FirstOrDefaultAsync(x => x.Id == id);

            if (rehber == null)
                return;

            _context.CagriRehberleri.Remove(rehber);
            await _context.SaveChangesAsync();
        }

        public async Task AddAsync(CagriRehberi rehber)
        {
            await _context.CagriRehberleri.AddAsync(rehber);
            await _context.SaveChangesAsync();
        }
    }
}
