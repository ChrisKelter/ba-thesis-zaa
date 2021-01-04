using System.Collections.Generic;
using System.Threading.Tasks;
using AuthenticationService.Data.Model;

namespace AuthenticationService.Data.Manager
{
    public interface IProductManager
    {
        public Task<Product> Load(string id);
        public Task<List<Product>> All();
        public Task<Product> Save(Product product);
        public Task Remove(Product product);
        public Task<bool> HasUser(Product product, User user);
    }
}