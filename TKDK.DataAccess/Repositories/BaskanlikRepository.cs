using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.DataAccess.Context;
using TKDK.DataAccess.Interfaces;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Repositories
{
    public class BaskanlikRepository : IBaskanlikRepository
    {
        private readonly TKDKDbContext _context;

        public BaskanlikRepository(TKDKDbContext context)
        {
            _context = context;
        }

        public List<Baskanlik> GetAll()
        {
            return _context.Baskanliklar.ToList();
        }

        public Baskanlik GetById(int id)
        {
            return _context.Baskanliklar.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Baskanlik baskanlik)
        {
            _context.Baskanliklar.Add(baskanlik);
            _context.SaveChanges();
        }

        public void Update(Baskanlik baskanlik)
        {
            _context.Baskanliklar.Update(baskanlik);
            _context.SaveChanges();
        }

        public void Delete(Baskanlik baskanlik)
        {
            _context.Baskanliklar.Remove(baskanlik);
            _context.SaveChanges();
        }
        public Baskanlik GetAktif()
        {
            return _context.Baskanliklar
                .FirstOrDefault(x => x.Aktif);
        }
    }
}
