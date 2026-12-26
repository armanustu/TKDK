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
    public class IrtibatOfisiManager : IIrtibatOfisiService
    {
        private readonly IIrtibatOfisiRepository _repository;

        public IrtibatOfisiManager(IIrtibatOfisiRepository repository)
        {
            _repository = repository;
        }

        public List<IrtibatOfisi> GetAll()
        {
            return _repository.GetAll();
        }

        public IrtibatOfisi GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(IrtibatOfisi entity)
        {
            _repository.Add(entity);
        }

        public void Update(IrtibatOfisi entity)
        {
            _repository.Update(entity);
        }

        public void Delete(IrtibatOfisi entity)
        {
            _repository.Delete(entity);
        }
    }
}
