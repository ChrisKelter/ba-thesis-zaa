using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.Threading.Tasks;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Management.Jobs
{
    [DisallowConcurrentExecution]
    public class ActiveDirectorySyncJob : IJob
    {
        private readonly ILogger<ActiveDirectorySyncJob> _logger;
        private readonly IActiveDirectoryManager _activeDirectoryManager;
        private readonly UserManager _userManager;
        public ActiveDirectorySyncJob(ILogger<ActiveDirectorySyncJob> logger, 
            IActiveDirectoryManager activeDirectoryManager,
            UserManager userManager)
        {
            _logger = logger;
            _activeDirectoryManager = activeDirectoryManager;
            this._userManager = userManager;

        }
        
        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("AD Sync");
            var span = new TimeSpan(0, 1, 0);
            _logger.LogInformation(span.ToString());

            List<User> createdUsers = await _activeDirectoryManager.LoadCreatedAfter(span);
            List<User> updatedUsers = await _activeDirectoryManager.LoadUpdatedAfter(span);
            
            _logger.LogInformation($"{createdUsers.Count} users found to import");
            _logger.LogInformation($"{updatedUsers.Count} users found to update");

            await _userManager.ImportUsersFromActiveDirectory(createdUsers);
            await _userManager.UpdateUsersFromActiveDirectory(updatedUsers);
        }
    }
}