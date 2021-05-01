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
    public class ProductManager : OpenIddictApplicationManager<Product>
    {
        private readonly ProductRepository _productRepository;
        private readonly UserManager _userManager;
        private readonly ILogger<ProductManager> _logger;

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

        public async Task<Product?> Load(string id)
        {
            return await  _productRepository.Get(id);
        }
        
        public async Task<List<Product>> All() => await _productRepository.GetAll();

        public async Task<Product?> Save(Product product)
        {
            product.Users = product.Users.Where(u => _userManager.Exists(u).Result).ToHashSet();
            product.UpdateObjectDateTime = DateTime.Now;
            
            if (await _productRepository.Exists(product))
                await base.UpdateAsync(product);

            else
            {
                product.CreateObjectDateTime = DateTime.Now;
                if(string.IsNullOrEmpty(product.Id))
                    product.Id = Guid.NewGuid().ToString();
                await base.CreateAsync(product);
            }

            await _userManager.LoadForProduct(product);

            var saved = await base.FindByClientIdAsync(product.ClientId!);
            _logger.LogInformation($"saved product {product}");
            return saved;
        }

        public async Task Remove(Product product)
        {
            await base.DeleteAsync(product);
            _logger.LogInformation("Product deleted: {Product}", product);
        }

        public async Task<bool> HasUser(Product product, User user)
        {
            return await _productRepository.HasUser(product, user);
        }

        public async Task<List<Product>> LoadPaged(PagingRequestDTO pagingRequest)
        {
            
            if (String.IsNullOrEmpty(pagingRequest.Filter))
            {
                return await _productRepository.Paged(pagingRequest.PageNumber, pagingRequest.PageSize, pagingRequest.OrderBy, pagingRequest.SortOrder);
            }

            return await _productRepository.PagedAndFiltered(pagingRequest.PageNumber, pagingRequest.PageSize, pagingRequest.OrderBy,
                pagingRequest.SortOrder, pagingRequest.Filter);
        }

        public async Task<int> Count()
        {
            return await _productRepository.Count();
        }

        public async Task<int> Count(string filter)
        {
            string filterValue = filter.Trim();
            return await _productRepository.CountFiltered(filterValue);
        }

        public async Task Reload(Product product)
        {
            await _productRepository.Reload(product);
        }
    }
}