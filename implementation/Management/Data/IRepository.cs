using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Management.Data
{
    public interface IRepository<TE, TK>
    {
        Task<List<TE>> GetAll();
        Task<TE?> Get(TK key);
        Task<TE> Add(TE entity);
        Task<TE> Update(TE entity);
        Task Delete(TE entity);
        Task Reload(TE entity);

        Task<bool> Exists(TK key);

        public Task<List<TE>> Paged(int page, int pageSize, string? orderBy, string? sortOrder);
        public Task<int> Count();
    }
}