using System;
using System.Linq;
using System.Threading.Tasks;
using Management.Data;
using Management.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Auth.Repository
{
    public interface IRefreshRepository
    {
        Task<RefreshToken> Save(RefreshToken refreshToken);
        Task<RefreshToken?> Find(string token);
        Task Remove(RefreshToken refreshToken);
        Task RemoveExpired(); // TODO: call in interval 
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

        public async Task<RefreshToken> Save(RefreshToken token)
        {
            var saved = _context.Add(token);
            await _context.SaveChangesAsync();
            return saved.Entity;
        }

        public async Task<RefreshToken?> Find(string token) => await _context.RefreshTokens
            .Include(t => t.User)
            .Include(t => t.Product)
            .FirstOrDefaultAsync(t => t.Token == token);

        public async Task Remove(RefreshToken refreshToken)
        {
            _context.Remove(refreshToken);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveExpired()
        {
            var now = DateTime.UtcNow;
            var expired = _context.RefreshTokens.Where(t => t.Expiration < now);
            _context.RemoveRange(expired);
            _logger.LogDebug($"removed expired refreshTokens");
            await _context.SaveChangesAsync();
        }
    }
}