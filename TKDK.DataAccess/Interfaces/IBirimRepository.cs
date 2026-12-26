using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Interfaces
{
    public interface IBirimRepository
    {
        Task<List<Birim>> GetAllAsync();

        Task<List<Birim>> GetAktifBirimlerAsync();

        Task<Birim?> GetByIdAsync(int id);

        Task<List<Birim>> GetByKategoriAsync(string kategori);

        Task AddAsync(Birim birim);

        Task UpdateAsync(Birim birim);

        Task DeleteAsync(int id);

        Task SaveChangesAsync();
    }
}
