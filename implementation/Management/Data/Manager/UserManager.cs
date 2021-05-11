using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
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
    public class UserManager : UserManager<User>
    {
        private readonly RoleManager<UserRole> _roleManager;
        private readonly UserRepository _userRepository;

        public UserManager(RoleManager<UserRole> roleManager,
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
            _roleManager = roleManager;
            _userRepository = userRepository;
        }

        public async Task<User?> Load(string userName)
        {
            return await FindByNameAsync(userName);
        }

        public async Task Reload(User user)
        {
            await _userRepository.Reload(user);
        }

        public async Task<User?> LoadById(string id)
        {
            return await FindByIdAsync(id);
        }

        public async Task<List<User>> All()
        {
            return await Users.ToListAsync();
        }

        public async Task<User?> Save(User user, string? password = null)
        {
            if (await Exists(user))
            {
                return await Update(user, password);
            }
            
            return await Create(user, password);
        }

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

        private async Task<User?> Update(User user, string? password)
        {
            user.UpdateObjectDateTime = DateTime.Now;
            if (password is not null)
            {
                // TODO validation?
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

        public async Task<bool> Exists(User user)
        {
            return await Users.AnyAsync(u => u.Id == user.Id);
        }

        public async Task<bool> Exists(string userName)
        {
            return await Users.AnyAsync(u => u.UserName == userName);
        }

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

        public async Task<int> Count()
        {
            return await _userRepository.Count();
        }

        public async Task<int> Count(string filter)
        {
            string filterValue = filter.Trim();
            return await _userRepository.CountFiltered(filterValue);
        }

        public async Task<List<Product>> Products(User user)
        {
            return await _userRepository.Products(user);
        }

        public async Task<User?> RemoveProducts(User user)
        {
            return await _userRepository.RemoveProducts(user);
        }

        public async Task<User?> LoadByWindowsIdentity(string windowsIdentity)
        {
            return await Users.FirstOrDefaultAsync(u => u.WindowsIdentity == windowsIdentity);
        }

        public async Task<User?> LoadUserWithProducts(string id)
        {
            return await _userRepository.GetUserWithProducts(id);
        }

        public async Task<bool> HasProduct(User user, Product product) =>
            await _userRepository.HasProduct(user, product);

        public async Task LoadForProduct(Product product) => await _userRepository.LoadForProduct(product);

        public async Task ImportUsersFromActiveDirectory(List<User> adUsers)
        {
            foreach (var adUser in adUsers)
            {
                if (!await Exists(adUser.UserName))
                {
                    var saved = await Save(adUser);
                    if (saved != null)
                    {
                        Logger.LogInformation($"imported new user '{saved.UserName}' from AD");
                    }

                    else
                    {
                        Logger.LogError($"failed to import new user '{adUser.UserName}' from AD");
                    }
                }

                else
                {
                    Logger.LogError($"user with username '{adUser.UserName}' already exists");
                }
            }
        }

        public async Task UpdateUsersFromActiveDirectory(List<User> adUsers)
        {
            foreach (var adUser in adUsers)
            {
                var updateUser = await Load(adUser.UserName);
                if (updateUser != null && updateUser.UpdateObjectDateTime < adUser.UpdateObjectDateTime)
                {
                    updateUser.FirstName = adUser.FirstName;
                    updateUser.LastName = adUser.LastName;
                    updateUser.Email = adUser.Email;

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

        public async Task<User?> LoadCurrentUser(ClaimsPrincipal user)
        {
            var currentUserId = user.UserId();
            if (currentUserId is null) return null;
            
            return await LoadById(currentUserId);
        }
    }
}