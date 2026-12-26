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
  
        public class BasvuruService : IBasvuruService
        {
            private readonly IBasvuruRepository _repository;

            public BasvuruService(IBasvuruRepository repository)
            {
                _repository = repository;
            }

            public Task<List<Basvuru>> GetAllAsync()
            {
                return _repository.GetAllAsync();
            }

            public Task<Basvuru?> GetByIdAsync(int id)
            {
                return _repository.GetByIdAsync(id);
            }

            public Task AddAsync(Basvuru basvuru)
            {
                return _repository.AddAsync(basvuru);
            }

            public Task UpdateAsync(Basvuru basvuru)
            {
                return _repository.UpdateAsync(basvuru);
            }

            public Task DeleteAsync(int id)
            {
                return _repository.DeleteAsync(id);
            }
        }
    }


