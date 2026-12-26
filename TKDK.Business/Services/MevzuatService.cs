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

    public class MevzuatService : IMevzuatService
    {
        private readonly IMevzuatRepository _mevzuatRepository;

        public MevzuatService(IMevzuatRepository mevzuatRepository)
        {
            _mevzuatRepository = mevzuatRepository;
        }

        public async Task<List<Mevzuat>> GetAllAsync()
        {
            return await _mevzuatRepository.GetAllAsync();
        }

        public async Task<List<Mevzuat>> GetAktifMevzuatlarAsync()
        {
            return await _mevzuatRepository.GetAktifMevzuatlarAsync();
        }

        public async Task<Mevzuat?> GetByIdAsync(int id)
        {
            return await _mevzuatRepository.GetByIdAsync(id);
        }

        public async Task<List<Mevzuat>> GetByKategoriAsync(string kategori)
        {
            return await _mevzuatRepository.GetByKategoriAsync(kategori);
        }

        public async Task AddAsync(Mevzuat mevzuat)
        {
            await _mevzuatRepository.AddAsync(mevzuat);
            await _mevzuatRepository.SaveChangesAsync();
        }

        public async Task UpdateAsync(Mevzuat mevzuat)
        {
            _mevzuatRepository.Update(mevzuat);
            await _mevzuatRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var mevzuat = await _mevzuatRepository.GetByIdAsync(id);

            if (mevzuat == null)
                return;

            _mevzuatRepository.Delete(mevzuat);
            await _mevzuatRepository.SaveChangesAsync();
        }
    }

}
