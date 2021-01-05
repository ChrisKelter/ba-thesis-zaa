using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AuthenticationService.Data.Model;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.Data.Repository
{
    public class ProductRepository : Repository<Product, string>
    {
        private readonly ZaaDbContext _zaaDbContext;
        
        public ProductRepository(ZaaDbContext zaaDbContext) : base(zaaDbContext)
        {
            _zaaDbContext = zaaDbContext;
        }
        
        public new async Task<List<Product>> GetAll()
        {
            try
            {
                return await _zaaDbContext.Set<Product>()
                    .Include(p => p.Users)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Couldn't retrieve entities: {ex.Message}");
            }
        }

        public new async Task<Product> Get(string key)
        {
            try
            {
                return await _zaaDbContext.Set<Product>()
                    .Include(p => p.Users)
                    .SingleAsync(p => p.Id.Equals(key));
            }
            catch (Exception ex)
            {
                throw new Exception($"Couldn't retrieve entity: {ex.Message}");
            }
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