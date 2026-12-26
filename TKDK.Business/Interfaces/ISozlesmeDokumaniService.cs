using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TKDK.Entity.Entities;

namespace TKDK.Business.Interfaces
{
    public interface ISozlesmeDokumaniService
    {

        Task<List<SozlesmeDokumani>> GetAllAsync();
        Task<SozlesmeDokumani?> GetByIdAsync(int id);
        Task AddAsync(SozlesmeDokumani entity);
        Task UpdateAsync(SozlesmeDokumani entity);
        Task DeleteAsync(SozlesmeDokumani entity);


    }
}
