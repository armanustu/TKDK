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
    
        public class YonetimRepository : IYonetimRepository
        {
            private readonly TKDKDbContext _context;

            public YonetimRepository(TKDKDbContext context)
            {
                _context = context;
            }

            public List<Yonetim> GetAll()
            {
                return _context.Yonetimler.ToList();
            }

            public Yonetim GetById(int id)
            {
                return _context.Yonetimler
                    .FirstOrDefault(x => x.Id == id);
            }

            public Yonetim GetAktif()
            {
                return _context.Yonetimler
                    .FirstOrDefault(x => x.Aktif);
            }

            public void Add(Yonetim yonetim)
            {
                _context.Yonetimler.Add(yonetim);
                _context.SaveChanges();
            }

            public void Update(Yonetim yonetim)
            {
                _context.Yonetimler.Update(yonetim);
                _context.SaveChanges();
            }

            public void Delete(Yonetim yonetim)
            {
                _context.Yonetimler.Remove(yonetim);
                _context.SaveChanges();
            }
        }
}
