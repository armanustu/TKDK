using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface IPolitikaBelgesiService
    {
        Task<List<PolitikaBelgesi>> GetAllAsync();

        Task<List<PolitikaBelgesi>> GetAktifAsync();

        Task<PolitikaBelgesi?> GetByIdAsync(int id);

        Task AddAsync(PolitikaBelgesi politika);

        Task UpdateAsync(PolitikaBelgesi politika);

        Task DeleteAsync(int id);
    }
}
