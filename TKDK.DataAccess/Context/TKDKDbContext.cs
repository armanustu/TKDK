using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;


namespace TKDK.DataAccess.Context
{
  
        public class TKDKDbContext : IdentityDbContext<IdentityUser>
    {
            public TKDKDbContext(DbContextOptions<TKDKDbContext> options)
                : base(options)
            {
            }



        
        public DbSet<TarimCevreIklimOrganikTarim>TarimCevreIklimOrganikTarimlar{ get; set; }
        public DbSet<Duyuru> Duyurular { get; set; }
           public DbSet<Baskanlik> Baskanliklar { get; set; }
           public DbSet<Yonetim> Yonetimler { get; set; }
           public DbSet<Birim> Birimler { get; set; }
            public DbSet<Mevzuat> Mevzuatlar { get; set; }
           public DbSet<PolitikaBelgesi> PolitikaBelgeleri { get; set; }

        public DbSet<TarimsalIsletmeSektor> TarimsalIsletmeSektorleri
            => Set<TarimsalIsletmeSektor>();

        public DbSet<TarimBalikcilikUrunu> TarimBalikcilikUrunleri { get; set; }
        public DbSet<IrtibatOfisi> IrtibatOfisleri { get; set; }

        public DbSet<CagriIlani> CagriIlanlari { get; set; }

        public DbSet<CagriRehberi> CagriRehberleri { get; set; }
        public DbSet<Protokol> Protokoller { get; set; }
        public DbSet<Basvuru> Basvurular { get; set; }
        public DbSet<UyeBasvuru> UyeBasvurulari { get; set; }
        public DbSet<OdemeDokumani> OdemeDokumanlari { get; set; }
        public DbSet<SozlesmeDokumani> SozlesmeDokumanlari { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Haber> Haberler { get; set; }
        public DbSet<IlKoordinatorlugu> IlKoordinatorlukleri { get; set; }

    }

}
