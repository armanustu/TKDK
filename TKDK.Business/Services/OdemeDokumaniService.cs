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
    public class OdemeDokumaniService : IOdemeDokumaniService
    {
        private readonly IOdemeDokumaniRepository _repository;

        public OdemeDokumaniService(
            IOdemeDokumaniRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<OdemeDokumani>> TumunuGetirAsync()
        {
            return await _repository.TumunuGetirAsync();
        }

        public async Task<List<OdemeDokumani>> AktifleriGetirAsync()
        {
            return await _repository.AktifleriGetirAsync();
        }

        public async Task<OdemeDokumani?> IdIleGetirAsync(int id)
        {
            return await _repository.IdIleGetirAsync(id);
        }

        public async Task EkleAsync(OdemeDokumani entity)
        {
            entity.YayinTarihi = DateTime.Now;
            await _repository.EkleAsync(entity);
        }

        public async Task GuncelleAsync(OdemeDokumani entity)
        {
            await _repository.GuncelleAsync(entity);
        }

        public async Task SilAsync(int id)
        {
            var entity = await _repository.IdIleGetirAsync(id);

            if (entity == null)
                return;

            await _repository.SilAsync(entity);
        }
    }
}
