using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Management.Controllers.DTO;
using Management.Data.Model;
using Management.Data.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Management.Data.Manager
{
    /// <summary>
    /// The <c>UserManager</c> class.
    /// Contains all methods that deal with the user entity.
    /// The class extends the UserManager from the ASP.NET UserIdentity Manager.
    /// </summary>
    /// <remarks>All Methods are running asynchronous.</remarks>
    public class UserManager : UserManager<User>
    {
        private readonly UserRepository _userRepository;

        /// <inheritdoc />
        public UserManager(
            IUserStore<User> store,
            IOptions<IdentityOptions> optionsAccessor,
            IPasswordHasher<User> passwordHasher,
            IEnumerable<IUserValidator<User>> userValidators,
            IEnumerable<IPasswordValidator<User>> passwordValidators,
            ILookupNormalizer keyNormalizer,
            IdentityErrorDescriber errors,
            IServiceProvider services, ILogger<UserManager<User>> logger,
            UserRepository userRepository) : base(store, optionsAccessor, passwordHasher, userValidators,
            passwordValidators, keyNormalizer, errors, services, logger)
        {
            _userRepository = userRepository;
        }

        /// <summary>
        /// Loads the user by its username
        /// </summary>
        /// <param name="userName">Of the requesting user</param>
        /// <returns>The user or null if no user found with the requesting <paramref name="userName"/></returns>
        public async Task<User?> Load(string userName)
        {
            return await FindByNameAsync(userName);
        }
        
        /// <summary>
        /// Reloads all values of the user form the database
        /// Is required, when the Entity Framework is caching some old data, although an update
        /// of the entity has been done.
        /// </summary>
        /// <param name="user">The user, which should be reloaded</param>
        /// <returns>The reloaded user</returns>
        public async Task Reload(User user)
        {
            await _userRepository.Reload(user);
        }

        /// <summary>
        /// Loads the user identified by its id
        /// </summary>
        /// <param name="id">The id of the requesting user</param>
        /// <returns>The user of null if no user found with the <paramref name="id"/></returns>
        public async Task<User?> LoadById(string id)
        {
            return await FindByIdAsync(id);
        }

        /// <summary>
        /// Loads all users
        /// </summary>
        /// <returns>The List of users</returns>
        public async Task<List<User>> All()
        {
            return await Users.ToListAsync();
        }

        /// <summary>
        /// Updates or creates a new user in the database.
        /// A new user will be created if the <paramref name="user"/> does not exists by its userName and id.
        /// If the <paramref name="password"/> is null, the <paramref name="user"/> will be created without a password.
        /// If the <paramref name="user"/> exists in the database then user will be updated.
        /// </summary>
        /// <param name="user">The user to update or create</param>
        /// <param name="password">Optionally: the password to update or the initial password of the new created user</param>
        /// <returns>The saved user</returns>
        public async Task<User?> Save(User user, string? password = null)
        {
            //checks if the users exists in the database by its id.
            if (await Exists(user))
            {
                // user exists, so perform update
                return await Update(user, password);
            }
            
            // checks if the username of the new user to create user already exists
            if (! await Exists(user.UserName))
            {
                // user does not exists, by id and username, so create new user
                return await Create(user, password);
            }

            return null;
        }

        /// <summary>
        /// Creates the <paramref name="user"/>. If <paramref name="password"/> is not null, the new <paramref name="user"/>
        /// will be created with the password. Otherwise the <paramref name="user"/> will be created without the password.
        /// </summary>
        /// <param name="user">The user to update</param>
        /// <param name="password">Optionally: The password to set for the new user</param>
        /// <returns>The created user or null if failed to save user</returns>
        private async Task<User?> Create(User user, string? password)
        {
            user.UpdateObjectDateTime = DateTime.Now;
            user.CreateObjectDateTime = DateTime.Now;
            var result = await (password is null ? CreateAsync(user) : CreateAsync(user, password));

            if (!result.Succeeded)
            {
                Logger.LogWarning($"Failed to create a new user{string.Join(',', result.Errors.Select(e => e.Code))}");
                return null;
            }

            var created = await Load(user.UserName);
            Logger.LogInformation($"Successfully created new user '{created}'");
            return created;
        }

        /// <summary>
        /// Updates the <paramref name="user"/>.
        /// if <paramref name="password"/> is nut null, the password of <paramref name="user"/> will be updated
        /// </summary>
        /// <param name="user">The user to update</param>
        /// <param name="password">Optionally: The new password to set of the users</param>
        /// <returns>The updated user or null if update failed</returns>
        private async Task<User?> Update(User user, string? password)
        {
            user.UpdateObjectDateTime = DateTime.Now;
            if (password is not null)
            {
                var pwResult = await UpdatePasswordHash(user, password, false);
                if (!pwResult.Succeeded)
                {
                    return null;
                }
            }
            
            var updateResult = await UpdateUserAsync(user);
            if (!updateResult.Succeeded)
            {
                return null;
            }

            return await LoadById(user.Id);
        }

        /// <summary>
        /// Deletes the <paramref name="user"/>.
        /// </summary>
        /// <param name="user">The users to delete</param>
        public async Task Remove(User user)
        {
            var result = await DeleteAsync(user);
            if (!result.Succeeded)
            {
                Logger.LogWarning($"Failed to delete user {user}: {result.Errors}");
            }

            else
            {
                Logger.LogInformation($"User successfully deleted: {user}");
            }
        }

        /// <summary>
        /// Checks if a user exists by its id
        /// </summary>
        /// <param name="user">The user to check</param>
        /// <returns>True if the user exists</returns>
        public async Task<bool> Exists(User user)
        {
            return await Users.AnyAsync(u => u.Id == user.Id);
        }

        /// <summary>
        /// Checks if a user exists by its username
        /// </summary>
        /// <param name="userName">The username to check</param>
        /// <returns>Ture if a user exists with the username</returns>
        public async Task<bool> Exists(string userName)
        {
            return await Users.AnyAsync(u => u.UserName == userName);
        }

        /// <summary>
        /// Loads a list of users in pagination manner according to the <paramref name="pagingRequest"/>,
        /// which defines: page, page size, sort column, sort order, and the filter value.
        /// </summary>
        /// <param name="pagingRequest">Contains the pagination specific values</param>
        /// <returns>A list of users</returns>
        public async Task<List<User>> LoadPaged(PagingRequestDTO pagingRequest)
        {
            if (String.IsNullOrEmpty(pagingRequest.Filter))
            {
                return await _userRepository.Paged(pagingRequest.PageNumber, pagingRequest.PageSize,
                    pagingRequest.OrderBy, pagingRequest.SortOrder);
            }

            return await _userRepository.PagedAndFiltered(pagingRequest.PageNumber, pagingRequest.PageSize,
                pagingRequest.OrderBy,
                pagingRequest.SortOrder, pagingRequest.Filter);
        }

        /// <summary>
        /// Determines the number of all users that are stored in the database
        /// </summary>
        /// <returns>The number of all stored users</returns>
        public async Task<int> Count()
        {
            return await _userRepository.Count();
        }

        /// <summary>
        /// Determines the the number of users of which the username contains the value of <paramref name="filter"/>.
        /// </summary>
        /// <param name="filter">Filter value</param>
        /// <returns>The number of all stored users of witch the username contains the filter value</returns>
        public async Task<int> Count(string filter)
        {
            string filterValue = filter.Trim();
            return await _userRepository.CountFiltered(filterValue);
        }

        /// <summary>
        /// Determines the products that are assigned to the <paramref name="user"/>
        /// </summary>
        /// <param name="user">A user</param>
        /// <returns>List of products</returns>
        public async Task<List<Product>> Products(User user)
        {
            return await _userRepository.Products(user);
        }

        /// <summary>
        /// Removes all assigned products from the <paramref name="user"/>
        /// </summary>
        /// <param name="user">A user</param>
        /// <returns>The removed user or null if failed to remove products.</returns>
        public async Task<User?> RemoveProducts(User user)
        {
            return await _userRepository.RemoveProducts(user);
        }

        /// <summary>
        /// Loads a user identified by <paramref name="windowsIdentity"/>.
        /// If no user exists with the given <paramref name="windowsIdentity"/> null will be returned.
        /// </summary>
        /// <param name="windowsIdentity">string</param>
        /// <returns>Returns a user or null if no user is found.</returns>
        public async Task<User?> LoadByWindowsIdentity(string windowsIdentity)
        {
            return await Users.FirstOrDefaultAsync(u => u.WindowsIdentity == windowsIdentity);
        }

        /// <summary>
        /// Checks if a user exists by its windowsIdentity
        /// </summary>
        /// <param name="windowsIdentity">The windowsIdentity to check</param>
        /// <returns>True if a user exists</returns>
        public async Task<bool> ExistsByWindowsIdentity(string windowsIdentity)
        {
            return await Users.AnyAsync(u => u.WindowsIdentity == windowsIdentity);
        }

        /// <summary>
        /// Loads a user by id with its assigned products. If no user with the <paramref name="id"/>
        /// does exists null will be returned.
        /// </summary>
        /// <param name="id">Id of a user</param>
        /// <returns>The user or null.</returns>
        public async Task<User?> LoadUserWithProducts(string id)
        {
            return await _userRepository.GetUserWithProducts(id);
        }

        /// <summary>
        /// All users in <paramref name="adUsers"/> will be created if there does not already exists a user
        /// with the same windowsIdentity and username
        /// </summary>
        /// <param name="adUsers">List of users</param>
        public async Task ImportUsersFromActiveDirectory(List<User> adUsers)
        {
            foreach (var adUser in adUsers)
            {
                // check if WindowsIdentity is not null and if users do not exists by username and WindowsIdentity
                if (adUser.WindowsIdentity is not null && !await Exists(adUser.UserName) && !await ExistsByWindowsIdentity(adUser.WindowsIdentity))
                {
                    var saved = await Save(adUser);
                    if (saved is not null)
                    {
                        Logger.LogInformation($"imported new user '{saved.UserName}' from active directory");
                    }

                    else
                    {
                        Logger.LogError($"failed to import new user '{adUser.UserName}' from active directory");
                    }
                }

                else
                {
                    Logger.LogError($"user with username '{adUser.UserName}' oder windows identity {adUser.WindowsIdentity} already exists");
                }
            }
        }

        /// <summary>
        /// Updates all users in <paramref name="adUsers"/> if the they are existing.
        /// </summary>
        /// <param name="adUsers">List of users.</param>
        public async Task UpdateUsersFromActiveDirectory(List<User> adUsers)
        {
            foreach (var adUser in adUsers)
            {
                var updateUser = await Load(adUser.UserName);
                if (updateUser != null && adUser.WindowsIdentity == updateUser.WindowsIdentity && updateUser.UpdateObjectDateTime < adUser.UpdateObjectDateTime)
                {
                    updateUser.FirstName = adUser.FirstName;
                    updateUser.LastName = adUser.LastName;
                    updateUser.Email = adUser.Email;
                    updateUser.UpdateObjectUser = null;

                    var saved = await Save(updateUser);
                    if (saved != null)
                    {
                        Logger.LogInformation($"updated user '{saved.UserName}' from AD");
                    }

                    else
                    {
                        Logger.LogError($"failed to update user '{adUser.UserName}' from AD");
                    }
                }
                
                else if (updateUser is null)
                {
                    Logger.LogError($"user with username '{adUser.UserName}' does not exist");
                }

                else
                {
                    Logger.LogInformation($"user '{adUser.UserName}' has previously updated and won't be changed");
                }
            }
        }

        /// <summary>
        /// Loads the user identified <paramref name="user"/> which contains an id, if the
        /// authenticated user.
        /// </summary>
        /// <param name="user">ClaimsPrincipal of OpenIdDict</param>
        /// <returns>The authenticated user or null if not authenticated or the user does not exist by the id.</returns>
        public async Task<User?> LoadCurrentUser(ClaimsPrincipal user)
        {
            var currentUserId = user.UserId();
            if (currentUserId is null) return null;
            
            return await LoadById(currentUserId);
        }
    }
}