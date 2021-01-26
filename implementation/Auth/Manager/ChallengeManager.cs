using System;
using System.Threading.Tasks;
using Auth.Repository;
using Management.Data.Model;
using Microsoft.Extensions.Configuration;
using static Management.Util;

namespace Auth.Manager
{
    public interface IChallengeManager
    {
        Task<bool> Exists(string challenge);
        Task<PkceChallenge> Create(string challenge, User user, Product product);
        Task<PkceChallenge?> Load(string challenge);
        Task Remove(PkceChallenge challenge);
    }

    public class ChallengeManager : IChallengeManager
    {
        private readonly IPkceChallengeRepository _repository;
        private readonly TimeSpan _lifespan;
        private readonly uint _authCodeLength;

        public ChallengeManager(IPkceChallengeRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _lifespan = TimeSpan.FromMinutes(configuration.GetSection("Oauth:PkceLifespanMinutes").Get<double>());
            _authCodeLength = configuration.GetSection("Oauth:PkceAuthorizationCodeLength").Get<uint>();
        }

        public Task<bool> Exists(string challenge) => _repository.Exists(challenge);

        public Task<PkceChallenge> Create(string challenge, User user, Product product)
        {
            var code = CreateAuthorisationCode();

            var pkceChallenge = new PkceChallenge
            {
                CodeChallenge = challenge,
                Code = code,
                User = user,
                Product = product,
                Expiration = DateTime.UtcNow.Add(_lifespan)
            };

            return _repository.Add(pkceChallenge);
        }

        public Task<PkceChallenge?> Load(string challenge) => _repository.Get(challenge);

        public Task Remove(PkceChallenge challenge) => _repository.Delete(challenge);

        public Task RemoveExpired() => _repository.DeleteExpired();  // TODO: call in interval 

        private string CreateAuthorisationCode() => RandomString(_authCodeLength);
    }
}