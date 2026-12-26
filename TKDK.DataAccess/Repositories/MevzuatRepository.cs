using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.DataAccess.Context;
using TKDK.DataAccess.Interfaces;
using TKDK.Entity.Entities;
using Microsoft.EntityFrameworkCore;
namespace TKDK.DataAccess.Repositories
{
     public class MevzuatRepository : IMevzuatRepository
        {
            private readonly TKDKDbContext _context;

            public MevzuatRepository(TKDKDbContext context)
            {
                _context = context;
            }

            public async Task<List<Mevzuat>> GetAllAsync()
            {
                return await _context.Mevzuatlar
                    .OrderBy(x => x.Sira)
                    .ToListAsync();
            }

            public async Task<List<Mevzuat>> GetAktifMevzuatlarAsync()
            {
                return await _context.Mevzuatlar
                    .Where(x => x.Aktif)
                    .OrderBy(x => x.Sira)
                    .ToListAsync();
            }

            public async Task<Mevzuat?> GetByIdAsync(int id)
            {
                return await _context.Mevzuatlar
                    .FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task<List<Mevzuat>> GetByKategoriAsync(string kategori)
            {
                return await _context.Mevzuatlar
                    .Where(x => x.Aktif && x.Kategori == kategori)
                    .OrderBy(x => x.Sira)
                    .ToListAsync();
            }

            public async Task AddAsync(Mevzuat mevzuat)
            {
                await _context.Mevzuatlar.AddAsync(mevzuat);
            }

            public void Update(Mevzuat mevzuat)
            {
                _context.Mevzuatlar.Update(mevzuat);
            }

            public void Delete(Mevzuat mevzuat)
            {
                _context.Mevzuatlar.Remove(mevzuat);
            }

            public async Task SaveChangesAsync()
            {
                await _context.SaveChangesAsync();
            }
        }

}
