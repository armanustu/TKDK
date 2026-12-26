using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface IOdemeDokumaniService
    {
        Task<List<OdemeDokumani>> TumunuGetirAsync();

        Task<List<OdemeDokumani>> AktifleriGetirAsync();

        Task<OdemeDokumani?> IdIleGetirAsync(int id);

        Task EkleAsync(OdemeDokumani entity);

        Task GuncelleAsync(OdemeDokumani entity);

        Task SilAsync(int id);
    }
}
