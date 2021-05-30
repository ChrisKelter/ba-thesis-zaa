using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Management.Data.Model;
using Microsoft.EntityFrameworkCore;

namespace Management.Data.Repository
{
    /// <summary>
    /// The <c>UserRepository</c> class.
    /// It is the data repository for the user entity and contains all methods that deal with
    /// querying the database according to the user.
    /// </summary>
    /// <remarks>All Methods are running asynchronous.</remarks>
    public class UserRepository : Repository<User, string>
    {
        public UserRepository(ZaaDbContext zaaDbContext) : base(zaaDbContext)
        {
        }

        /// <summary>
        /// Loads users filtered by the username that contains <paramref name="filter"/> in pagination manner regarding the given parameters
        /// </summary>
        /// <param name="page">page number of the current page</param>
        /// <param name="pageSize">Number of users per page</param>
        /// <param name="orderBy">Property by which the elements should be sorted. If the value is null or the property does not exist the primary key wil be used</param>
        /// <param name="sortOrder">'asc' means that elements will be sorted in ascending oder and 'desc' means that the elements will be sorted in descending order</param>
        /// <param name="filter">Values that has to be contained in the username of the users</param>
        /// <returns>List of users</returns>
        public async Task<List<User>> PagedAndFiltered(int page, int pageSize, string? orderBy, string? sortOrder,
            string filter)
        {
            var filterValue = filter.Trim();
            var filteredUsers = _zaaDbContext.Users.AsQueryable()
                .Where(p => p.UserName.Contains(filterValue));

            // to pagination
            return await Paged(filteredUsers, page, pageSize, orderBy, sortOrder);
        }

        /// <summary>
        /// Determines the number of users which contains in the username <paramref name="filter"/>
        /// </summary>
        /// <param name="filter">filter value as string</param>
        /// <returns>Number of users</returns>
        public async Task<int> CountFiltered(string filter)
        {
            return await _zaaDbContext.Users.AsQueryable().Where(p => p.UserName.Contains(filter)).CountAsync();
        }

        /// <summary>
        /// Loads all products that are assigned to <paramref name="user"/>.
        /// </summary>
        /// <param name="user">A user</param>
        /// <returns>List of products</returns>
        public async Task<List<Product>> Products(User user)
        {
            var loaded = await _zaaDbContext.Users
                .AsNoTracking()
                .Include(p => p.Products)
                .FirstOrDefaultAsync(u => u.Id == user.Id);

            if (loaded is null) return new List<Product>();

            return loaded.Products.ToList();
        }

        /// <summary>
        /// Removes all assigned products of the given user <paramref name="user"/>
        /// </summary>
        /// <param name="user">A user</param>
        /// <returns>The updated user</returns>
        public async Task<User?> RemoveProducts(User user)
        {
            var loaded = await _zaaDbContext.Users
                .Include(p => p.Products)
                .FirstOrDefaultAsync(u => u.Id == user.Id);

            if (loaded is null) return null;

            loaded.Products.Clear();
            return await Update(loaded);
        }

        /// <summary>
        /// Loads the user identified by its id with its assigned products. 
        /// </summary>
        /// <param name="id">The id of the user</param>
        /// <returns>The user with its assigned products</returns>
        public async Task<User?> GetUserWithProducts(string id)
        {
            return await _zaaDbContext.Users
                .Include(u => u.Products)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}