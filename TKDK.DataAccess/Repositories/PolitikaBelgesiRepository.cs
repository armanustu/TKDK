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
    public class PolitikaBelgesiRepository : IPolitikaBelgesiRepository
    {
        private readonly TKDKDbContext _context;

        public PolitikaBelgesiRepository(TKDKDbContext context)
        {
            _context = context;
        }

        
        public async Task AddAsync(PolitikaBelgesi politika)
        {
            await _context.PolitikaBelgeleri.AddAsync(politika);
        }

        public void Update(PolitikaBelgesi politika)
        {
            _context.PolitikaBelgeleri.Update(politika);
        }

        public void Delete(PolitikaBelgesi politika)
        {
            _context.PolitikaBelgeleri.Remove(politika);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<PolitikaBelgesi>> GetAllAsync()
        {
                   return await _context.PolitikaBelgeleri
                    .OrderBy(x => x.Sira)
                    .ToListAsync();
        }

        public async Task<List<PolitikaBelgesi>> GetAktifAsync()
        {

            return await _context.PolitikaBelgeleri
                .AsNoTracking()
                .Where(x => x.Aktif)
                .OrderBy(x => x.Sira)
                .ToListAsync();
        }

        public async Task<PolitikaBelgesi?> GetByIdAsync(int id)
        {
            return await _context.PolitikaBelgeleri
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
