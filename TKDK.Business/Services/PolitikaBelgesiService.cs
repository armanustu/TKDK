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
   

        public class PolitikaBelgesiService : IPolitikaBelgesiService
        {
            private readonly IPolitikaBelgesiRepository _repository;

            public PolitikaBelgesiService(
                IPolitikaBelgesiRepository repository)
            {
                _repository = repository;
            }

            public async Task<List<PolitikaBelgesi>> GetAllAsync()
            {
                return await _repository.GetAllAsync();
            }

            public async Task<List<PolitikaBelgesi>> GetAktifAsync()
            {
                return await _repository.GetAktifAsync();
            }

            public async Task<PolitikaBelgesi?> GetByIdAsync(int id)
            {
                return await _repository.GetByIdAsync(id);
            }

            public async Task AddAsync(PolitikaBelgesi politika)
            {
                await _repository.AddAsync(politika);
                await _repository.SaveChangesAsync();
            }

            public async Task UpdateAsync(PolitikaBelgesi politika)
            {
                _repository.Update(politika);
                await _repository.SaveChangesAsync();
            }

            public async Task DeleteAsync(int id)
            {
                var politika = await _repository.GetByIdAsync(id);

                if (politika == null)
                    return;

                _repository.Delete(politika);
                await _repository.SaveChangesAsync();
            }
        }



    
}
