using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Management.Controllers.DTO;
using Management.Data.Model;
using Management.Data.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Management.Data.Manager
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

        public Task<Product?> Load(string id)
        {
            return _productRepository.Get(id);
        }

        public Task<List<Product>> All()
        {
            return _productRepository.GetAll();
        }

        public async Task<Product> Save(Product product)
        {
            product.Users = product.Users.Where(u => userExists(u).Result).ToHashSet();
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

        private async Task<bool> userExists(User user)
        {
            return await _userManager.Users.AnyAsync(u => u.Id == user.Id);
        }

        public async Task<Product> UpdateUsers(Product request)
        {
            var dbProduct = await Load(request.ID);
            if (dbProduct is null)
                return request;
            
            
            HashSet<User> newUsers = request.Users.Where(u => request.Users.Contains(u)).ToHashSet();
            dbProduct.Users.RemoveWhere(u => !request.Users.Contains(u));
            foreach (var user in newUsers)
            {
                User loadedUser = await _userManager.FindByIdAsync(user.Id);
                if (loadedUser is not null)
                {
                    dbProduct.Users.Add(loadedUser);
                }
            }

            return dbProduct;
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
    }
}