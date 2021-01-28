using System;
using System.Threading;
using System.Threading.Tasks;
using Auth.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Auth.Tasks
{
    public class DatabaseCleanupService : IHostedService
    {
        private readonly RefreshRepository _refreshRepository;
        private readonly PkceChallengeRepository _pkceChallengeRepository;
        private readonly TimeSpan _period;
        private Timer? _timer;

        public DatabaseCleanupService(RefreshRepository refreshRepository,
            PkceChallengeRepository pkceChallengeRepository,
            IConfiguration configuration)
        {
            _refreshRepository = refreshRepository;
            _pkceChallengeRepository = pkceChallengeRepository;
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
            _refreshRepository.DeleteExpired().RunSynchronously();
            _pkceChallengeRepository.DeleteExpired().RunSynchronously();
        }
    }
}