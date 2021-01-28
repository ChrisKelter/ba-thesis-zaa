using System;

namespace Auth.DTO
{
    public class TokenResponse
    {
        public string access_token { get; }
        public string refresh_token { get; }
        public long expires_in { get; }

        public TokenResponse(string accessToken, string refreshToken, DateTime expiration)
        {
            access_token = accessToken;
            refresh_token = refreshToken;
            expires_in = (long) expiration.Subtract(DateTime.UtcNow).TotalSeconds;
        }
    }
}