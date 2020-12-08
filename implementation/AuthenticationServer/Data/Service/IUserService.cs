using System.Collections.Generic;
using AuthenticationService.Data.Model;

namespace AuthenticationService.Data.Service
{
    public interface IUserService
    {
        public User? Load(string id);
        public List<User> All();
        public User Save(User user);
        public void Remove(User user);
        public bool Validate(User user);
    }
}
