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
        public class BasvuruRepository : IBasvuruRepository
        {
            private readonly TKDKDbContext _context;

            public BasvuruRepository(TKDKDbContext context)
            {
                _context = context;
            }

            public async Task<List<Basvuru>> GetAllAsync()
            {
                return await _context.Basvurular
                    .AsNoTracking()
                    .OrderByDescending(x => x.OlusturmaTarihi)
                    .ToListAsync();
            }

            public async Task<Basvuru?> GetByIdAsync(int id)
            {
                return await _context.Basvurular
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task AddAsync(Basvuru basvuru)
            {
                await _context.Basvurular.AddAsync(basvuru);
                await _context.SaveChangesAsync();
            }

            public async Task UpdateAsync(Basvuru basvuru)
            {
                var mevcut = await _context.Basvurular
                    .FirstOrDefaultAsync(x => x.Id == basvuru.Id);

                if (mevcut == null)
                    throw new InvalidOperationException(
                        "Başvuru kaydı bulunamadı.");

                mevcut.ProjeAdi = basvuru.ProjeAdi;
                mevcut.TedbirKodu = basvuru.TedbirKodu;
                mevcut.Durum = basvuru.Durum;

                await _context.SaveChangesAsync();
            }

            public async Task DeleteAsync(int id)
            {
                var basvuru = await _context.Basvurular
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (basvuru == null)
                    return;

                _context.Basvurular.Remove(basvuru);
                await _context.SaveChangesAsync();
            }
        }
    }


