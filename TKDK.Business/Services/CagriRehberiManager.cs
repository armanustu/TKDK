using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Business.Interfaces;
using TKDK.DataAccess.Interfaces;
using TKDK.Entity.Entities;

namespace TKDK.Business.Services
{
   
        public class CagriRehberiManager : ICagriRehberiService
        {
            private readonly ICagriRehberiRepository _repository;

            public CagriRehberiManager(
                ICagriRehberiRepository repository)
            {
                _repository = repository;
            }

            public async Task<List<CagriRehberi>> GetAktifAsync()
            {
                return await _repository.GetAktifAsync();
            }

        public async Task<List<CagriRehberi>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<CagriRehberi?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(CagriRehberi rehber)
        {
            await _repository.UpdateAsync(rehber);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task AddAsync(CagriRehberi rehber)
        {
            await _repository.AddAsync(rehber);
        }

    }
    
}
