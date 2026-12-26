using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface IBaskanlikService
    {
        List<Baskanlik> GetAll();

        Baskanlik GetById(int id);

        void Add(Baskanlik baskanlik);

        void Update(Baskanlik baskanlik);

        void Delete(int id);
        Baskanlik GetAktif();

       
    }
}
