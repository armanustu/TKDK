using Microsoft.EntityFrameworkCore;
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

    public class TarimBalikcilikUrunuService
        : ITarimBalikcilikUrunuService
    {
        private readonly ITarimBalikcilikUrunuRepository _repository;

        public TarimBalikcilikUrunuService(
            ITarimBalikcilikUrunuRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TarimBalikcilikUrunu>>
            GetAktifUrunlerAsync()
        {
            return await _repository.GetAktifUrunlerAsync();
        }



        public Task AddAsync(TarimBalikcilikUrunu urun)
        {
            return _repository.AddAsync(urun);
        }


        public async Task<List<TarimBalikcilikUrunu>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<TarimBalikcilikUrunu?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(TarimBalikcilikUrunu urun)
        {
            await _repository.UpdateAsync(urun);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }



    }
}
