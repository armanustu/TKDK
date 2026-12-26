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
    public class SozlesmeDokumaniService : ISozlesmeDokumaniService
    {
        private readonly ISozlesmeDokumaniRepository _repository;

        public SozlesmeDokumaniService(
            ISozlesmeDokumaniRepository repository)
        {
            _repository = repository;
        }

        public Task<List<SozlesmeDokumani>> GetAllAsync()
            => _repository.GetAllAsync();

        public Task<SozlesmeDokumani?> GetByIdAsync(int id)
            => _repository.GetByIdAsync(id);

        public Task AddAsync(SozlesmeDokumani entity)
            => _repository.AddAsync(entity);

        public Task UpdateAsync(SozlesmeDokumani entity)
            => _repository.UpdateAsync(entity);

        public Task DeleteAsync(SozlesmeDokumani entity)
            => _repository.DeleteAsync(entity);
    }
}
