using System;
using System.Linq;
using System.Threading.Tasks;
using Management.Data;
using Management.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;

namespace Auth.Repository
{
    public interface IPkceChallengeRepository
    {
        Task<bool> Exists(string challenge);
        Task<PkceChallenge?> Load(string challenge);
        Task<PkceChallenge> Save(PkceChallenge pkceChallenge);
        Task RemoveExpired(); // TODO: call in interval 
        Task Remove(PkceChallenge pkceChallenge);
    }

    public class PkceChallengeRepository : IPkceChallengeRepository
    {
        private readonly ZaaDbContext _context;
        private readonly ILogger<PkceChallengeRepository> _logger;

        public PkceChallengeRepository(ZaaDbContext context, ILogger<PkceChallengeRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Task<bool> Exists(string challenge) => _context.Challenges.AnyAsync(c => c.CodeChallenge == challenge);

        public async Task<PkceChallenge?> Load(string challenge) => await _context.Challenges
            .Include(c => c.Product).Include(c => c.User)
            .FirstOrDefaultAsync(c => c.CodeChallenge == challenge);

        public async Task<PkceChallenge> Save(PkceChallenge pkceChallenge)
        {
            EntityEntry<PkceChallenge> saved = _context.Add(pkceChallenge);
            await _context.SaveChangesAsync();
            return saved.Entity;
            
            /*
            var entityEntry = _context.Attach(pkceChallenge);
            entityEntry.State = EntityState.Added;
            await _context.SaveChangesAsync();
            return entityEntry.Entity;
            */
        }

        public async Task RemoveExpired()
        {
            var now = DateTime.UtcNow;
            var expired = _context.Challenges.Where(c => c.Expiration < now);
            _context.RemoveRange(expired);
            _logger.LogDebug($"removed expired challenges");
            await _context.SaveChangesAsync();
        }

        public async Task Remove(PkceChallenge challenge)
        {
            if (!_context.Challenges.Any(c => c == challenge)) return;
            _context.Challenges.Remove(challenge);
            await _context.SaveChangesAsync();
        }
    }
}