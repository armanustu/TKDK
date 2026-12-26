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
    
    public class BaskanlikService : IBaskanlikService
    {
        private readonly IBaskanlikRepository _repository;

        public BaskanlikService(IBaskanlikRepository repository)
        {
            _repository = repository;
        }

        public List<Baskanlik> GetAll()
        {
            return _repository.GetAll();
        }

        public Baskanlik GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(Baskanlik baskanlik)
        {
            _repository.Add(baskanlik);
        }

        public void Update(Baskanlik baskanlik)
        {
            _repository.Update(baskanlik);
        }

        public void Delete(int id)
        {
            var baskanlik = _repository.GetById(id);

            if (baskanlik != null)
            {
                _repository.Delete(baskanlik);
            }
        }
        public Baskanlik GetAktif()
        {
            return _repository.GetAktif();
        }
    }




}
