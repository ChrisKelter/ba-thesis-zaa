/*using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Manager
{
    public interface IKeyManager
    {
        Task<RsaSecurityKey> PublicKey();
        Task<RsaSecurityKey> PrivateKey();
        Task<JsonWebKeySet> Jwks();

    }

    public class KeyManager : IKeyManager
    {
        private readonly string _publicKeyPath;
        private readonly string _privateKeyPath;

        public KeyManager(IConfiguration configuration)
        {
            _publicKeyPath = configuration["JWT:PublicKeyFile"];
            _privateKeyPath = configuration["JWT:PrivateKeyFile"];
        }

        public async Task<RsaSecurityKey> PublicKey() => await ImportKey(_publicKeyPath);

        public async Task<RsaSecurityKey> PrivateKey() => await ImportKey(_privateKeyPath);

        public async Task<JsonWebKeySet> Jwks()
        {
            var jsonWebKeySet = new JsonWebKeySet();

            var publicKey = await PublicKey();
            var jsonWebKey = JsonWebKeyConverter.ConvertFromRSASecurityKey(publicKey);

            jsonWebKeySet.Keys.Add(jsonWebKey);
            return jsonWebKeySet;
        }
        
        private static async Task<RsaSecurityKey> ImportKey(string path)
        {
            RSA rsa = RSA.Create();
            var key = await File.ReadAllTextAsync(path);
            rsa.ImportFromPem(key);
            return new RsaSecurityKey(rsa);
        }
    }
}*/