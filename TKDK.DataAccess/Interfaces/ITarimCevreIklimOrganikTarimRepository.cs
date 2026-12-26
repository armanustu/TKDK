using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Interfaces
{
    public interface ITarimCevreIklimOrganikTarimRepository
    {
        Task<List<TarimCevreIklimOrganikTarim>> GetAllAsync();

        Task<List<TarimCevreIklimOrganikTarim>> GetAktifAsync();

        Task<TarimCevreIklimOrganikTarim?> GetByIdAsync(int id);

        Task AddAsync(TarimCevreIklimOrganikTarim entity);

        Task UpdateAsync(TarimCevreIklimOrganikTarim entity);

        Task DeleteAsync(int id);
    }
}
