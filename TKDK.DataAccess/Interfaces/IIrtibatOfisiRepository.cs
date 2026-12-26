using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Interfaces
{
    public interface IIrtibatOfisiRepository
    {
        List<IrtibatOfisi> GetAll();

        IrtibatOfisi GetById(int id);

        void Add(IrtibatOfisi entity);

        void Update(IrtibatOfisi entity);

        void Delete(IrtibatOfisi entity);
    }
}
