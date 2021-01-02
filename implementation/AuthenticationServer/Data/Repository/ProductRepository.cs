using System.Collections.Generic;
using System.Linq;
using AuthenticationService.Data.Model;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;

namespace AuthenticationService.Data.Repository
{
    public interface IProductRepository
    {
        public Product? Load(string id);
        public IEnumerable<Product> All();
        public bool Exists(Product product);
        public Product Save(Product product);
        public void Remove(Product product);
        public bool HasUser(Product product, User dbUser);
    }

    public class ProductRepository : IProductRepository
    {
        private readonly ZaaDbContext _context;
        private readonly ILogger<ProductRepository> _logger;

        public ProductRepository(ZaaDbContext context, ILogger<ProductRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Product? Load(string id) => _context.Products.FirstOrDefault(p => p.Id == id);

        public IEnumerable<Product> All() => _context.Products.ToList();

        public bool Exists(Product product) => _context.Products.Any(p => p.Id == product.Id);

        public Product Save(Product product)
        {
            EntityEntry<Product> saved = Exists(product) ? _context.Update(product) : _context.Products.Add(product);
            _context.SaveChanges();
            _logger.LogInformation("Product saved: {Product}", saved.Entity);
            return saved.Entity;
        }

        public void Remove(Product product)
        {
            _context.Products.Remove(product);
            _context.SaveChanges();
            _logger.LogInformation("Product deleted: {Product}", product);
        }

        public bool HasUser(Product product, User user)
        {
            _context.Entry(user).Collection(u => u.Products).Load();
            return user.Products.Contains(product);
        }
    }
}