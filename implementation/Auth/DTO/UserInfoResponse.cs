using System.Globalization;
using Management.Data.Model;

namespace Auth.DTO
{
    public class UserInfoResponse
    {
        public string sub { get; set; } = null!;
        public string name { get; set; } = null!;
        public string given_name { get; set; } = null!;
        public string family_name { get; set; } = null!;
        public string preferred_username { get; set; } = null!;
        public string email { get; set; } = null!;
        public string? gender { get; set; } = null!;
        public string? birthdate { get; set; } = null!;
        public string updated_at { get; set; } = null!;

        public UserInfoResponse() { }

        public UserInfoResponse(User user)
        {
            sub = user.Id;
            name = user.FirstName + " " + user.LastName;
            given_name = user.FirstName;
            family_name = user.LastName;
            preferred_username = user.UserName;
            email = user.Email;
            gender = user.Gender;
            birthdate = user.Birthday;
            updated_at = user.UpdateObjectDateTime.ToString(CultureInfo.CurrentCulture);
        }
    }
}