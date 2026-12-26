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
    
        public class YonetimService : IYonetimService
        {
            private readonly IYonetimRepository _repository;

            public YonetimService(IYonetimRepository repository)
            {
                _repository = repository;
            }

            public List<Yonetim> GetAll()
            {
                return _repository.GetAll();
            }

            public Yonetim GetById(int id)
            {
                return _repository.GetById(id);
            }

            public Yonetim GetAktif()
            {
                return _repository.GetAktif();
            }

            public void Add(Yonetim yonetim)
            {
                _repository.Add(yonetim);
            }

            public void Update(Yonetim yonetim)
            {
                _repository.Update(yonetim);
            }

            public void Delete(int id)
            {
                var yonetim = _repository.GetById(id);

                if (yonetim != null)
                {
                    _repository.Delete(yonetim);
                }
            }
        }



    
}
