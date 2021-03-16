namespace Management
{
    public class AuthOptions
    {
        public const string Key = "Auth";
        public string Authority { get; set; } = null!;
        public string ClientId { get; set; } = null!;
        public string? EncryptionCertThumbprint { get; set; }
    }
}