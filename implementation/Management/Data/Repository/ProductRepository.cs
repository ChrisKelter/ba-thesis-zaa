using System;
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

        public async Task<List<Product>> Paged(int page, int pageSize, string? filter, string? orderBy, string? sortOrder)
        {
            string? filterValue = String.IsNullOrEmpty(filter) ? null : filter.Trim().ToLower();
            
            bool orderPropertyExists = typeof(Product).GetProperties().Any(p => p.Name == orderBy);
            if (orderPropertyExists)
            {
                var products = _zaaDbContext.Set<Product>()
                    .OrderBy(p => orderBy)
                    .ThenByDescending(p => sortOrder == "desc")
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize);
                
                
                if (String.IsNullOrEmpty(filterValue))
                {
                    return await products.ToListAsync();
                }
                
                return await products
                    .Where(p => p.Name.Contains(filterValue))
                    .ToListAsync();
            }

            var keyAttribute = typeof(Product).GetTypeInfo().GetProperties()
                .Select(p => Attribute.GetCustomAttribute(p, typeof(KeyAttribute)) as KeyAttribute)
                .FirstOrDefault();
            if (keyAttribute is not null)
            {
                var products = _zaaDbContext.Set<Product>()
                    .OrderBy(p => keyAttribute)
                    .ThenByDescending(p => sortOrder == "desc")
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize);
                
                
                if (String.IsNullOrEmpty(filterValue))
                {
                    return await products.ToListAsync();
                }
                
                return await products
                    .Where(p => p.Name.Contains(filterValue))
                    .ToListAsync();
            }
            return new List<Product>();
        }
    }
}