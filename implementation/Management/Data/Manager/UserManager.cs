using System;
using System.Collections.Generic;
using System.Linq;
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
            UserRepository userRepository) : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
        {
            _roleManager = roleManager;
            _userRepository = userRepository;
        }

        public async Task<User?> Load(string userName)
        {
            User dbUser = await FindByNameAsync(userName);
            if (dbUser is null) return null;

            dbUser.Roles = (await GetRolesAsync(dbUser)).ToList();
            return dbUser;
        }

        public async Task Reload(User user)
        {
            await _userRepository.Reload(user);
        }
        
        public async Task<User?> LoadById(string id)
        {
            User dbUser = await FindByIdAsync(id);
            if (dbUser is null) return null;

            dbUser.Roles = (await GetRolesAsync(dbUser)).ToList();
            return dbUser;
        }

        public async Task<List<User>> All()
        {
            return (await Users.ToListAsync()).Select(u =>
            {
                u.Roles = GetRolesAsync(u).Result.ToList();
                return u;
            }).ToList();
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
            var result = await (password is null ? CreateAsync(user) : CreateAsync(user, password));

            if (!result.Succeeded)
            {
                Logger.LogWarning($"Failed to create a new user{string.Join(',', result.Errors.Select(e => e.Code))}");
                return null;
            }

            await UpdateRoles(user);
            var created = await Load(user.UserName);
            Logger.LogInformation($"Successfully created new user '{created}'");
            return created;
        }

        private async Task<User?> Update(User user, string? password)
        {
            if (password is not null)
            {
                
                 // TODO validation?
                 var pwResult = await UpdatePasswordHash(user, password, false);
                if (!pwResult.Succeeded)
                {
                    return null;
                }
            }
            
            user.UpdateObjectDateTime = DateTime.Now;
            var updateResult = await UpdateUserAsync(user);
            if (!updateResult.Succeeded)
            {
                return null;
            }

            await UpdateRoles(user);
            return await LoadById(user.Id);
        }
        private async Task UpdateRoles(User user)
        {
            var currentRoles = await GetRolesAsync(user);
            var rolesToRemove = currentRoles.Where(r => !user.Roles.Contains(r));
            await RemoveFromRolesAsync(user, rolesToRemove);
            
            foreach (var userRole in user.Roles)
            {
                if (currentRoles.Contains(userRole)) continue;
                
                if (!await _roleManager.RoleExistsAsync(userRole))
                    await _roleManager.CreateAsync(new UserRole {Name = userRole});

                var dbRole = await _roleManager.FindByNameAsync(userRole);
                if (dbRole is not null)
                {
                    await AddToRoleAsync(user, dbRole.Name);
                }

                else
                {
                    Logger.LogWarning($"Could not create and add '{userRole}' to user '{user.UserName}'");
                }
            }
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
        
        public async Task<List<User>> LoadPaged(PagingDTO paging)
        {
            
            if (String.IsNullOrEmpty(paging.Filter))
            {
                return await _userRepository.Paged(paging.PageNumber, paging.PageSize, paging.OrderBy, paging.SortOrder);
            }

            return await _userRepository.PagedAndFiltered(paging.PageNumber, paging.PageSize, paging.OrderBy,
                paging.SortOrder, paging.Filter);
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
    }
}