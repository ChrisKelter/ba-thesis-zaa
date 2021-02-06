using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Auth.DTO;
using Auth.Repository;
using Management.Data.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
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
        private readonly IRefreshRepository _repository;
        private readonly uint _refreshTokenLength;
        private readonly IKeyManager _keyManager;

        public TokenManager(UserManager<User> userManager,
            ILogger<TokenManager> logger, IConfiguration configuration, IRefreshRepository repository,
            IKeyManager keyManager)
        {
            _userManager = userManager;
            _logger = logger;
            _repository = repository;
            _keyManager = keyManager;
            _accessTokenLifespan =
                TimeSpan.FromMinutes(configuration.GetSection("Oauth:AccessTokenLifespanMinutes").Get<double>());
            _refreshTokenLifespan =
                TimeSpan.FromHours(configuration.GetSection("Oauth:RefreshTokenLifespanHours").Get<double>());
            _issuer = configuration["JWT:Issuer"];
            _refreshTokenLength = configuration.GetSection("Oauth:RefreshTokenLength").Get<uint>();
        }


        public async Task<TokenResponse> GenerateTokenResponse(User user, Product product)
        {
            var accessToken = await GenerateAccessToken(user, product);
            var refreshToken = await GenerateRefreshToken(user, product);

            _logger.LogInformation("{User} retrieved token successfully", user);
            return new TokenResponse(
                new JwtSecurityTokenHandler().WriteToken(accessToken),
                refreshToken,
                accessToken.ValidTo
            );
        }

        private async Task<JwtSecurityToken> GenerateAccessToken(User user, Product product)
        {
            // add all products the user has access to the audiences
            var audience = JsonConvert.SerializeObject(user.Products.Select(p => p.ID));
            
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Iat, DateTimeOffset.Now.ToUnixTimeSeconds().ToString()),
                new(JwtRegisteredClaimNames.Azp, product.ID)
            };

            // var userRoles = await _userManager.GetRolesAsync(user);
            // authClaims.AddRange(userRoles.Select(userRole => new Claim(ClaimTypes.Role, userRole)));

            var notBefore = DateTime.UtcNow;
            var expires = notBefore.Add(_accessTokenLifespan);

            var privateKey = await _keyManager.PrivateKey();
            var signingCredentials = new SigningCredentials(privateKey, RsaSha256);

            return new JwtSecurityToken(_issuer, audience, claims, notBefore, expires, signingCredentials);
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
            return (await _repository.Add(refreshToken)).Token;
        }

        public async Task<RefreshToken?> FindAndRemoveRefreshToken(string token)
        {
            var refreshToken = await _repository.Get(token);
            if (refreshToken is null) return null;

            await _repository.Delete(refreshToken);
            return IsExpired(refreshToken.Expiration) ? null : refreshToken;
        }

        private static bool IsExpired(DateTime expiration) => expiration < DateTime.UtcNow;
    }
}