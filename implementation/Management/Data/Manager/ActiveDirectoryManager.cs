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
    /// <summary>
    /// The <c>ActiveDirectoryManager</c> class.
    /// Contains all Methods for querying the connected active directory
    /// </summary>
    public class ActiveDirectoryManager : IActiveDirectoryManager
    {
        private readonly string _name;
        private readonly string _container;
        private readonly ContextType _contextType;
        private readonly string _userName;
        private readonly string _password;
        /// <summary>
        /// Creates the ActiveDirectoryManager and sets the properties from the values of the <c>appsettings.json</c>
        /// </summary>
        /// <param name="configuration"></param>
        public ActiveDirectoryManager(IConfiguration configuration)
        {
            _name = configuration["ActiveDirectory:Name"];
            _container = configuration["ActiveDirectory:Container"];
            _contextType = DetermineContextType(configuration["ActiveDirectory:ContextType"]);
            _userName = configuration["ActiveDirectory:username"];
            _password = configuration["ActiveDirectory:password"];
        }

        /// <summary>
        /// Determines the ContextType from the string <paramref name="type"/>
        /// </summary>
        /// <param name="type">ContextType as string</param>
        /// <returns>The appropriate ContextType</returns>
        private static ContextType DetermineContextType(string type)
        {
            switch (type)
            {
                case "Domain":
                    return ContextType.Domain;
                case "Machine":
                    return ContextType.Machine;
                case "ApplicationDirectory":
                    return ContextType.ApplicationDirectory;
                default:
                    return ContextType.ApplicationDirectory;
            }
        }

        /// <summary>
        /// Creates a PrincipalContext according to the class properties. 
        /// </summary>
        /// <returns>a PrincipalContext to query the active directory</returns>
        private PrincipalContext CreatePrincipalContext()
        {
            // create context without username and password auth
            if (string.IsNullOrEmpty(_userName) || string.IsNullOrEmpty(_password))
            {
                return new PrincipalContext(
                    _contextType,
                    _name,
                    _container
                );
            }

            return new PrincipalContext(
                _contextType,
                _name,
                _container,
                _userName,
                _password
            );
        }

        /// <summary>
        /// Loads all users from the connected active directory which has been new created  in the given timespan
        /// </summary>
        /// <param name="timeSpan">Timespan to the past in which the creation of the users will take into account</param>
        /// <returns>The List of users</returns>
        public Task<List<User>> LoadCreatedAfter(TimeSpan timeSpan)
        {
            var after = DateTime.UtcNow.Subtract(timeSpan);

            PrincipalContext context = CreatePrincipalContext();
            UserPrincipal principal = new(context);
            
            var filter = new DirectoryFilters(principal);
            filter.CreatedAfter(after);
            
            PrincipalSearcher searcher = new(principal);
            return Task.Run(() => searcher.FindAll()
                .AsQueryable()
                .Cast<UserPrincipal>()
                .Where(u => u.Guid.HasValue && !string.IsNullOrEmpty(u.UserPrincipalName) && !string.IsNullOrEmpty(u.SamAccountName))
                .Select(u => CreateUserObject(u))
                .ToList()
            );
        }

        /// <summary>
        /// Loads all users form the connected active directory which has ben updated in the given timespan
        /// </summary>
        /// <param name="timeSpan">Timespan to the past in which the update of the users will take into account</param>
        /// <returns>The List of users</returns>
        public Task<List<User>> LoadUpdatedAfter(TimeSpan timeSpan)
        {
            var after = DateTime.UtcNow.Subtract(timeSpan);

            PrincipalContext context = CreatePrincipalContext();
            UserPrincipal principal = new(context);
            
            var filter = new DirectoryFilters(principal);
            filter.UpdatedAfter(after);

            PrincipalSearcher searcher = new(principal);
            return Task.Run(() => searcher.FindAll()
                .AsQueryable()
                .Cast<UserPrincipal>()
                .Where(u => u.Guid.HasValue && !string.IsNullOrEmpty(u.UserPrincipalName) && !string.IsNullOrEmpty(u.SamAccountName))
                .Select(u => CreateUserObject(u))
                .ToList()
            );
        }

        /// <summary>
        /// Converts the UserPrincipal object to the User object
        /// </summary>
        /// <param name="principal">The UserPrincipal form the active directory</param>
        /// <returns>The converted user</returns>
        private User CreateUserObject(UserPrincipal principal)
        {
            var user = new User
            {
                UserName = principal.UserPrincipalName,
                WindowsIdentity = principal.SamAccountName,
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
                user.CreateObjectDateTime = DateTime.Parse(createDate + "Z");
            }

            return user;
        }

        /// <summary>
        /// Determines the value of the given property of the UserPrincipal which has been requested from the active directory
        /// which is not an Property of the UserPrincipal object.
        /// </summary>
        /// <param name="principal">UserPrincipal which will be queried</param>
        /// <param name="property">Property after which the UserPrincipal will be queried</param>
        /// <returns></returns>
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