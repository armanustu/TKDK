using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface ITarimsalIsletmeSektorService
    {

        Task<List<TarimsalIsletmeSektor>> GetAllAsync();

        Task<TarimsalIsletmeSektor?> GetByIdAsync(int id);

        Task<List<TarimsalIsletmeSektor>> GetAktifSektorlerAsync();
        Task UpdateAsync(TarimsalIsletmeSektor sektor);
        Task AddAsync(TarimsalIsletmeSektor sektor);
        Task DeleteAsync(int id);

    }
}
