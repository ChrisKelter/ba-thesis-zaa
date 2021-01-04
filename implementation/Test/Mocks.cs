using System.Collections.Generic;
using System.Linq;
using Auth.Manager;
using Auth.Repository;
using AuthenticationService.Data.Model;
using AuthenticationService.Data.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using ILogger = Castle.Core.Logging.ILogger;

namespace Test
{
    public static class Mocks
    {
        public static UserManager<User> UserManager(List<User> users)
        {
            var userStore = new Mock<IUserStore<User>>();
            var userManager =
                new Mock<UserManager<User>>(userStore.Object, null, null, null, null, null, null, null, null);

            userManager.Setup(x => x.FindByNameAsync(It.IsAny<string>()))
                .ReturnsAsync((string name) => users.Find(u => u.UserName == name));

            userManager.Setup(x => x.CheckPasswordAsync(It.IsAny<User>(), It.IsAny<string>()))
                .ReturnsAsync((User user, string password) => password == "correct");

            return userManager.Object;
        }

        public static IProductRepository ProductRepository(List<Product> products)
        {
            var repo = new Mock<IProductRepository>();
            repo.Setup(x => x.HasUser(It.IsAny<Product>(), It.IsAny<User>()))
                .Returns((Product product, User user) => product.Users.Any(u => u.UserName == user.UserName));

            repo.Setup(x => x.Load(It.IsAny<string>()))
                .Returns((string id) => products.FirstOrDefault(p => p.Id == id));

            return repo.Object;
        }

        public static IPkceChallengeRepository ChallengeRepository()
        {
            var challenges = new HashSet<PkceChallenge>();
            var repo = new Mock<IPkceChallengeRepository>();

            repo.Setup(x => x.Exists(It.IsAny<string>()))
                .Returns((string challenge) => challenges.Any(c => c.CodeChallenge == challenge));

            repo.Setup(x => x.Load(It.IsAny<string>()))
                .Returns((string challenge) => challenges.FirstOrDefault(c => c.CodeChallenge == challenge));

            repo.Setup(x => x.Remove(It.IsAny<PkceChallenge>()))
                .Callback((PkceChallenge challenge) => challenges.Remove(challenge));

            repo.Setup(x => x.Save(It.IsAny<PkceChallenge>()))
                .Callback((PkceChallenge challenge) => challenges.Add(challenge));

            return repo.Object;
        }

        public static ILogger<T> NopLogger<T>() where T : class =>
            new Mock<ILogger<T>>().Object;


        public static IConfiguration Configuration(IEnumerable<KeyValuePair<string, string>> config) =>
            new ConfigurationBuilder()
                .AddInMemoryCollection(config)
                .Build();

        public static IRefreshRepository RefreshTokenRepository()
        {
            var tokens = new HashSet<RefreshToken>();
            var repo = new Mock<IRefreshRepository>();
            
            repo.Setup(x => x.Find(It.IsAny<string>()))
                .Returns((string token) => tokens.FirstOrDefault(t => t.Token == token));

            repo.Setup(x => x.Remove(It.IsAny<RefreshToken>()))
                .Callback((RefreshToken token) => tokens.Remove(token));

            repo.Setup(x => x.Save(It.IsAny<RefreshToken>()))
                .Callback((RefreshToken token) => tokens.Add(token));
            return repo.Object;
        }
    }
}