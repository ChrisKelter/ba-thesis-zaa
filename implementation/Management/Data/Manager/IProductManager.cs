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
        public Task<Product> UpdateUsers(Product request);

        public Task<List<Product>> LoadPaged(PagingRequestDTO pagingRequest);
        public Task<int> Count();
        public Task<int> Count(string filter);
    }
}