using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Interfaces
{
    public interface IYonetimRepository
    {
        List<Yonetim> GetAll();
        Yonetim GetById(int id);
        Yonetim GetAktif();

        void Add(Yonetim yonetim);
        void Update(Yonetim yonetim);
        void Delete(Yonetim yonetim);
    }
}
