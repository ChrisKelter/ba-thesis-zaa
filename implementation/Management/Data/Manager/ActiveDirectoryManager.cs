using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Threading.Tasks;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using Management.Data.Model;
using Microsoft.Extensions.Configuration;
using Quartz.Logging;

namespace Management.Data.Manager
{
    public class ActiveDirectoryManager : IActiveDirectoryManager
    {
        private readonly string Name;
        private readonly string Container;
        public ActiveDirectoryManager(IConfiguration configuration)
        {
            Name = configuration["ActiveDirectory:Name"];
            Container = configuration["ActiveDirectory:Container"];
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
                    .Where(u => u.Guid.HasValue && !string.IsNullOrEmpty(u.UserPrincipalName))
                    .Select(u => CreateUserObject(u))
                    .ToList();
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
            filter.CreatedAfter(after);
            
            PrincipalSearcher searcher = new(principal);
            return Task.Run(() => searcher.FindAll()
                .AsQueryable()
                .Cast<UserPrincipal>()
                .Where(u => u.Guid.HasValue && !string.IsNullOrEmpty(u.UserPrincipalName))
                .Select(u => CreateUserObject(u))
                .ToList()
            );
        }

        public Task<List<User>> LoadUpdatedAfter(TimeSpan timeSpan)
        {
            var after = DateTime.UtcNow.Subtract(timeSpan);
            
            PrincipalContext context = new(ContextType.ApplicationDirectory, 
                Name,
                Container);  
            UserPrincipal principal = new(context);
            
            var filter = new DirectoryFilters(principal);
            filter.UpdatedAfter(after);

            PrincipalSearcher searcher = new(principal);
            return Task.Run(() => searcher.FindAll()
                .AsQueryable()
                .Cast<UserPrincipal>()
                .Where(u => u.Guid.HasValue && !string.IsNullOrEmpty(u.UserPrincipalName))
                .Select(u => CreateUserObject(u))
                .ToList()
            );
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
                // add Z to define that date in string is in UTC (see ISO)
                user.UpdateObjectDateTime = DateTime.Parse(updateDate + "Z");
            }
            
            string createDate= GetPropertyFromADPrincipal(principal, "whenCreated");
            if (!String.IsNullOrEmpty(createDate))
            {
                // add Z to define that date in string is in UTC (see ISO)
                user.CreateObjectDateTime = DateTime.Parse(createDate + "Z");;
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