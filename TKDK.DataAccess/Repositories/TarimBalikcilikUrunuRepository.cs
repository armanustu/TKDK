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
    public class TarimBalikcilikUrunuRepository
         : ITarimBalikcilikUrunuRepository
    {
        private readonly TKDKDbContext _context;

        public TarimBalikcilikUrunuRepository(TKDKDbContext context)
        {
            _context = context;
        }

        public async Task<List<TarimBalikcilikUrunu>>
            GetAktifUrunlerAsync()
        {
            return await _context.TarimBalikcilikUrunleri
                .AsNoTracking()
                .Where(x => x.Aktif)
                .OrderBy(x => x.Sira)
                .ToListAsync();
        }

        public async Task AddAsync(TarimBalikcilikUrunu urun)
        {
            await _context.TarimBalikcilikUrunleri.AddAsync(urun);
            await _context.SaveChangesAsync();
        }


        public async Task<List<TarimBalikcilikUrunu>> GetAllAsync()
        {
            return await _context.TarimBalikcilikUrunleri
                .AsNoTracking()
                .OrderBy(x => x.Sira)
                .ToListAsync();
        }

        public async Task<TarimBalikcilikUrunu?> GetByIdAsync(int id)
        {
            return await _context.TarimBalikcilikUrunleri
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsync(TarimBalikcilikUrunu urun)
        {
            _context.TarimBalikcilikUrunleri.Update(urun);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var urun = await _context.TarimBalikcilikUrunleri
                .FirstOrDefaultAsync(x => x.Id == id);

            if (urun == null)
                return;

            _context.TarimBalikcilikUrunleri.Remove(urun);
            await _context.SaveChangesAsync();
        }



    }
}
