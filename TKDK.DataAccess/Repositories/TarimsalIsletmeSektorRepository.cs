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
    public class TarimsalIsletmeSektorRepository: ITarimsalIsletmeSektorRepository
    {
        private readonly TKDKDbContext _context;

        public TarimsalIsletmeSektorRepository(
            TKDKDbContext context)
        {
            _context = context;
        }

        // Admin panelinde bütün kayıtları getirir.
        public async Task<List<TarimsalIsletmeSektor>> GetAllAsync()
        {
            return await _context.TarimsalIsletmeSektorleri
                .AsNoTracking()
                .OrderBy(x => x.Sira)
                .ToListAsync();
        }

        // ID değerine göre tek kayıt getirir.
        public async Task<TarimsalIsletmeSektor?> GetByIdAsync(int id)
        {
            return await _context.TarimsalIsletmeSektorleri
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // Sadece aktif sektörleri getirir.
        public async Task<List<TarimsalIsletmeSektor>>
            GetAktifSektorlerAsync()
        {
            return await _context.TarimsalIsletmeSektorleri
                .AsNoTracking()
                .Where(x => x.Aktif)
                .OrderBy(x => x.Sira)
                .ToListAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var sektor = await _context.TarimsalIsletmeSektorleri
                .FirstOrDefaultAsync(x => x.Id == id);

            if (sektor == null)
                return;

            _context.TarimsalIsletmeSektorleri.Remove(sektor);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TarimsalIsletmeSektor sektor)
        {
            _context.TarimsalIsletmeSektorleri.Update(sektor);

            await _context.SaveChangesAsync();
        }
        public async Task AddAsync(TarimsalIsletmeSektor sektor)
        {
            await _context.TarimsalIsletmeSektorleri.AddAsync(sektor);
            await _context.SaveChangesAsync();
        }
    }

}

