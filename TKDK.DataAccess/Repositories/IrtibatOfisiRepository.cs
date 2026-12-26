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
    public class IrtibatOfisiRepository : IIrtibatOfisiRepository
    {
        private readonly TKDKDbContext _context;

        public IrtibatOfisiRepository(TKDKDbContext context)
        {
            _context = context;
        }

        public List<IrtibatOfisi> GetAll()
        {
            return _context.IrtibatOfisleri.ToList();
        }

        public IrtibatOfisi GetById(int id)
        {
            return _context.IrtibatOfisleri.Find(id);
        }

        public void Add(IrtibatOfisi entity)
        {
            _context.IrtibatOfisleri.Add(entity);
            _context.SaveChanges();
        }

        public void Update(IrtibatOfisi entity)
        {
            _context.IrtibatOfisleri.Update(entity);
            _context.SaveChanges();
        }

        public void Delete(IrtibatOfisi entity)
        {
            _context.IrtibatOfisleri.Remove(entity);
            _context.SaveChanges();
        }
    }
}
