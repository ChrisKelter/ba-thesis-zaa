using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using static AuthenticationService.Util;

namespace AuthenticationService.Data.Manager
{
    public interface IRefreshTokenManager
    {
        string Create(User user, Product product);
        RefreshToken? FindAndRemove(string token);
    }

    public class RefreshTokenManager : IRefreshTokenManager
    {
        private readonly IRefreshRepository _repository;

        public RefreshTokenManager(IRefreshRepository repository)
        {
            _repository = repository;
        }

        public string Create(User user, Product product)
        {
            var token = RandomString(128);
            var refreshToken = new RefreshToken {Token = token, User = user, Product = product};
            return _repository.Save(refreshToken).Token;
        }

        public RefreshToken? FindAndRemove(string token)
        {
            var refreshToken = _repository.Find(token);
            if (refreshToken == null) return null;
            
            _repository.Remove(refreshToken);
            return refreshToken;
        }
    }
}