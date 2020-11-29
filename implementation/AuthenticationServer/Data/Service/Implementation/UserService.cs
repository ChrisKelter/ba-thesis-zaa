using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationService.Data.Model;
using Microsoft.Extensions.Logging;

namespace AuthenticationService.Data.Service.Implementation
{
    public class UserService : IUserService
    {
        private readonly AuthenticationServiceContext _context;
        private readonly ILogger<UserService> _logger;

        public UserService(ILogger<UserService> logger, AuthenticationServiceContext context)
        {
            _logger = logger;
            _context = context;
        }

        public User? Load(int id)
        {
            return _context.Users.FirstOrDefault(u => u.Id == id);
        }

        public List<User> All()
        {
            return _context.Users.ToList();
        }

        public User Save(User user)
        {
            var saved = _context.Update(user);
            if (Exists(user))
            {
                user.UpdateDate = DateTime.Now;
            }

            else
            {
                user.CreateDate = DateTime.Now;
                user.UpdateDate = DateTime.Now;
                saved = _context.Users.Add(user);
            }

            _context.SaveChanges();
            return saved.Entity;
        }

        private bool Exists(User user)
        {
            return _context.Users.Any(u => u.Equals(user));
        }

        public void Remove(User user)
        {
            _context.Users.Remove(user);
            _context.SaveChanges();
        }

        public bool Validate(User user)
        {
            var checkFirstName = user.FirstName.Length > 0;
            if (!checkFirstName) return false;
            
            var checkLastName = user.LastName.Length > 0;
            if (!checkLastName) return false;

            return true;
        }
    }
}