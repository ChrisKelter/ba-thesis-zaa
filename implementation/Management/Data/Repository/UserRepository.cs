using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Threading.Tasks;
using Management.Data.Model;
using Microsoft.EntityFrameworkCore;

namespace Management.Data.Repository
{
    public class UserRepository : Repository<User, string>
    {
        public UserRepository(ZaaDbContext zaaDbContext) : base(zaaDbContext)
        {
        }

        public async Task<List<User>> PagedAndFiltered(int page, int pageSize, string? orderBy, string? sortOrder,
            string filter)
        {
            var filterValue = filter.Trim();
            var filteredUsers = _zaaDbContext.Users.AsQueryable()
                .Where(p => p.UserName.Contains(filterValue));

            // to pagination
            return await Paged(filteredUsers, page, pageSize, orderBy, sortOrder);
        }

        public async Task<int> CountFiltered(string filter)
        {
            return await _zaaDbContext.Users.AsQueryable().Where(p => p.UserName.Contains(filter)).CountAsync();
        }

        public async Task<List<Product>> Products(User user)
        {
            var loaded = await _zaaDbContext.Users
                .AsNoTracking()
                .Include(p => p.Products)
                .FirstOrDefaultAsync(u => u.Id == user.Id);

            if (loaded is null) return new List<Product>();

            return loaded.Products.ToList();
        }

        public async Task<User?> RemoveProducts(User user)
        {
            var loaded = await _zaaDbContext.Users
                .Include(p => p.Products)
                .FirstOrDefaultAsync(u => u.Id == user.Id);

            if (loaded is null) return null;

            loaded.Products.Clear();
            return await Update(loaded);
        }

        public async Task<User?> GetUserWithProducts(string id)
        {
            return await _zaaDbContext.Users
                .Include(u => u.Products)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> HasProduct(User user, Product product) => await _zaaDbContext.Users
            .Include(u => u.Products)
            .Where(u => u.Id == user.Id)
            .AnyAsync(u => u.Products.Any(p => p.Id == product.Id));

        public async Task LoadForProduct(Product product) => 
            await _zaaDbContext.Set<Product>().Include(p => p.Users).FirstOrDefaultAsync(p=>p.Equals(product));
    }
}