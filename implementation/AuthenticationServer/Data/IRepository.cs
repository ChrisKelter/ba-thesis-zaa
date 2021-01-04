using System.Collections.Generic;
using System.Threading.Tasks;

namespace AuthenticationService.Data
{
    public interface IRepository<TE, TK>
    {
        Task<List<TE>> GetAll();
        Task<TE> Get(TK key);
        Task<TE> Add(TE entity);
        Task<TE> Update(TE entity);
        Task<TE> Delete(TE entity);

        Task<bool> Exists(TK key);
    }
}