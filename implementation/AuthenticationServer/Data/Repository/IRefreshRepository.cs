using AuthenticationService.Data.Model;

namespace AuthenticationService.Data.Repository
{
    public interface IRefreshRepository
    {
        void Save(string token, User user, Product product);
    }

    public class RefreshRepository : IRefreshRepository
    {
        private readonly ZaaDbContext _context;

        public RefreshRepository(ZaaDbContext context)
        {
            _context = context;
        }

        public void Save(string token, User user, Product product)
        {
            _context.RefreshTokens.Add(new RefreshToken {Token = token, User = user, Product = product});
            _context.SaveChanges();
        }
    }
}