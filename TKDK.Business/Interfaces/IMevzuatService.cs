using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface IMevzuatService
    {
        Task<List<Mevzuat>> GetAllAsync();
        Task<List<Mevzuat>> GetAktifMevzuatlarAsync();
        Task<Mevzuat?> GetByIdAsync(int id);
        Task<List<Mevzuat>> GetByKategoriAsync(string kategori);
        Task AddAsync(Mevzuat mevzuat);
        Task UpdateAsync(Mevzuat mevzuat);
        Task DeleteAsync(int id);
    }
}
