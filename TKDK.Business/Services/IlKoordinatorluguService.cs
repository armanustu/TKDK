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
    public class IlKoordinatorluguService : IIlKoordinatorluguService
    {
        private readonly IIlKoordinatorluguRepository _repository;

        public IlKoordinatorluguService(
            IIlKoordinatorluguRepository repository)
        {
            _repository = repository;
        }

        public List<IlKoordinatorlugu> GetAll()
        {
            return _repository.GetAll()
                .Where(x => x.Aktif)
                .OrderBy(x => x.Sira)
                .ThenBy(x => x.Sehir)
                .ToList();
        }

        public IlKoordinatorlugu? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(IlKoordinatorlugu entity)
        {
            _repository.Add(entity);
        }

        public void Update(IlKoordinatorlugu entity)
        {
            _repository.Update(entity);
        }

        public void Delete(int id)
        {
            var entity = _repository.GetById(id);

            if (entity is not null)
            {
                _repository.Delete(entity);
            }
        }
    }
}
