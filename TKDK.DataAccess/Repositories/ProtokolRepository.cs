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

        public class ProtokolRepository : IProtokolRepository
        {
            private readonly TKDKDbContext _context;

            public ProtokolRepository(TKDKDbContext context)
            {
                _context = context;
            }

            public async Task<List<Protokol>> GetAllAsync()
            {
                return await _context.Protokoller
                    .OrderBy(x => x.Sira)
                    .ThenBy(x => x.BankaAdi)
                    .ToListAsync();
            }

            public async Task<Protokol?> GetByIdAsync(int id)
            {
                return await _context.Protokoller
                    .FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task AddAsync(Protokol protokol)
            {
                _context.Protokoller.Add(protokol);
                await _context.SaveChangesAsync();
            }

          
            public async Task UpdateAsync(Protokol protokol)
            {
                var mevcutProtokol = await _context.Protokoller
                    .FirstOrDefaultAsync(x => x.Id == protokol.Id);

                if (mevcutProtokol == null)
                {
                    throw new Exception("Güncellenecek protokol kaydı bulunamadı.");
                }

                mevcutProtokol.BankaAdi = protokol.BankaAdi;
                mevcutProtokol.Aciklama = protokol.Aciklama;
                mevcutProtokol.WebAdresi = protokol.WebAdresi;
                mevcutProtokol.Aktif = protokol.Aktif;
                mevcutProtokol.Sira = protokol.Sira;

                await _context.SaveChangesAsync();
            }


            public async Task DeleteAsync(int id)
            {
                var protokol = await _context.Protokoller.FindAsync(id);

                if (protokol == null)
                    return;

                _context.Protokoller.Remove(protokol);
                await _context.SaveChangesAsync();
            }
        }
    

}
