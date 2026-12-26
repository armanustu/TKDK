using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface IIlKoordinatorluguService
    {
        List<IlKoordinatorlugu> GetAll();

        IlKoordinatorlugu? GetById(int id);

        void Add(IlKoordinatorlugu entity);

        void Update(IlKoordinatorlugu entity);

        void Delete(int id);
    }
}
