using authentication_service.Data.Model;
using System.Collections.Generic;

namespace authentication_service.Data.Service
{
    public interface IUserService
    {
        public User Load(int ID);
        public List<User> All();
        public User Save(User user);
        public void Remove(User user);
        public bool Validate(User user);
    }
}
