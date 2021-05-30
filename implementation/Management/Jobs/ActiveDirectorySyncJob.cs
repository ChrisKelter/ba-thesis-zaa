using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Management.Data.Manager;
using Management.Data.Model;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Management.Jobs
{
    /// <summary>
    /// The <c>ActiveDirectorySyncJob</c> class.
    /// Contains the Job which is responsible for the periodic querying of the active directory to
    /// determine all updated und new users
    /// </summary>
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
            _userManager = userManager;
        }
        
        public async Task Execute(IJobExecutionContext context)
        {
            var previousFireTimeUtc = context.PreviousFireTimeUtc;
            if (previousFireTimeUtc is not null)
            {
                var span = DateTime.Now.Subtract(previousFireTimeUtc.Value.LocalDateTime);
                _logger.LogInformation($"Query AD for changes of the last time: {span}, last query was about: {previousFireTimeUtc.Value.LocalDateTime}");
                
                List<User> createdUsers = await _activeDirectoryManager.LoadCreatedAfter(span);
                List<User> updatedUsers = await _activeDirectoryManager.LoadUpdatedAfter(span);
            
                _logger.LogInformation($"{createdUsers.Count} users found to import");
                _logger.LogInformation($"{updatedUsers.Count} users found to update");

                await _userManager.ImportUsersFromActiveDirectory(createdUsers);
                await _userManager.UpdateUsersFromActiveDirectory(updatedUsers);
            }
        }
    }
}