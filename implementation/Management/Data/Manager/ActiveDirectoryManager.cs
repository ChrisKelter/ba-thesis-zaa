using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.DirectoryServices.AccountManagement;
using System.Linq;

namespace Management.Data.Manager
{
    public class ActiveDirectoryManager : IActiveDirectoryManager
    {
        public Task<UserPrincipal> Load(string userName)
        {
            return Task.Run(() =>
            {
                PrincipalContext context = new PrincipalContext(ContextType.ApplicationDirectory, "localhost",
                    "CN=zaa-ad-1,DC=zaa,DC=at");
                return UserPrincipal.FindByIdentity(context, IdentityType.UserPrincipalName, userName);
            });
        }

        public Task<List<UserPrincipal>> Find(string keyword)
        {
            return Task.Run(() => {  
                PrincipalContext context = new PrincipalContext(ContextType.ApplicationDirectory, "localhost",
                    "CN=zaa-ad-1,DC=zaa,DC=at");  
                UserPrincipal principal = new(context);
                principal.UserPrincipalName = $"*{keyword}*";
                
                var filter = new DirectoryFilters(principal);
                filter.CreatedAfter(DateTime.UtcNow.AddDays(-1));
                
                PrincipalSearcher searcher = new(principal);
                return searcher.FindAll()
                    .AsQueryable().Cast<UserPrincipal>()
                    .Where(u => u.Guid.HasValue)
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
    }
}