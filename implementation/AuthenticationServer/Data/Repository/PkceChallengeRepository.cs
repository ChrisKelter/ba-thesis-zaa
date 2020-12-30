using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationService.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;

namespace AuthenticationService.Data.Repository
{
    public interface IPkceChallengeRepository
    {
        public bool Exists(string challenge);
        public PkceChallenge? Load(string challenge);
        public PkceChallenge Save(PkceChallenge pkceChallenge);
        public void RemoveExpired(PkceChallenge pkceChallenge);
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

        public void RemoveExpired(PkceChallenge pkceChallenge)
        {
            var now = DateTime.Now;
            var expired = _context.Challenges.Where(c => c.Expiration < now).ToList();
            _context.Challenges.RemoveRange(expired);
            _logger.LogDebug($"removed {expired.Count} expired challenges");
            _context.SaveChanges();
        }
    }
}