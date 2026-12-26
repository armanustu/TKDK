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
    public class DuyuruRepository : IDuyuruRepository
    {
        private readonly TKDKDbContext _context;

        public DuyuruRepository(TKDKDbContext context)
        {
            _context = context;
        }

        public List<Duyuru> GetAll()
        {
            return _context.Duyurular.ToList();
        } 

        public Duyuru GetById(int id)
        {
            return _context.Duyurular.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Duyuru duyuru)
        {
            _context.Duyurular.Add(duyuru);
            _context.SaveChanges();
        }

        public void Update(Duyuru duyuru)
        {
            var mevcutDuyuru = _context.Duyurular
                .FirstOrDefault(x => x.Id == duyuru.Id);

            if (mevcutDuyuru == null)
            {
                throw new Exception("Güncellenecek duyuru bulunamadı.");
            }

            mevcutDuyuru.Baslik = duyuru.Baslik;
            mevcutDuyuru.Ozet = duyuru.Ozet;
            mevcutDuyuru.Icerik = duyuru.Icerik;
            mevcutDuyuru.Tarih = duyuru.Tarih;
            mevcutDuyuru.Saat = duyuru.Saat;
            mevcutDuyuru.Aktif = duyuru.Aktif;
            mevcutDuyuru.Kategori = duyuru.Kategori;

            _context.SaveChanges();
        }

        public void Delete(Duyuru duyuru)
        {
            _context.Duyurular.Remove(duyuru);
            _context.SaveChanges();
        }
        public List<Duyuru> GetByKategori(string kategori)
        {
            return _context.Duyurular
                .Where(x => x.Kategori == kategori)
                .OrderByDescending(x => x.Tarih)
                .ToList();
        }
    }
}
