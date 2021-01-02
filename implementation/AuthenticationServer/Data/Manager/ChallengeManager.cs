using System;
using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using Microsoft.Extensions.Configuration;
using SQLitePCL;
using static AuthenticationService.Util;

namespace AuthenticationService.Data.Manager
{
    public interface IChallengeManager
    {
        bool Exists(string challenge);
        PkceChallenge Create(string challenge, User user, Product product);
        PkceChallenge? Load(string challenge);
        void Remove(PkceChallenge pkceChallenge);
    }

    public class ChallengeManager : IChallengeManager
    {
        private readonly IPkceChallengeRepository _repository;
        private readonly TimeSpan _lifespan;
        private readonly int _authCodeLength;

        public ChallengeManager(IPkceChallengeRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _lifespan = TimeSpan.FromMinutes(configuration.GetSection("Oauth:PkceLifespanMinutes").Get<double>());
            _authCodeLength = configuration.GetSection("Oauth:PkceAuthorizationCodeLength").Get<int>();
        }

        public bool Exists(string challenge) => _repository.Exists(challenge);

        public PkceChallenge Create(string challenge, User user, Product product)
        {
            var code = CreateAuthorisationCode();

            var pkceChallenge = new PkceChallenge
            {
                CodeChallenge = challenge,
                Code = code,
                User = user,
                Product = product,
                Expiration = DateTime.Now.Add(_lifespan)
            };

            return _repository.Save(pkceChallenge);
        }

        public PkceChallenge? Load(string challenge) => _repository.Load(challenge);
        
        public void Remove(PkceChallenge pkceChallenge) => _repository.Remove(pkceChallenge);

        private string CreateAuthorisationCode() => RandomString(_authCodeLength);
    }
}