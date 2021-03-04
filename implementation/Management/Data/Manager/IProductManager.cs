using System.Collections.Generic;
using System.Threading.Tasks;
using Management.Controllers.DTO;
using Management.Data.Model;

namespace Management.Data.Manager
{
    public interface IProductManager
    {
        public Task<Product?> Load(string id);
        public Task<List<Product>> All();
        public Task<Product?> Save(Product product);
        public Task Remove(Product product);
        public Task<bool> HasUser(Product product, User user);
        public Task<PagingResponseDTO<Product>> LoadPaged(PagingRequestDTO pagingRequest);
        public Task<long> Count();
        public Task<long> Count(string filter);
        public Task Reload(Product product);
    }
}