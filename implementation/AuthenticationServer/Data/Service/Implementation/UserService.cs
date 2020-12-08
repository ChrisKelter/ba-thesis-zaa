using System;
using System.Collections.Generic;
using System.Linq;
using AuthenticationService.Data.Model;
using Microsoft.EntityFrameworkCore.ChangeTracking;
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

        public User? Load(string id)
        {
            return _zaaDbContext.Users.FirstOrDefault(u => u.Id == id);
        }

        public List<User> All()
        {
            return _zaaDbContext.Users.ToList();
        }

        public User Save(User user)
        {
            EntityEntry<User> saved;
            if (Exists(user))
            {
                user.UpdateDate = DateTime.Now;
                saved = _zaaDbContext.Update(user);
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
            return _zaaDbContext.Users.Any(u => u.UserName == user.UserName);
        }

        public void Remove(User user)
        {
            _zaaDbContext.Users.Remove(user);
            _zaaDbContext.SaveChanges();
        }

        public bool Validate(User user)
        {
            var checkUserName = user.UserName.Length > 0;
            if (!checkUserName) return false;

            var checkMail = user.Email.Length > 0;
            if (!checkMail) return false;

            return true;
        }
    }
}