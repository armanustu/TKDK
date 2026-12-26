using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface IBasvuruService
    {
       
            Task<List<Basvuru>> GetAllAsync();
            Task<Basvuru?> GetByIdAsync(int id);
            Task AddAsync(Basvuru basvuru);
            Task UpdateAsync(Basvuru basvuru);
            Task DeleteAsync(int id);
        
    }
}
