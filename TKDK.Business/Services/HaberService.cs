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
    public class HaberService : IHaberService
    {
        private readonly IHaberRepository _haberRepository;

        public HaberService(IHaberRepository haberRepository)
        {
            _haberRepository = haberRepository;
        }

        public List<Haber> GetAll()
        {
            return _haberRepository.GetAll();
        }

        public Haber? GetById(int id)
        {
            return _haberRepository.GetById(id);
        }

        public void Add(Haber haber)
        {
            _haberRepository.Add(haber);
        }

        public void Update(Haber haber)
        {
            _haberRepository.Update(haber);
        }

        public void Delete(int id)
        {
            var haber = _haberRepository.GetById(id);

            if (haber != null)
            {
                _haberRepository.Delete(haber);
            }
        }
    }
}
