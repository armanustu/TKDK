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
    public class TarimCevreIklimOrganikTarimService
         : ITarimCevreIklimOrganikTarimService
    {
        private readonly ITarimCevreIklimOrganikTarimRepository
            _repository;

        public TarimCevreIklimOrganikTarimService(
            ITarimCevreIklimOrganikTarimRepository repository)
        {
            _repository = repository;
        }

        public Task<List<TarimCevreIklimOrganikTarim>> GetAllAsync()
        {
            return _repository.GetAllAsync();
        }

        public Task<List<TarimCevreIklimOrganikTarim>> GetAktifAsync()
        {
            return _repository.GetAktifAsync();
        }

        public Task<TarimCevreIklimOrganikTarim?> GetByIdAsync(int id)
        {
            return _repository.GetByIdAsync(id);
        }

        public Task AddAsync(TarimCevreIklimOrganikTarim entity)
        {
            return _repository.AddAsync(entity);
        }

        public Task UpdateAsync(TarimCevreIklimOrganikTarim entity)
        {
            return _repository.UpdateAsync(entity);
        }

        public Task DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }
    }
}
