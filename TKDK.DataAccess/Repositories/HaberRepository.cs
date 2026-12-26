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
    public class HaberRepository : IHaberRepository
    {
        private readonly TKDKDbContext _context;

        public HaberRepository(TKDKDbContext context)
        {
            _context = context;
        }

        public List<Haber> GetAll()
        {
            return _context.Haberler
                .OrderByDescending(x => x.Tarih)
                .ToList();
        }

        public Haber? GetById(int id)
        {
            return _context.Haberler
                .FirstOrDefault(x => x.Id == id);
        }

        public void Add(Haber haber)
        {
            _context.Haberler.Add(haber);
            _context.SaveChanges();
        }

        public void Update(Haber haber)
        {
            var mevcutHaber = _context.Haberler
                .FirstOrDefault(x => x.Id == haber.Id);

            if (mevcutHaber == null)
            {
                return;
            }

            mevcutHaber.Baslik = haber.Baslik;
            mevcutHaber.Icerik = haber.Icerik;
            mevcutHaber.Tarih = haber.Tarih;
            mevcutHaber.Aktif = haber.Aktif;
            mevcutHaber.ResimYolu = haber.ResimYolu;

            _context.SaveChanges();
        }

        public void Delete(Haber haber)
        {
            var mevcutHaber = _context.Haberler
                .FirstOrDefault(x => x.Id == haber.Id);

            if (mevcutHaber == null)
            {
                return;
            }

            _context.Haberler.Remove(mevcutHaber);
            _context.SaveChanges();
        }
    }
}
