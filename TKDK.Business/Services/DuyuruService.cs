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
    public class DuyuruService : IDuyuruService
    {
        private readonly IDuyuruRepository _duyuruRepository;

        public DuyuruService(IDuyuruRepository duyuruRepository)
        {
            _duyuruRepository = duyuruRepository;
        }

        public List<Duyuru> GetAll()
        {
            return _duyuruRepository.GetAll();
        }

        public Duyuru GetById(int id)
        {
            return _duyuruRepository.GetById(id);
        }

        public void Add(Duyuru duyuru)
        {
            _duyuruRepository.Add(duyuru);
        }

        public void Update(Duyuru duyuru)
        {
            _duyuruRepository.Update(duyuru);
        }

        public void Delete(Duyuru duyuru)
        {
            _duyuruRepository.Delete(duyuru);
        }
        public List<Duyuru> GetByKategori(string kategori)
        {
            return _duyuruRepository.GetByKategori(kategori)
                .Where(x => x.Aktif)
                .ToList();
        }
    }
}
