using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Interfaces
{
    public interface IMevzuatRepository
    {
        Task<List<Mevzuat>> GetAllAsync();
        Task<List<Mevzuat>> GetAktifMevzuatlarAsync();
        Task<Mevzuat?> GetByIdAsync(int id);
        Task<List<Mevzuat>> GetByKategoriAsync(string kategori);
        Task AddAsync(Mevzuat mevzuat);
        void Update(Mevzuat mevzuat);
        void Delete(Mevzuat mevzuat);
        Task SaveChangesAsync();
    }
}
