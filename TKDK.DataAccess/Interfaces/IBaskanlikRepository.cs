using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Interfaces
{

    public interface IBaskanlikRepository
    {
        List<Baskanlik> GetAll();

        Baskanlik GetById(int id);

        void Add(Baskanlik baskanlik);

        void Update(Baskanlik baskanlik);

        void Delete(Baskanlik baskanlik);  
        Baskanlik GetAktif();
    }
}
