/*using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Management.Data.Model;
using Microsoft.EntityFrameworkCore;

namespace Management.Data.Repository
{
    public class ProductRepository : Repository<Product, string>
    {
        public ProductRepository(ZaaDbContext zaaDbContext) : base(zaaDbContext) { }
        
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
                .FirstOrDefaultAsync(p => p.Id!.Equals(key));
        }

        public async Task<bool> Exists(Product product)
        {
            return await _zaaDbContext.Products.AnyAsync(p => p.Equals(product));
        }

        public async Task<bool> HasUser(Product product, User user)
        {
            Product stored = await Get(product.Id!) ?? throw new InvalidOperationException("Product not stored in database");
            return stored.Users.Contains(user);
        }

        public async Task<List<Product>> PagedAndFiltered(int page, int pageSize, string? orderBy, string? sortOrder,
            string filter)
        {
            var filterValue = filter.Trim();
            var filteredProducts = _zaaDbContext.Products
                .Where(p => p.DisplayName!=null&&p.DisplayName.Contains(filterValue));
            
            // to pagination
            return await Paged(filteredProducts, page, pageSize, orderBy, sortOrder);
        }

        public async Task<int> CountFiltered(string filter)
        {
            return await _zaaDbContext.Products.Where(p => p.DisplayName!=null && p.DisplayName.Contains(filter)).CountAsync();
        }
    }
}*/