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
    public class SozlesmeDokumaniRepository: ISozlesmeDokumaniRepository
    {
        private readonly TKDKDbContext _context;

        public SozlesmeDokumaniRepository(TKDKDbContext context)
        {
            _context = context;
        }

        public async Task<List<SozlesmeDokumani>> GetAllAsync()
        {
            return await _context.SozlesmeDokumanlari
                .AsNoTracking()
                .OrderBy(x => x.Sira)
                .ThenByDescending(x => x.YayinTarihi)
                .ToListAsync();
        }

        public async Task<SozlesmeDokumani?> GetByIdAsync(int id)
        {
            return await _context.SozlesmeDokumanlari
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(SozlesmeDokumani entity)
        {
            await _context.SozlesmeDokumanlari.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SozlesmeDokumani entity)
        {
            _context.SozlesmeDokumanlari.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(SozlesmeDokumani entity)
        {
            _context.SozlesmeDokumanlari.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
