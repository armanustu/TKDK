using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Interfaces
{
    public interface IDuyuruRepository
    {
        List<Duyuru> GetAll();
        Duyuru GetById(int id);
        void Add(Duyuru duyuru);
        void Update(Duyuru duyuru);
        void Delete(Duyuru duyuru);
        List<Duyuru> GetByKategori(string kategori);
    }
}
