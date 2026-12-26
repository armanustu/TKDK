using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TKDK.DataAccess.Repositories
{
    using global::TKDK.DataAccess.Context;
    using global::TKDK.DataAccess.Interfaces;
    using global::TKDK.Entity.Entities;
    using Microsoft.EntityFrameworkCore;
    namespace TKDK.DataAccess.Concrete
    {

        public class BirimRepository : IBirimRepository
        {
            private readonly TKDKDbContext _context;
            public BirimRepository(TKDKDbContext context)
            {
                _context = context;
            }

            public async Task<List<Birim>> GetAllAsync()
            {
                return await _context.Birimler
                    .AsNoTracking()
                    .OrderBy(x => x.Sira)
                    .ThenBy(x => x.Id)
                    .ToListAsync();
            }

            public async Task<List<Birim>> GetAktifBirimlerAsync()
            {
                return await _context.Birimler
                    .AsNoTracking()
                    .Where(x => x.Aktif)
                    .OrderBy(x => x.Sira)
                    .ThenBy(x => x.Id)
                    .ToListAsync();
            }

            public async Task<Birim?> GetByIdAsync(int id)
            {
                return await _context.Birimler
                    .FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task<List<Birim>> GetByKategoriAsync(string kategori)
            {
                return await _context.Birimler
                    .AsNoTracking()
                    .Where(x => x.Aktif && x.Kategori == kategori)
                    .OrderBy(x => x.Sira)
                    .ThenBy(x => x.Id)
                    .ToListAsync();
            }

            public async Task AddAsync(Birim birim)
            {
                await _context.Birimler.AddAsync(birim);
            }

            public async Task UpdateAsync(Birim birim)
            {
                _context.Birimler.Update(birim);
                await Task.CompletedTask;
            }

            public async Task DeleteAsync(int id)
            {
                var birim = await _context.Birimler
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (birim != null)
                {
                    _context.Birimler.Remove(birim);
                }
            }

            public async Task SaveChangesAsync()
            {
                await _context.SaveChangesAsync();
            }

        }


    }
}