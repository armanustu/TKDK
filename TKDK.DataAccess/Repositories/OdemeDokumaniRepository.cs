using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static TKDK.DataAccess.Repositories.OdemeDokumaniRepository;
using TKDK.DataAccess.Context;
using TKDK.Entity.Entities;
using TKDK.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;
using TKDK.Entity.Enums;

namespace TKDK.DataAccess.Repositories
{ 
        public class OdemeDokumaniRepository : IOdemeDokumaniRepository
        {
            private readonly TKDKDbContext _context;

            public OdemeDokumaniRepository(TKDKDbContext context)
            {
                _context = context;
            }

            public async Task<List<OdemeDokumani>> TumunuGetirAsync()
            {
                return await _context.OdemeDokumanlari
                    .OrderBy(x => x.Sira)
                    .ThenByDescending(x => x.YayinTarihi)
                    .ToListAsync();
            }

        public async Task<List<OdemeDokumani>> AktifleriGetirAsync()
        {
            return await _context.OdemeDokumanlari
                .Where(x => x.Durum == OdemeDokumaniDurum.Aktif)
                .OrderBy(x => x.Sira)
                .ThenByDescending(x => x.YayinTarihi)
                .ToListAsync();
        }

        public async Task<OdemeDokumani?> IdIleGetirAsync(int id)
            {
                return await _context.OdemeDokumanlari
                    .FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task EkleAsync(OdemeDokumani entity)
            {
                await _context.OdemeDokumanlari.AddAsync(entity);
                await _context.SaveChangesAsync();
            }

            public async Task GuncelleAsync(OdemeDokumani entity)
            {
                _context.OdemeDokumanlari.Update(entity);
                await _context.SaveChangesAsync();
            }

            public async Task SilAsync(OdemeDokumani entity)
            {
                _context.OdemeDokumanlari.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

}
