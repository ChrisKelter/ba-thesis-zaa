using System;
using System.Linq;
using System.Threading.Tasks;
using Management.Data;
using Management.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Auth.Repository
{
    public interface IRefreshRepository : IRepository<RefreshToken, string>
    {
        Task DeleteExpired(); // TODO: call in interval 
    }

    public class RefreshRepository : Repository<RefreshToken, string>, IRefreshRepository
    {
        private readonly ILogger<RefreshRepository> _logger;

        public RefreshRepository(ZaaDbContext context, ILogger<RefreshRepository> logger) : base(context) =>
            _logger = logger;
        public new async  Task<RefreshToken?> Get(string token) => await _zaaDbContext.RefreshTokens
            .Include(t => t.User)
            .Include(t => t.Product)
            .FirstOrDefaultAsync(t => t.Token == token);

        public async Task DeleteExpired()
        {
            var now = DateTime.UtcNow;
            var expired = _zaaDbContext.RefreshTokens.Where(t => t.Expiration < now);
            _zaaDbContext.RemoveRange(expired);
            _logger.LogDebug("removed expired refreshTokens");
            await _zaaDbContext.SaveChangesAsync();
        }
    }
}