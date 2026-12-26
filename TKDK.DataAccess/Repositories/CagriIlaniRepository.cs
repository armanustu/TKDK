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
    public class CagriIlaniRepository : ICagriIlaniRepository
    {
        private readonly TKDKDbContext _context;

        public CagriIlaniRepository(TKDKDbContext context)
        {
            _context = context;
        }
        public async Task<List<CagriIlani>> GetAktifAsync()
        {
            return await _context.CagriIlanlari
                .AsNoTracking()
                .Where(x => x.Aktif)
                .OrderBy(x => x.Sira)
                .ThenByDescending(x => x.YayinTarihi)
                .ToListAsync();
        }
        public async Task<List<CagriIlani>> GetAllAsync()
        {
            return await _context.CagriIlanlari
                .AsNoTracking()
                .OrderBy(x => x.Sira)
                .ThenByDescending(x => x.YayinTarihi)
                .ToListAsync();
        }

        public async Task<CagriIlani?> GetByIdAsync(int id)
        {
            return await _context.CagriIlanlari
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(CagriIlani ilan)
        {
            await _context.CagriIlanlari.AddAsync(ilan);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CagriIlani ilan)
        {
            var mevcut = await _context.CagriIlanlari
                .FirstOrDefaultAsync(x => x.Id == ilan.Id);

            if (mevcut == null)
                return;

            mevcut.Baslik = ilan.Baslik;
            mevcut.DosyaUrl = ilan.DosyaUrl;
            mevcut.YayinTarihi = ilan.YayinTarihi;
            mevcut.Aktif = ilan.Aktif;
            mevcut.Sira = ilan.Sira;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var ilan = await _context.CagriIlanlari
                .FirstOrDefaultAsync(x => x.Id == id);

            if (ilan == null)
                return;

            _context.CagriIlanlari.Remove(ilan);
            await _context.SaveChangesAsync();
        }
    }
}

