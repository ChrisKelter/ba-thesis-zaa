using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Threading.Tasks;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using Management.Data.Model;
using Microsoft.Extensions.Configuration;

namespace Management.Data.Manager
{
    public class ActiveDirectoryManager : IActiveDirectoryManager
    {
        private readonly string Name;
        private readonly string Container;
        private readonly int Sync; 
        public ActiveDirectoryManager(IConfiguration configuration)
        {
            Name = configuration["ActiveDirectory:Name"];
            Container = configuration["ActiveDirectory:Container"];
            Sync = Convert.ToInt32(configuration["ActiveDirectory:Sync"]);
        }
        
        public Task<User> Load(string userName)
        {
            return Task.Run(() =>
            {
                PrincipalContext context = new(ContextType.ApplicationDirectory, 
                    Name,
                    Container);
                return CreateUserObject(UserPrincipal.FindByIdentity(context, IdentityType.UserPrincipalName, userName));
            });
        }

        public Task<List<User>> Find(string keyword)
        {
            return Task.Run(() => {  
                PrincipalContext context = new PrincipalContext(ContextType.ApplicationDirectory, 
                    Name,
                    Container);  
                UserPrincipal principal = new(context);
                principal.UserPrincipalName = $"*{keyword}*";

                PrincipalSearcher searcher = new(principal);
                return searcher.FindAll()
                    .AsQueryable().Cast<UserPrincipal>()
                    .Where(u => u.Guid.HasValue)
                    .Select(u => CreateUserObject(u))
                    .ToList();
                /*
                return searcher.FindAll()
                    .AsQueryable().Cast<UserPrincipal>()
                    .Where(u => u.Guid.HasValue)
                    .Select(p => new User(p))
                    .OrderBy(u => u.lastname)
                    .ToList();*/
            });  
        }

        public Task<List<User>> LoadCreatedAfter(TimeSpan timeSpan)
        {
            var after = DateTime.UtcNow.Subtract(timeSpan);
            
            PrincipalContext context = new PrincipalContext(ContextType.ApplicationDirectory, 
                Name,
                Container);  
            UserPrincipal principal = new(context);
            
            var filter = new DirectoryFilters(principal);
            //filter.CreatedAfter(DateTime.UtcNow.AddDays(Sync));
            filter.CreatedAfter(after);
            
            PrincipalSearcher searcher = new(principal);
            return Task.Run(() => searcher.FindAll()
                .AsQueryable()
                .Cast<UserPrincipal>()
                .Where(u => u.Guid.HasValue && !string.IsNullOrEmpty(u.UserPrincipalName))
                .Select(u => CreateUserObject(u))
                .ToList()
            );
            
            /*PrincipalSearcher searcher = new(principal);
            return Task.Run(() => searcher.FindAll()
                .AsQueryable().Cast<UserPrincipal>()
                .Where(u => u.Guid.HasValue)
                .ToList());*/
        }

        public Task<List<User>> LoadUpdatedAfter(TimeSpan timeSpan)
        {
            var after = DateTime.UtcNow.Subtract(timeSpan);
            
            PrincipalContext context = new PrincipalContext(ContextType.ApplicationDirectory, 
                Name,
                Container);  
            UserPrincipal principal = new(context);
            
            var filter = new DirectoryFilters(principal);
            //filter.UpdatedAfter(DateTime.UtcNow.AddDays(Sync));
            filter.UpdatedAfter(after);

            PrincipalSearcher searcher = new(principal);
            return Task.Run(() => searcher.FindAll()
                .AsQueryable()
                .Cast<UserPrincipal>()
                .Where(u => u.Guid.HasValue && !string.IsNullOrEmpty(u.UserPrincipalName))
                .Select(u => CreateUserObject(u))
                .ToList()
            );
            /* OLD 
            return Task.Run(() => searcher.FindAll()
                .AsQueryable().Cast<UserPrincipal>()
                .Where(u => u.Guid.HasValue)
                .ToList());
                */
        }

        private User CreateUserObject(UserPrincipal principal)
        {
            var user = new User
            {
                UserName = principal.UserPrincipalName,
                FirstName = principal.GivenName,
                LastName = principal.Surname,
                Email = principal.EmailAddress,
            };
            
            string updateDate = GetPropertyFromADPrincipal(principal, "whenChanged");
            if (!String.IsNullOrEmpty(updateDate))
            {
                user.UpdateObjectDateTime = DateTime.Parse(updateDate);
            }
            
            string createDate= GetPropertyFromADPrincipal(principal, "whenCreated");
            if (!String.IsNullOrEmpty(createDate))
            {
                user.CreateObjectDateTime = DateTime.Parse(createDate);;
            }

            return user;
        }

        private string GetPropertyFromADPrincipal(Principal principal, string property)
        {
            DirectoryEntry? directoryEntry = principal.GetUnderlyingObject() as DirectoryEntry;
            if (directoryEntry is not null)
            {
                if (directoryEntry.Properties.Contains(property))
                {
                    return directoryEntry.Properties[property].Value.ToString()!;
                }
            }

            return String.Empty;
        }
    }
}