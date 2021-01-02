using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AuthenticationService.Controllers.DTO;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Product = AuthenticationService.Data.Model.Product;
using User = AuthenticationService.Data.Model.User;

namespace AuthenticationService.Data.Manager
{
    public interface ITokenManager
    {
        Task<TokenResponse> GenerateTokenResponse(User user, Product product);
    }

    public class TokenManager : ITokenManager
    {
        private readonly UserManager<User> _userManager;
        private readonly IRefreshTokenManager _refreshTokenManager;
        private readonly ILogger<TokenManager> _logger;
        private readonly TimeSpan _accessTokenLifespan;
        private readonly string _issuer;
        private readonly string _secret;

        public TokenManager(UserManager<User> userManager, IRefreshTokenManager refreshTokenManager,
            ILogger<TokenManager> logger, IConfiguration configuration)
        {
            _userManager = userManager;
            _refreshTokenManager = refreshTokenManager;
            _logger = logger;
            _accessTokenLifespan =
                TimeSpan.FromMinutes(configuration.GetSection("Oauth:AccessTokenLifespanMinutes").Get<double>());
            _issuer = configuration["JWT:ValidIssuer"];
            _secret = configuration["JWT:Secret"];
        }


        public async Task<TokenResponse> GenerateTokenResponse(User user, Product product)
        {
            var accessToken = await GenerateAccessToken(user, product);
            var refreshToken = _refreshTokenManager.Create(user, product);

            _logger.LogInformation($"{user} retrieved token successfully");
            return new TokenResponse(new JwtSecurityTokenHandler().WriteToken(accessToken), refreshToken,
                accessToken.ValidTo);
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

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));


            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: product.Id,
                expires: DateTime.Now.Add(_accessTokenLifespan),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );
            return token;
        }
    }
}