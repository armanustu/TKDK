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

    namespace TKDK.Business.Services
    {
        public class ProtokolService : IProtokolService
        {
            private readonly IProtokolRepository _protokolRepository;

            public ProtokolService(IProtokolRepository protokolRepository)
            {
                _protokolRepository = protokolRepository;
            }

            public async Task<List<Protokol>> GetAllAsync()
            {
                return await _protokolRepository.GetAllAsync();
            }

            public async Task<Protokol?> GetByIdAsync(int id)
            {
                return await _protokolRepository.GetByIdAsync(id);
            }

            public async Task AddAsync(Protokol protokol)
            {
                await _protokolRepository.AddAsync(protokol);
            }

            public async Task UpdateAsync(Protokol protokol)
            {
                await _protokolRepository.UpdateAsync(protokol);
            }

            public async Task DeleteAsync(int id)
            {
                await _protokolRepository.DeleteAsync(id);
            }
        }
    }

}
