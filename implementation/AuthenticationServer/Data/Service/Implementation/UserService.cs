using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationService.Data.Model;
using Microsoft.Extensions.Logging;

namespace AuthenticationService.Data.Service.Implementation
{
    public class UserService : IUserService
    {
        private readonly ZaaDbContext _zaaDbContext;
        private readonly ILogger<UserService> _logger;

        public UserService(ILogger<UserService> logger, ZaaDbContext zaaDbContext)
        {
            _logger = logger;
            _zaaDbContext = zaaDbContext;
        }

        public User? Load(int id)
        {
            return _zaaDbContext.Users.FirstOrDefault(u => u.Id == id);
        }

        public List<User> All()
        {
            return _zaaDbContext.Users.ToList();
        }

        public User Save(User user)
        {
            var saved = _zaaDbContext.Update(user);
            if (Exists(user))
            {
                user.UpdateDate = DateTime.Now;
            }

            else
            {
                user.CreateDate = DateTime.Now;
                user.UpdateDate = DateTime.Now;
                saved = _zaaDbContext.Users.Add(user);
            }

            _zaaDbContext.SaveChanges();
            return saved.Entity;
        }

        private bool Exists(User user)
        {
            return _zaaDbContext.Users.Any(u => u.Equals(user));
        }

        public void Remove(User user)
        {
            _zaaDbContext.Users.Remove(user);
            _zaaDbContext.SaveChanges();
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