/*using System;
using System.Linq;
using System.Threading.Tasks;
using Management.Data;
using Management.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Auth.Repository
{
    public interface IPkceChallengeRepository : IRepository<PkceChallenge, string>
    {
        Task DeleteExpired();
    }

    public class PkceChallengeRepository : Repository<PkceChallenge, string>, IPkceChallengeRepository
    {
        private readonly ILogger<PkceChallengeRepository> _logger;

        public PkceChallengeRepository(ZaaDbContext context, ILogger<PkceChallengeRepository> logger) : base(context) =>
            _logger = logger;

        public new async Task<PkceChallenge?> Get(string challenge) => await _zaaDbContext.Challenges
            .Include(c => c.User)
            .ThenInclude(u=> u.Products)
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.CodeChallenge == challenge);

        public new async Task Delete(PkceChallenge challenge)
        {
            try
            {
                await base.Delete(challenge);
            }
            catch (Exception e)
            {
                _logger.LogError("{Message}",e.Message);
            }
        }

        public new Task<bool> Exists(string key) => _zaaDbContext.Challenges.AnyAsync(challenge => challenge.CodeChallenge.Equals(key));

        public async Task DeleteExpired()
        {
            var now = DateTime.UtcNow;
            var expired = _zaaDbContext.Challenges.Where(c => c.Expiration < now);
            _zaaDbContext.RemoveRange(expired);
            await _zaaDbContext.SaveChangesAsync();
            _logger.LogDebug("removed expired challenges");
        }
    }
}*/