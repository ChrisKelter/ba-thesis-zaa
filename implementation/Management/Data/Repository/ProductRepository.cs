using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Management.Data.Model;
using Microsoft.EntityFrameworkCore;

namespace Management.Data.Repository
{
    /// <summary>
    /// The <c>ProductRepository</c> class.
    /// It is the data repository for the product entity and contains all methods that deal with
    /// querying the database according to the product.
    /// </summary>
    /// <remarks>All Methods are running asynchronous.</remarks>
    public class ProductRepository : Repository<Product, string>
    {
        /// <inheritdoc />
        public ProductRepository(ZaaDbContext zaaDbContext) : base(zaaDbContext) { }
        
        /// <summary>
        /// Loads all products for the database
        /// </summary>
        /// <returns>The List of all products</returns>
        public new async Task<List<Product>> GetAll()
        {
            return await _zaaDbContext.Set<Product>()
                .Include(p => p.Users)
                .ToListAsync();
        }

        /// <summary>
        /// Loads the product where the primary key is equal to <paramref name="key"/>.
        /// If no product with the key exists null will be returned
        /// </summary>
        /// <param name="key">Key which identifies the requesting product</param>
        /// <returns>The product oder null if it does not exist</returns>
        public new async Task<Product?> Get(string key)
        {
            return await _zaaDbContext.Set<Product>()
                .Include(p => p.Users)
                .FirstOrDefaultAsync(p => p.Id!.Equals(key));
        }

        /// <summary>
        /// Checks if the <paramref name="product"/> identified by its id, does exist.
        /// </summary>
        /// <param name="product">A product</param>
        /// <returns>True if an product with the same id exists</returns>
        public async Task<bool> Exists(Product product)
        {
            return await _zaaDbContext.Products.AsQueryable().AnyAsync(p => p.Id == product.Id);
        }

        /// <summary>
        /// Checks if the <paramref name="product"/> is assigned to the <paramref name="user"/>
        /// </summary>
        /// <param name="product">The product to check if it is assigned to the user</param>
        /// <param name="user">The user to check</param>
        /// <returns>True if the product is assigned to the user</returns>
        public async Task<bool> HasUser(Product product, User user)
        {
            Product stored = await Get(product.Id!) ?? throw new InvalidOperationException("Product not stored in database");
            return stored.Users.Contains(user);
        }

        /// <summary>
        /// Loads the products filtered from the database in pagination manner regarding the given parameters
        /// </summary>
        /// <param name="page">Page number of the current page</param>
        /// <param name="pageSize">Number of elements per page</param>
        /// <param name="orderBy">Property by which the elements should be sorted. If value is null or the property does not exist</param>
        /// <param name="sortOrder">'asc' means that elements will be sorted in ascending oder and 'desc' means that the elements will be sorted in descending order</param>
        /// <param name="filter">Filter value as string hat must be contained in the display name of the product</param>
        /// <returns>List of products</returns>
        public async Task<List<Product>> PagedAndFiltered(int page, int pageSize, string? orderBy, string? sortOrder,
            string filter)
        {
            var filterValue = filter.Trim();
            var filteredProducts = _zaaDbContext.Products.AsQueryable()
                .Where(p => p.DisplayName!=null&&p.DisplayName.Contains(filterValue));
            
            // to pagination
            return await Paged(filteredProducts, page, pageSize, orderBy, sortOrder);
        }

        /// <summary>
        /// Determines the number of products that contains in the property displayName the string <paramref name="filter"/> (case sensitive)
        /// </summary>
        /// <param name="filter">Filter value that has to be contained in the display name of a product (case sensitive)</param>
        /// <returns>The number of products that contains the filter value in the displayName</returns>
        public async Task<int> CountFiltered(string filter)
        {
            return await _zaaDbContext.Products.AsQueryable()
                .Where(p => p.DisplayName!=null && p.DisplayName.Contains(filter)).CountAsync();
        }
    }
}