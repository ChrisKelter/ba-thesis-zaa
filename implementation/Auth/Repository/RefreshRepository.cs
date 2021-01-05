using System;
using System.Linq;
using Management.Data;
using Management.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Auth.Repository
{
    public interface IRefreshRepository
    {
        RefreshToken Save(RefreshToken refreshToken);
        RefreshToken? Find(string token);
        void Remove(RefreshToken refreshToken);
        void RemoveExpired(); // TODO: call in interval 
    }

    public class RefreshRepository : IRefreshRepository
    {
        private readonly ZaaDbContext _context;
        private readonly ILogger<RefreshRepository> _logger;

        public RefreshRepository(ZaaDbContext context, ILogger<RefreshRepository> logger)
        {
            _context = context;
            _logger = logger;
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
        
        public void RemoveExpired()
        {
            var now = DateTime.Now;
            var expired = _context.RefreshTokens.Where(t => t.Expiration < now).ToList();
            _context.RefreshTokens.RemoveRange(expired);
            _logger.LogDebug($"removed {expired.Count} expired refreshTokens");
            _context.SaveChanges();
        }
    }
}