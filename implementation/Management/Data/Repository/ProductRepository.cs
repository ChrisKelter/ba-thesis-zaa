using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Management.Data.Model;
using Microsoft.EntityFrameworkCore;

namespace Management.Data.Repository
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
            return await _zaaDbContext.Set<Product>()
                .Include(p => p.Users)
                .ToListAsync();
        }

        public new async Task<Product?> Get(string key)
        {
            return await _zaaDbContext.Set<Product>()
                .Include(p => p.Users)
                .FirstOrDefaultAsync(p => p.ID.Equals(key));
        }

        public async Task<bool> Exists(Product product)
        {
            return await _zaaDbContext.Products.AnyAsync(p => p.Equals(product));
        }

        public async Task<bool> HasUser(Product product, User user)
        {
            Product stored = await Get(product.ID) ?? throw new InvalidOperationException("Product not stored in database");
            return stored.Users.Contains(user);
        }
    }
}