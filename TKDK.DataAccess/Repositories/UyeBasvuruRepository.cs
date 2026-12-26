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

    public class UyeBasvuruRepository : IUyeBasvuruRepository
    {
        private readonly TKDKDbContext _context;

        public UyeBasvuruRepository(TKDKDbContext context)
        {
            _context = context;
        }

        public async Task EkleAsync(UyeBasvuru uyeBasvuru)
        {
            await _context.UyeBasvurulari.AddAsync(uyeBasvuru);
            await _context.SaveChangesAsync();
        }

        public async Task<UyeBasvuru?> GetirAsync(int id)
        {
            return await _context.UyeBasvurulari
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<UyeBasvuru>> ListeleAsync()
        {
            return await _context.UyeBasvurulari
                .AsNoTracking()
                .OrderByDescending(x => x.OlusturmaTarihi)
                .ToListAsync();
        }
    }




}
