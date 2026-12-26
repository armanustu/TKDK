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
   
        public class BirimService : IBirimService
        {
            private readonly IBirimRepository _birimRepository;

            public BirimService(IBirimRepository birimRepository)
            {
                _birimRepository = birimRepository;
            }

            public async Task<List<Birim>> GetAllAsync()
            {
                return await _birimRepository.GetAllAsync();
            }

            public async Task<List<Birim>> GetAktifBirimlerAsync()
            {
                return await _birimRepository.GetAktifBirimlerAsync();
            }

            public async Task<Birim?> GetByIdAsync(int id)
            {
                return await _birimRepository.GetByIdAsync(id);
            }

            public async Task<List<Birim>> GetByKategoriAsync(string kategori)
            {
                if (string.IsNullOrWhiteSpace(kategori))
                {
                    return new List<Birim>();
                }

                return await _birimRepository.GetByKategoriAsync(
                    kategori.Trim().ToLowerInvariant());
            }

            public async Task AddAsync(Birim birim)
            {
                ArgumentNullException.ThrowIfNull(birim);

                await _birimRepository.AddAsync(birim);
                await _birimRepository.SaveChangesAsync();
            }

            public async Task UpdateAsync(Birim birim)
            {
                ArgumentNullException.ThrowIfNull(birim);

                await _birimRepository.UpdateAsync(birim);
                await _birimRepository.SaveChangesAsync();
            }

            public async Task DeleteAsync(int id)
            {
                await _birimRepository.DeleteAsync(id);
                await _birimRepository.SaveChangesAsync();
            }
        }
}
