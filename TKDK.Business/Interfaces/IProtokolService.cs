using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface IProtokolService
    {
        Task<List<Protokol>> GetAllAsync();
        Task<Protokol?> GetByIdAsync(int id);
        Task AddAsync(Protokol protokol);
        Task UpdateAsync(Protokol protokol);
        Task DeleteAsync(int id);
    }
}
