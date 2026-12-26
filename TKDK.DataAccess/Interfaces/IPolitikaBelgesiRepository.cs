using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Interfaces
{
    public interface IPolitikaBelgesiRepository
    {
        Task<List<PolitikaBelgesi>> GetAllAsync();

        Task<List<PolitikaBelgesi>> GetAktifAsync();

        Task<PolitikaBelgesi?> GetByIdAsync(int id);

        Task AddAsync(PolitikaBelgesi politika);

        void Update(PolitikaBelgesi politika);

        void Delete(PolitikaBelgesi politika);

        Task SaveChangesAsync();
    }
}
