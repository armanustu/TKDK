using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface IUyeBasvuruService
    {
        Task EkleAsync(UyeBasvuru uyeBasvuru);

        Task<UyeBasvuru?> GetirAsync(int id);

        Task<List<UyeBasvuru>> ListeleAsync();
    }
}
