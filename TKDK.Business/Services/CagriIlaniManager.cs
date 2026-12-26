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
    public class CagriIlaniManager : ICagriIlaniService
    {
        private readonly ICagriIlaniRepository _repository;

        public CagriIlaniManager(
            ICagriIlaniRepository repository)
        {
            _repository = repository;
        }

       

        public async Task<List<CagriIlani>> GetAktifAsync()
        {
            return await _repository.GetAktifAsync();
        }
        public Task<List<CagriIlani>> GetAllAsync()
           => _repository.GetAllAsync();

        public Task<CagriIlani?> GetByIdAsync(int id)
            => _repository.GetByIdAsync(id);

        public Task AddAsync(CagriIlani ilan)
            => _repository.AddAsync(ilan);

        public Task UpdateAsync(CagriIlani ilan)
            => _repository.UpdateAsync(ilan);

        public Task DeleteAsync(int id)
            => _repository.DeleteAsync(id);


    }
}
