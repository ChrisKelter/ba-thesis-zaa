using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AuthenticationService.Data.Manager
{
    public class ProductManager : IProductManager
    {
        private readonly ProductRepository _productRepository;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<ProductManager> _logger;
        public ProductManager(ProductRepository productRepository, UserManager<User> userManager, ILogger<ProductManager> logger)
        {
            _productRepository = productRepository;
            _userManager = userManager;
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
            if (!usersExists(product.Users.ToList()).Result)
            {
                throw new Exception("A user does not exist in the database");
            }
            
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

        private async Task<bool> usersExists(List<User> users)
        {
            if (users == null)
            {
                throw new Exception($"{nameof(usersExists)} users is null");
            }
            
            foreach (var user in users)
            {
                User stored = await _userManager.Users.FirstOrDefaultAsync(u => u.UserName.Equals(user.UserName));
                if (stored == null)
                {
                    return false;
                }
            }

            return true;
        }
    }
}