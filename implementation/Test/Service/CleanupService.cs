using System;
using System.Threading.Tasks;
using Auth;
using Auth.Repository;
using Auth.Tasks;
using Management.Data.Model;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Test.Service
{
    public class CleanupService
    {
        private WebApplicationFactory<Startup>? _factory;
        private IServiceScope? _scope;
        
        private DatabaseCleanupService _cleanupService = null!;
        private IRefreshRepository _refreshRepository = null!;
        private IPkceChallengeRepository _challengeRepository = null!;

        [SetUp]
        public void Setup()
        {
            _factory = new CustomWebApplicationFactory<Startup>();
            _scope = _factory.Services.CreateScope();
            var configuration = _scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var scopeFactory = _scope.ServiceProvider.GetRequiredService<IServiceScopeFactory>();
            
            _refreshRepository = _scope.ServiceProvider.GetRequiredService<IRefreshRepository>();
            _challengeRepository = _scope.ServiceProvider.GetRequiredService<IPkceChallengeRepository>();
            _cleanupService = new DatabaseCleanupService(configuration, scopeFactory);
        }

        [Test]
        public async Task RefreshTokenCleanup()
        {
            var future = DateTime.Now.Add(TimeSpan.FromHours(1));
            const string validToken = "valid-test-token";
            await _refreshRepository.Add(new RefreshToken {Expiration = future, Token = validToken});
            
            var past = DateTime.Now.Subtract(TimeSpan.FromHours(1));
            const string expiredToken = "expired-test-token";
            await _refreshRepository.Add(new RefreshToken {Expiration = past, Token = expiredToken});

            Assert.IsTrue(await _refreshRepository.Exists(expiredToken));
            Assert.IsTrue(await _refreshRepository.Exists(validToken));
            
            _cleanupService.Cleanup(null);

            Assert.IsTrue(await _refreshRepository.Exists(validToken));
            Assert.IsFalse(await _refreshRepository.Exists(expiredToken));
        }

        [Test]
        public async Task PkceChallengeCleanup()
        {
            var future = DateTime.Now.Add(TimeSpan.FromHours(1));
            const string validChallenge = "valid-test-challenge";
            await _challengeRepository.Add(new PkceChallenge {Expiration = future, CodeChallenge = validChallenge});
            
            var past = DateTime.Now.Subtract(TimeSpan.FromHours(1));
            const string expiredChallenge = "expired-test-challenge";
            await _challengeRepository.Add(new PkceChallenge {Expiration = past, CodeChallenge = expiredChallenge});

            Assert.IsTrue(await _challengeRepository.Exists(expiredChallenge));
            Assert.IsTrue(await _challengeRepository.Exists(validChallenge));
            
            _cleanupService.Cleanup(null);

            Assert.IsTrue(await _challengeRepository.Exists(validChallenge));
            Assert.IsFalse(await _challengeRepository.Exists(expiredChallenge));
        }

        [TearDown]
        public void TearDown()
        {
            _factory?.Dispose();
            _factory = null;
            _scope?.Dispose();
            _scope = null;
        }
    }
}