using System;
using System.Threading;
using System.Threading.Tasks;
using Auth.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Auth.Tasks
{
    public class DatabaseCleanupService : IHostedService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        private readonly TimeSpan _period;
        private Timer? _timer;

        public DatabaseCleanupService(IConfiguration configuration, IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
            _period = TimeSpan.FromHours(configuration.GetSection("CleanupIntervalHours").Get<double>());
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(Cleanup, null, _period, _period);
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
            return Task.CompletedTask;
        }

        private async void Cleanup(object? _)
        {
            using var scope = _scopeFactory.CreateScope();
            var serviceProvider = scope.ServiceProvider;
            
            var logger = serviceProvider.GetService<ILogger<DatabaseCleanupService>>();
            logger?.LogDebug("running scheduled cleanup task");
            
            var refreshRepository = serviceProvider.GetRequiredService<IRefreshRepository>();
            var challengeRepository = serviceProvider.GetRequiredService<IPkceChallengeRepository>();

            await challengeRepository.DeleteExpired();
            await refreshRepository.DeleteExpired();
        }
    }
}