using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Auth.DTO;
using Auth.Repository;
using Management.Data.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using static Management.Util;
using static Microsoft.IdentityModel.Tokens.SecurityAlgorithms;

namespace Auth.Manager
{
    public interface ITokenManager
    {
        Task<TokenResponse> GenerateTokenResponse(User user, Product product);
        public Task<RefreshToken?> FindAndRemoveRefreshToken(string token);
    }

    public class TokenManager : ITokenManager
    {
        private readonly UserManager<User> _userManager;
        private readonly ILogger<TokenManager> _logger;
        private readonly TimeSpan _accessTokenLifespan;
        private readonly TimeSpan _refreshTokenLifespan;
        private readonly string _issuer;
        private readonly string _secret;
        private readonly IRefreshRepository _repository;
        private uint _refreshTokenLength;
        private string privateKeyFromConfig;


        public TokenManager(UserManager<User> userManager,
            ILogger<TokenManager> logger, IConfiguration configuration, IRefreshRepository repository)
        {
            _userManager = userManager;
            _logger = logger;
            _repository = repository;
            _accessTokenLifespan =
                TimeSpan.FromMinutes(configuration.GetSection("Oauth:AccessTokenLifespanMinutes").Get<double>());
            _refreshTokenLifespan =
                TimeSpan.FromDays(configuration.GetSection("Oauth:RefreshTokenLifespanDays").Get<double>());
            _issuer = configuration["JWT:ValidIssuer"];
            _secret = configuration["JWT:Secret"];
            _refreshTokenLength = configuration.GetSection("Oauth:RefreshTokenLength").Get<uint>();
            
            privateKeyFromConfig = configuration["JWT:PrivateKey"];
        }


        public async Task<TokenResponse> GenerateTokenResponse(User user, Product product)
        {
            var accessToken = await GenerateAccessToken(user, product);
            var refreshToken = await GenerateRefreshToken(user, product);

            _logger.LogInformation($"{user} retrieved token successfully");
            return new TokenResponse(
                new JwtSecurityTokenHandler().WriteToken(accessToken),
                refreshToken,
                accessToken.ValidTo
            );
        }

        private async Task<JwtSecurityToken> GenerateAccessToken(User user, Product product)
        {
            var authClaims = new List<Claim>
            {
                new(ClaimTypes.Name, user.UserName),
                new(JwtRegisteredClaimNames.Iat, DateTimeOffset.Now.ToUnixTimeSeconds().ToString())
            };

            var userRoles = await _userManager.GetRolesAsync(user);
            authClaims.AddRange(userRoles.Select(userRole => new Claim(ClaimTypes.Role, userRole)));

            
            var signingCredentials = SigningCredentials();


            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: product.Id,
                expires: DateTime.UtcNow.Add(_accessTokenLifespan),
                claims: authClaims,
                signingCredentials: signingCredentials
            );
            return token;
        }

        private SigningCredentials SigningCredentials()
        {
            RSA rsa = RSA.Create();
            var privateKeyBytes = Convert.FromBase64String(privateKeyFromConfig);
            rsa.ImportRSAPrivateKey(privateKeyBytes, out _);
            var key = new RsaSecurityKey(rsa);
            var signingCredentials = new SigningCredentials(key, RsaSha256);
            return signingCredentials;
        }

        private async Task<string> GenerateRefreshToken(User user, Product product)
        {
            var token = RandomString(_refreshTokenLength);
            var refreshToken = new RefreshToken
            {
                Token = token,
                User = user,
                Product = product,
                Expiration = DateTime.UtcNow.Add(_refreshTokenLifespan)
            };
            return (await _repository.Save(refreshToken)).Token;
        }

        public async Task<RefreshToken?> FindAndRemoveRefreshToken(string token)
        {
            var refreshToken = await _repository.Find(token);
            if (refreshToken is null) return null;

            await _repository.Remove(refreshToken);
            return IsExpired(refreshToken.Expiration) ? null : refreshToken;
        }

        private static bool IsExpired(DateTime expiration) => expiration < DateTime.UtcNow;
    }
}