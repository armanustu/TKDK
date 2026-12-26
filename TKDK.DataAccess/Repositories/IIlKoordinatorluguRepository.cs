using Microsoft.EntityFrameworkCore;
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
    public class IlKoordinatorluguRepository : IIlKoordinatorluguRepository
    {
        private readonly TKDKDbContext _context;

        public IlKoordinatorluguRepository(TKDKDbContext context)
        {
            _context = context;
        }

        public List<IlKoordinatorlugu> GetAll()
        {
            return _context.IlKoordinatorlukleri
                .AsNoTracking()
                .OrderBy(x => x.Sira)
                .ThenBy(x => x.Sehir)
                .ToList();
        }

        public IlKoordinatorlugu? GetById(int id)
        {
            return _context.IlKoordinatorlukleri
                .FirstOrDefault(x => x.Id == id);
        }

        public void Add(IlKoordinatorlugu entity)
        {
            _context.IlKoordinatorlukleri.Add(entity);
            _context.SaveChanges();
        }

        public void Update(IlKoordinatorlugu entity)
        {
            _context.IlKoordinatorlukleri.Update(entity);
            _context.SaveChanges();
        }

        public void Delete(IlKoordinatorlugu entity)
        {
            _context.IlKoordinatorlukleri.Remove(entity);
            _context.SaveChanges();
        }
    }
}
