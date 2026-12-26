using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface ITarimBalikcilikUrunuService
    {
        Task<List<TarimBalikcilikUrunu>> GetAktifUrunlerAsync();

        Task<List<TarimBalikcilikUrunu>> GetAllAsync();

        Task<TarimBalikcilikUrunu?> GetByIdAsync(int id);

        Task UpdateAsync(TarimBalikcilikUrunu urun);

        Task DeleteAsync(int id);

        Task AddAsync(TarimBalikcilikUrunu urun);
    }
}
