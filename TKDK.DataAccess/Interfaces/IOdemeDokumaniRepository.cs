using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.DataAccess.Interfaces
{
    public interface IOdemeDokumaniRepository
    {
        Task<List<OdemeDokumani>> TumunuGetirAsync();

        Task<List<OdemeDokumani>> AktifleriGetirAsync();

        Task<OdemeDokumani?> IdIleGetirAsync(int id);

        Task EkleAsync(OdemeDokumani entity);

        Task GuncelleAsync(OdemeDokumani entity);

        Task SilAsync(OdemeDokumani entity);
    }
}
