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
    public class UyeBasvuruService : IUyeBasvuruService
    {
        private readonly IUyeBasvuruRepository _repository;

        public UyeBasvuruService(
            IUyeBasvuruRepository repository)
        {
            _repository = repository;
        }

        public async Task EkleAsync(UyeBasvuru uyeBasvuru)
        {
            uyeBasvuru.OlusturmaTarihi = DateTime.Now;

            uyeBasvuru.Aktif = true;

            await _repository.EkleAsync(uyeBasvuru);
        }

        public async Task<UyeBasvuru?> GetirAsync(int id)
        {
            return await _repository.GetirAsync(id);
        }

        public async Task<List<UyeBasvuru>> ListeleAsync()
        {
            return await _repository.ListeleAsync();
        }
    }
}
