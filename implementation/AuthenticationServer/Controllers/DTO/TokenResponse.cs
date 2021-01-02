using System;

namespace AuthenticationService.Controllers.DTO
{
    public class TokenResponse
    {
        public string access_token { get; }
        public string refresh_token { get; }
        public DateTime expiration { get; }

        public TokenResponse(string accessToken, string refreshToken, DateTime expiration)
        {
            access_token = accessToken;
            refresh_token = refreshToken;
            this.expiration = expiration;
        }
    }
}