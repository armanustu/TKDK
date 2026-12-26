using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface ICagriRehberiService
    {
        Task<List<CagriRehberi>> GetAktifAsync();


        Task<List<CagriRehberi>> GetAllAsync();

        Task<CagriRehberi?> GetByIdAsync(int id);

        Task UpdateAsync(CagriRehberi rehber);

        Task DeleteAsync(int id);
         Task AddAsync(CagriRehberi rehber);
    }
}
