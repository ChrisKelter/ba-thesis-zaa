using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Management.Controllers.DTO;
using Management.Data.Model;
using Management.Data.Repository;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenIddict.Abstractions;
using OpenIddict.Core;

namespace Management.Data.Manager
{
    /// <summary>
    /// Contains all methods that deal with the product entity.
    /// The class extends the OpenIddictApplication Manager.
    /// </summary>
    /// <remarks>All Methods are running asynchronous.</remarks>
    public class ProductManager : OpenIddictApplicationManager<Product>
    {
        private readonly ProductRepository _productRepository;
        private readonly UserManager _userManager;
        private readonly ILogger<ProductManager> _logger;

        /// <inheritdoc />
        public ProductManager(UserManager userManager,
            ProductRepository productRepository,
            ILogger<ProductManager> logger, IOpenIddictApplicationCache<Product> cache,
            IOptionsMonitor<OpenIddictCoreOptions> options, IOpenIddictApplicationStoreResolver resolver) :
            base(cache, logger, options, resolver)
        {
            _productRepository = productRepository;
            _userManager = userManager;
            _logger = logger;
        }

        /// <summary>
        /// Loads a product identified by the <paramref name="id"/>
        /// </summary>
        /// <param name="id">Id of the product to load.</param>
        /// <returns>A product or null if no product with the <paramref name="id"/> does not exist.</returns>
        public async Task<Product?> Load(string id)
        {
            return await  _productRepository.Get(id);
        }
        
        /// <summary>
        /// Loads all products.
        /// </summary>
        /// <returns>List of all products.</returns>
        public async Task<List<Product>> All() => await _productRepository.GetAll();

        /// <summary>
        /// Creates a new product the <paramref name="product"/> does not exist, identified by the id.
        /// If the <paramref name="product"/> exists, it will be updated.
        /// </summary>
        /// <param name="product">The product to update or create</param>
        /// <returns>The new created or updated product.</returns>
        public async Task<Product?> Save(Product product)
        {
            //ensure just existing users are assigned to the product
            product.Users = product.Users.Where(u => _userManager.Exists(u).Result).ToHashSet();
            product.UpdateObjectDateTime = DateTime.Now;
            
            // update product
            if (await _productRepository.Exists(product))
            {
                await base.UpdateAsync(product);
                _logger.LogInformation($"updated existing product {product}");
            }
                

            // create new product
            else
            {
                product.CreateObjectDateTime = DateTime.Now;
                if(string.IsNullOrEmpty(product.Id))
                    product.Id = Guid.NewGuid().ToString();
                await base.CreateAsync(product);
                _logger.LogInformation($"created new product {product}");
            }
            
            //product id has to exist because for updating the products need its primary key and 
            // if a new product will be created the product is getting an id.
            return await _productRepository.Get(product.Id!);
        }

        /// <summary>
        /// Removes the <paramref name="product"/>
        /// </summary>
        /// <param name="product">The product to remove</param>
        public async Task Remove(Product product)
        {
            await base.DeleteAsync(product);
            _logger.LogInformation("Product deleted: {Product}", product);
        }

        /// <summary>
        /// Checks if the <paramref name="product"/> has the <paramref name="user"/> assigned
        /// </summary>
        /// <param name="product">a product</param>
        /// <param name="user">a user</param>
        /// <returns>True if the <paramref name="product"/> has the <paramref name="user"/> assigned.</returns>
        public async Task<bool> HasUser(Product product, User user)
        {
            return await _productRepository.HasUser(product, user);
        }
        
        /// <summary>
        /// Loads a list of products in pagination manner according to the <paramref name="pagingRequest"/>,
        /// which defines: page, page size, sort column, sort order, and the filter value.
        /// </summary>
        /// <param name="pagingRequest">Contains the pagination specific values</param>
        /// <returns>A list of products</returns>
        public async Task<List<Product>> LoadPaged(PagingRequestDTO pagingRequest)
        {
            
            if (String.IsNullOrEmpty(pagingRequest.Filter))
            {
                return await _productRepository.Paged(pagingRequest.PageNumber, pagingRequest.PageSize, pagingRequest.OrderBy, pagingRequest.SortOrder);
            }

            return await _productRepository.PagedAndFiltered(pagingRequest.PageNumber, pagingRequest.PageSize, pagingRequest.OrderBy,
                pagingRequest.SortOrder, pagingRequest.Filter);
        }

        /// <summary>
        /// Determines the number of all products that are stored in the database
        /// </summary>
        /// <returns>The number of all stored products</returns>
        public async Task<int> Count()
        {
            return await _productRepository.Count();
        }
        
        /// <summary>
        /// Determines the number of all products of which the name contains <paramref name="filter"/>
        /// </summary>
        /// <param name="filter">string after which will be filtered</param>
        /// <returns>the number of elements of which the name contains <paramref name="filter"/></returns>
        public async Task<int> Count(string filter)
        {
            string filterValue = filter.Trim();
            return await _productRepository.CountFiltered(filterValue);
        }

        /// <summary>
        /// Reloads all values of the product form the database
        /// Is required, when the Entity Framework is caching some old data, although an update
        /// of the entity has been done.
        /// </summary>
        /// <param name="product">The product to reload</param>
        /// <returns>The reloaded product</returns>
        public async Task Reload(Product product)
        {
            await _productRepository.Reload(product);
        }
    }
}