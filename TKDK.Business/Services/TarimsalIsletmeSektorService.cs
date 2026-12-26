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

    public class TarimsalIsletmeSektorService: ITarimsalIsletmeSektorService
    {
        private readonly ITarimsalIsletmeSektorRepository _repository;

        public TarimsalIsletmeSektorService(
            ITarimsalIsletmeSektorRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TarimsalIsletmeSektor>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<TarimsalIsletmeSektor?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<List<TarimsalIsletmeSektor>>
            GetAktifSektorlerAsync()
        {
            return await _repository.GetAktifSektorlerAsync();
        }
        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task UpdateAsync(TarimsalIsletmeSektor sektor)
        {
            await _repository.UpdateAsync(sektor);
        }
        public async Task AddAsync(TarimsalIsletmeSektor sektor)
        {
            await _repository.AddAsync(sektor);
        }
    }
}
