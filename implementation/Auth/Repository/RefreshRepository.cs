using System.Linq;
using AuthenticationService.Data;
using AuthenticationService.Data.Model;
using Microsoft.EntityFrameworkCore;

namespace Auth.Repository
{
    public interface IRefreshRepository
    {
        RefreshToken Save(RefreshToken refreshToken);
        RefreshToken? Find(string token);
        void Remove(RefreshToken refreshToken);
    }

    public class RefreshRepository : IRefreshRepository
    {
        private readonly ZaaDbContext _context;

        public RefreshRepository(ZaaDbContext context)
        {
            _context = context;
        }

        public RefreshToken Save(RefreshToken token)
        {
            var savedRefreshToken = _context.RefreshTokens.Add(token).Entity;
            _context.SaveChanges();
            return savedRefreshToken;
        }

        public RefreshToken? Find(string token) => _context.RefreshTokens
            .Include(t => t.User)
            .Include(t => t.Product)
            .FirstOrDefault(t => t.Token == token);

        public void Remove(RefreshToken refreshToken)
        {
            _context.Remove(refreshToken);
            _context.SaveChanges();
        }
    }
}