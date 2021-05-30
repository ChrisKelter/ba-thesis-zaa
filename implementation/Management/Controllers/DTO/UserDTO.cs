using System;
using Management.Data.Model;

namespace Management.Controllers.DTO
{
    public class UserDTO
    {
        /// <summary>
        /// The <c>UserDTO</c> class.
        /// It is the data transfer object for transferring user data via the REST API.
        /// </summary>
        public string? Id { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Gender { get; set; } = null!;
        public string? Birthday { get; set; } = null!;
        public string? Password { get; set; } = null!;
        public DateTime UpdateObjectDateTime { get; set; }
        public DateTime CreateObjectDatetime { get; set; }

        public UserDTO(User u)
        {
            Id = u.Id;
            Username = u.UserName;
            Email = u.Email;
            FirstName = u.FirstName;
            LastName = u.LastName;
            Gender = u.Gender;
            Birthday = u.Birthday;
            CreateObjectDatetime = u.CreateObjectDateTime;
            UpdateObjectDateTime = u.UpdateObjectDateTime;
        }

        public static UserDTO Create(User? u)
        {
            if (u is null)
                return new UserDTO();

            return new UserDTO(u);
        }
        
        public UserDTO() {}

        protected bool Equals(UserDTO other)
        {
            return Id == other.Id && Username == other.Username;
        }

        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((UserDTO) obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Username);
        }
    }
}