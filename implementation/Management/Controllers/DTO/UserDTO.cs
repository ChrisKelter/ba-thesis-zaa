using System;
using Management.Data.Model;

namespace Management.Controllers.DTO
{
    /// <summary>
    /// The <c>UserDTO</c> class.
    /// This class represents the data transfer object for transferring user data via the REST API.
    /// </summary>
    public class UserDTO
    {
        /// <value>Id that identifies the user</value>
        public string? Id { get; set; } = null!;
        /// <value>Optionally: Username of the user</value>
        public string Username { get; set; } = null!;
        /// <value>Email address of the user</value>
        public string Email { get; set; } = null!;
        /// <value>First name of the user</value>
        public string FirstName { get; set; } = null!;
        /// <value>Last name of the user</value>
        public string LastName { get; set; } = null!;
        /// <value>Gender of the user</value>
        public string? Gender { get; set; } = null!;
        /// <value>Optionally: Birthday of the user</value>
        public string? Birthday { get; set; } = null!;
        /// <value>Optionally: Password of the user</value>
        public string? Password { get; set; } = null!;
        /// <value>Last time the user has been updated</value>
        public DateTime UpdateObjectDateTime { get; set; }
        /// <value>Time when the user has been created</value>
        public DateTime CreateObjectDatetime { get; set; }

        /// <inheritdoc cref="UserDTO" />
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

        /// <summary>
        /// Creates a new UserDTO object form a User object
        /// </summary>
        /// <param name="u">user object form which the UserDTO object should be created</param>
        /// <returns>UserDTO object</returns>
        public static UserDTO Create(User? u)
        {
            if (u is null)
                return new UserDTO();

            return new UserDTO(u);
        }
        
        /// <inheritdoc cref="UserDTO"/> />
        public UserDTO() {}

        /// <inheritdoc cref="Equals(Management.Controllers.DTO.UserDTO)" />
        protected bool Equals(UserDTO other)
        {
            return Id == other.Id && Username == other.Username;
        }
        
        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((UserDTO) obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Username);
        }
    }
}