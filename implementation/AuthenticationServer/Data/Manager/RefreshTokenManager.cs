using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using static AuthenticationService.Util;

namespace AuthenticationService.Data.Manager
{
    public interface IRefreshTokenManager
    {
        RefreshToken Create(User user, Product product);
        bool Verify(string token);
    }

    public class RefreshTokenManager : IRefreshTokenManager
    {
        private readonly IRefreshRepository _repository;

        public RefreshTokenManager(IRefreshRepository repository)
        {
            _repository = repository;
        }

        public RefreshToken Create(User user, Product product)
        {
            var token = RandomString(128);
            var refreshToken = new RefreshToken {Token = token, User = user, Product = product};
            return _repository.Save(refreshToken);
        }

        public bool Verify(string token)
        {
            var refreshToken = _repository.Find(token);
            if (refreshToken == null) return false;
            
            _repository.Remove(refreshToken);
            return true;
        }
    }
}