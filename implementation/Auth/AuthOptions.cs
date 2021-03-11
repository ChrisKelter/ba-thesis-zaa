using System;

namespace Auth
{
    public class AuthOptions
    {
        public const string Key = "AuthOptions";

        public string CertPath { get; set; } = "Keys"; 
        public string SigningCert { get; set; } = "sign.crt";
        public string EncryptionCert { get; set; } = "enc.crt";

        public double AccessTokenLifetimeMinutes { get; set; } = 5;
        public double RefreshTokenLifetimeHours { get; set; } = 5;

        public TimeSpan AccessTokenLifetime => TimeSpan.FromMinutes(AccessTokenLifetimeMinutes);
        public TimeSpan RefreshTokenLifetime => TimeSpan.FromMinutes(RefreshTokenLifetimeHours);
    }
}