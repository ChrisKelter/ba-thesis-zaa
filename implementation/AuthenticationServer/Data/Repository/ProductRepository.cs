using System;
using System.Threading.Tasks;
using AuthenticationService.Data.Model;

namespace AuthenticationService.Data.Repository
{
    public class ProductRepository : Repository<Product, string>
    {
        private readonly ZaaDbContext _zaaDbContext;
        
        public ProductRepository(ZaaDbContext zaaDbContext) : base(zaaDbContext)
        {
            _zaaDbContext = zaaDbContext;
        }

        public async Task<bool> Exists(Product product)
        {
            if (product == null)
            {
                throw new Exception($"{nameof(Exists)} product must not be null");
            }

            Product stored = await _zaaDbContext.Products.FindAsync(product.Id);
            return stored != null;
        }

        public async Task<bool> HasUser(Product product, User user)
        {
            if (product == null)
            {
                throw new Exception($"{nameof(HasUser)} product must not be null");
            }
            
            Product stored = await Get(product.Id);
            return stored.Users.Contains(user);
        }
    }
}