using System;

namespace Auth
{
    /// <summary>
    /// Configurable values for the authentication server
    /// To be set in the appsettings.json
    /// </summary>
    public class AuthOptions
    {
        /// <summary>
        /// The name of the json object that holds these options
        /// </summary>
        public const string Key = "AuthOptions";

        /// <summary>
        /// Thumbprint of the certificate to sign the OpenID tokens
        /// Certificate should be stored in the certification store of the User running the server
        /// </summary>
        public string SigningCertThumbprint { get; set; } = null!;
        
        /// <summary>
        /// Thumbprint of the certificate to encrypt the OpenID access tokens
        /// Certificate should be stored in the certification store of the User running the server
        /// The Products should also have access the this certificate in order to decrypt the access tokens 
        /// </summary>
        public string EncryptionCertThumbprint { get; set; } = null!;

        /// <summary>
        /// The Lifetime of access tokens in Minutes 
        /// </summary>
        public double AccessTokenLifetimeMinutes { get; set; } = 5;
        
        /// <summary>
        /// The lifetime of refresh tokens in hours
        /// </summary>
        public double RefreshTokenLifetimeHours { get; set; } = 5;

        /// <summary>
        /// The lifetime of access tokens as TimeSpan
        /// </summary>
        public TimeSpan AccessTokenLifetime => TimeSpan.FromMinutes(AccessTokenLifetimeMinutes);
        
        /// <summary>
        /// The lifetime of refresh tokens as TimeSpan
        /// </summary>
        public TimeSpan RefreshTokenLifetime => TimeSpan.FromHours(RefreshTokenLifetimeHours);
    }
}