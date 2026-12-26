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
    public class TarimCevreIklimOrganikTarimRepository
        : ITarimCevreIklimOrganikTarimRepository
    {
        private readonly TKDKDbContext _context;

        public TarimCevreIklimOrganikTarimRepository(
            TKDKDbContext context)
        {
            _context = context;
        }

        public async Task<List<TarimCevreIklimOrganikTarim>>
            GetAllAsync()
        {
            return await _context.TarimCevreIklimOrganikTarimlar
                .AsNoTracking()
                .OrderBy(x => x.Sira)
                .ThenBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<List<TarimCevreIklimOrganikTarim>>
            GetAktifAsync()
        {
            return await _context.TarimCevreIklimOrganikTarimlar
                .AsNoTracking()
                .Where(x => x.Aktif)
                .OrderBy(x => x.Sira)
                .ThenBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<TarimCevreIklimOrganikTarim?>
            GetByIdAsync(int id)
        {
            return await _context.TarimCevreIklimOrganikTarimlar
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(
            TarimCevreIklimOrganikTarim entity)
        {
            await _context.TarimCevreIklimOrganikTarimlar
                .AddAsync(entity);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(
            TarimCevreIklimOrganikTarim entity)
        {
            _context.TarimCevreIklimOrganikTarimlar.Update(entity);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.TarimCevreIklimOrganikTarimlar
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                return;

            _context.TarimCevreIklimOrganikTarimlar.Remove(entity);

            await _context.SaveChangesAsync();
        }
    }
}
