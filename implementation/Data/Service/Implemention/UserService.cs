using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using authentication_service.Data.Model;
using authentication_service.Data;
using Microsoft.Extensions.Logging;

namespace authentication_service.Data.Service.Implementation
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

        public User Load(int ID)
        {
            return _context.Users.Where(u => u.ID == ID).FirstOrDefault();
        }

        public List<User> All()
        {
           return _context.Users.ToList();
        }

        public User Save(User user)
        {
            if (_context.Users.Any(u => u.Equals(user))) 
            {
                user.UpdateDate = DateTime.Now;
                _context.Update(user);
            }

            else
            {
                user.CreateDate = DateTime.Now;
                user.UpdateDate = DateTime.Now;
                _context.Users.Add(user);
            }
            return _context.Users.Where(u => u.Equals(user)).FirstOrDefault();
        }

        public void Remove(User user)
        {
            _context.Users.Remove(user);
            _context.SaveChanges();
        }

        public bool Validate(User user)
        {
            bool checkStringIsNull = user.GetType().GetProperties()
                .Where(p => p.PropertyType == typeof(string))
                .Select(pi => (string)pi.GetValue(user))
                .Any(value => string.IsNullOrEmpty(value));

            bool checkDateTimeIsNull = user.GetType().GetProperties()
                .Where(p => p.PropertyType == typeof(DateTime))
                .Select(p => (DateTime)p.GetValue(user))
                .Any(value => value.Equals(null));

            return !checkDateTimeIsNull && !checkStringIsNull;
        }
    }
}
