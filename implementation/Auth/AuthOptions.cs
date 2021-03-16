using System;

namespace Auth
{
    public class AuthOptions
    {
        public const string Key = "AuthOptions";

        public string SigningCertThumbprint { get; set; } = null!;
        public string EncryptionCertThumbprint { get; set; } = null!;

        public double AccessTokenLifetimeMinutes { get; set; } = 5;
        public double RefreshTokenLifetimeHours { get; set; } = 5;

        public TimeSpan AccessTokenLifetime => TimeSpan.FromMinutes(AccessTokenLifetimeMinutes);
        public TimeSpan RefreshTokenLifetime => TimeSpan.FromHours(RefreshTokenLifetimeHours);
    }
}