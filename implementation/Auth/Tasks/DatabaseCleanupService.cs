using System;
using System.Threading;
using System.Threading.Tasks;
using Auth.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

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

        private void Cleanup(object? _)
        {
            Console.WriteLine("################ running scheduled cleanup task #################");
            using var scope = _scopeFactory.CreateScope();
            var refreshRepository = scope.ServiceProvider.GetRequiredService<IRefreshRepository>();
            var challengeRepository = scope.ServiceProvider.GetRequiredService<IPkceChallengeRepository>();

            challengeRepository.DeleteExpired();
            refreshRepository.DeleteExpired();
        }
    }
}