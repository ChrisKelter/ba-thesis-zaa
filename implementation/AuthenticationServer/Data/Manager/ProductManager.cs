using System.Collections.Generic;
using System.Threading.Tasks;
using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using Microsoft.Extensions.Logging;

namespace AuthenticationService.Data.Manager
{
    public class ProductManager : IProductManager
    {
        private readonly ProductRepository _productRepository;
        private readonly ILogger<ProductManager> _logger;
        public ProductManager(ProductRepository productRepository, ILogger<ProductManager> logger)
        {
            _productRepository = productRepository;
            _logger = logger;
        }

        public Task<Product> Load(string id)
        {
            return _productRepository.Get(id);
        }

        public Task<List<Product>> All()
        {
            return _productRepository.GetAll();
        }

        public async Task<Product> Save(Product product)
        {
            Product saved =  await _productRepository.Exists(product) ? await _productRepository.Update(product) : await _productRepository.Add(product);
            _logger.LogInformation("Product saved: {Product}", saved);
            return saved;
        }

        public async Task Remove(Product product)
        {
            await _productRepository.Delete(product);
            _logger.LogInformation("Product deleted: {Product}", product);
        }

        public async Task<bool> HasUser(Product product, User user)
        {
            return await _productRepository.HasUser(product, user);
        }
    }
}