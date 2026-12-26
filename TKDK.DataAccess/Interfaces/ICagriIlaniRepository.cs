using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Interfaces
{
    public interface ICagriIlaniRepository
    {
        Task<List<CagriIlani>> GetAktifAsync();
        Task<List<CagriIlani>> GetAllAsync();
        Task<CagriIlani?> GetByIdAsync(int id);
        Task AddAsync(CagriIlani ilan);
        Task UpdateAsync(CagriIlani ilan);
        Task DeleteAsync(int id);
    }
}
