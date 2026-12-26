using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Interfaces
{
    public interface ICagriRehberiRepository
    {
        Task<List<CagriRehberi>> GetAktifAsync();

        Task<List<CagriRehberi>> GetAllAsync();

        Task<CagriRehberi?> GetByIdAsync(int id);

        Task UpdateAsync(CagriRehberi rehber);

        Task DeleteAsync(int id);
        Task AddAsync(CagriRehberi rehber);
      

    }
}
