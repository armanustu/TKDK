using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface IHaberService
    {
        List<Haber> GetAll();

        Haber? GetById(int id);

        void Add(Haber haber);

        void Update(Haber haber);

        void Delete(int id);
    }
}
