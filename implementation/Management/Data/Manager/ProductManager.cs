using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Management.Controllers.DTO;
using Management.Data.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenIddict.Abstractions;
using OpenIddict.Core;

namespace Management.Data.Manager
{
    public class ProductManager : OpenIddictApplicationManager<Product>
    {
        // private readonly ProductRepository _productRepository;
        private readonly UserManager _userManager;
        private readonly ILogger<ProductManager> _logger;

        public ProductManager(UserManager userManager,
            ILogger<ProductManager> logger, IOpenIddictApplicationCache<Product> cache,
            IOptionsMonitor<OpenIddictCoreOptions> options, IOpenIddictApplicationStoreResolver resolver) :
            base(cache, logger, options, resolver)
        {
            // _productRepository = productRepository;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<Product?> Load(string id)
        {
            var product = await base.FindByIdAsync(id);
            if (product is not null) await _userManager.LoadForProduct(product);
            return product;
        }

        public async Task<List<Product>> All() => await base.ListAsync().ToListAsync();

        public async Task<Product?> Save(Product product)
        {
            product.Users = product.Users.Where(u => _userManager.Exists(u).Result).ToHashSet();
            
            if (await Exists(product))
                await base.UpdateAsync(product);
            else
            {
                if(string.IsNullOrEmpty(product.Id))
                    product.Id = Guid.NewGuid().ToString();
                await base.CreateAsync(product);
            }

            await _userManager.LoadForProduct(product);

            var saved = await base.FindByClientIdAsync(product.ClientId!);
            _logger.LogInformation("Product saved: {Product}", saved);
            return saved;
        }

        private async Task<bool> Exists(Product product) => await Exists(product.Id);

        private async Task<bool> Exists(string? identifier) =>
            identifier is not null && await base.FindByIdAsync(identifier) is not null;

        public async Task Remove(Product product)
        {
            await base.DeleteAsync(product);
            _logger.LogInformation("Product deleted: {Product}", product);
        }

        public async Task<bool> HasUser(Product product, User user) => await _userManager.HasProduct(user, product);

        public async Task<PagingResponseDTO<Product>> LoadPaged(PagingRequestDTO pagingRequest)
        {
            var (filtered, count) = await Filter(pagingRequest.Filter);

            var ordered = Order(filtered, pagingRequest.OrderBy);

            if (pagingRequest.SortOrder == "desc")
            {
                ordered = ordered.Reverse();
            }

            List<Product> paged = await Page(ordered, pagingRequest).ToListAsync();

            return new PagingResponseDTO<Product>
            {
                Count = count,
                Elements = paged
            };
        }

        private static IAsyncEnumerable<Product> Page(IAsyncEnumerable<Product> input,
            PagingRequestDTO pagingRequest) => input
            .Skip(pagingRequest.PageSize * (pagingRequest.PageNumber - 1))
            .Take(pagingRequest.PageSize);

        private static IAsyncEnumerable<T> Order<T>(IAsyncEnumerable<T> input, string? orderBy)
        {
            if (orderBy is null) return input;
            var property = typeof(T).GetProperty(orderBy) ?? typeof(T).GetProperties().FirstOrDefault(p =>
                p.Name.Contains(orderBy, StringComparison.InvariantCultureIgnoreCase));
            if (property is null) return input;
            return input.OrderBy(t => property.GetValue(t));
        }

        private async Task<(IAsyncEnumerable<Product> filtered, long count)> Filter(string? filter) =>
            string.IsNullOrEmpty(filter)
                ? (base.ListAsync(), await base.CountAsync())
                : (base.ListAsync(ProductFilter(filter)), await base.CountAsync(ProductFilter(filter)));

        private static Func<IQueryable<Product>, IQueryable<Product>> ProductFilter(string filter) =>
            products => products.Where(p => p.DisplayName != null && p.DisplayName.Contains(filter));

        public async Task<long> Count()
        {
            return await base.CountAsync();
        }

        public async Task<long> Count(string filter) => await base.CountAsync(q => q.Where(
            p => p.DisplayName != null && p.DisplayName.Contains(filter)));

        public async Task Reload(Product product) => await Load(product.Id!);
    }
}