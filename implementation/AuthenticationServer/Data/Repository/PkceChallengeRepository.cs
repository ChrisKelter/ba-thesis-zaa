using System;
using System.Linq;
using AuthenticationService.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;

namespace AuthenticationService.Data.Repository
{
    public interface IPkceChallengeRepository
    {
        bool Exists(string challenge);
        PkceChallenge? Load(string challenge);
        PkceChallenge Save(PkceChallenge pkceChallenge);
        void RemoveExpired();
        void Remove(string challenge);
        void Remove(PkceChallenge pkceChallenge);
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

        public bool Exists(string challenge) => _context.Challenges.Any(c => c.CodeChallenge == challenge);

        public PkceChallenge? Load(string challenge) => _context.Challenges
            .Include(c => c.Product).Include(c => c.User)
            .FirstOrDefault(c => c.CodeChallenge == challenge);

        public PkceChallenge Save(PkceChallenge pkceChallenge)
        {
            EntityEntry<PkceChallenge> saved = _context.Challenges.Add(pkceChallenge);
            _context.SaveChanges();
            return saved.Entity;
        }

        public void RemoveExpired()
        {
            var now = DateTime.Now;
            var expired = _context.Challenges.Where(c => c.Expiration < now).ToList();
            _context.Challenges.RemoveRange(expired);
            _logger.LogDebug($"removed {expired.Count} expired challenges");
            _context.SaveChanges();
        }

        public void Remove(string challenge)
        {
            var pkceChallenge = _context.Challenges.Find(challenge);
            if (pkceChallenge is not null)
                Remove(pkceChallenge);
        }

        public void Remove(PkceChallenge pkceChallenge) => _context.Challenges.Remove(pkceChallenge);
    }
}