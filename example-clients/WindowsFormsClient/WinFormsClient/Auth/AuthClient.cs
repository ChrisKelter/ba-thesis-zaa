using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.OidcClient;
using IdentityModel.OidcClient.Browser;
using IdentityModel.OidcClient.Results;

namespace WinFormsClient.Auth
{
    public class AuthClient
    {
        private readonly OidcClient _client;
        private AuthData? _authData;

        public AuthClient(OidcClientOptions options)
        {
            _client = new OidcClient(options);
        }

        /**
         * Perform the login request without the windows_auth scope
         * Throws SecurityException if login fails
         */
        public async Task FormLogin(CancellationToken ct = default)
        {
            var scope = _client.Options.Scope.Replace("windows_auth", "").Trim();
            var loginRequest = new LoginRequest {BrowserDisplayMode = DisplayMode.Visible};
            await Login(scope, loginRequest, ct);
        }

        /**
         * Perform the login request with the windows_auth scope
         * first attempts without ui - falls back to form login
         * Throws SecurityException if login fails
         */
        public async Task WindowsAuthLogin(CancellationToken ct = default)
        {
            var scope = _client.Options.Scope + " windows_auth";
            var loginRequest = new LoginRequest {BrowserDisplayMode = DisplayMode.Visible};
            await Login(scope, loginRequest, ct);
        }

        private async Task Login(string scope, LoginRequest loginRequest, CancellationToken ct)
        {
            _client.Options.Scope = scope;
            var result = await _client.LoginAsync(loginRequest, ct);
            if (result.IsError) throw new SecurityException(result.Error);
            _authData = new AuthData(result);
        }

        /**
         * Returns the access token.
         * If it is expired first attempts a refresh
         * throws SecurityException if no valid access token can be retrieved
         */
        public async Task<string> GetAccessToken(CancellationToken ct = default)
        {
            if (_authData is null)
                throw new SecurityException("must login first");

            if (_authData.AccessTokenExpiration < DateTime.Now)
                return _authData.AccessToken;

            var refresh = await _client.RefreshTokenAsync(_authData.RefreshToken, cancellationToken: ct);
            if (refresh.IsError) throw new SecurityException(refresh.Error);

            _authData = new AuthData(refresh);
            return _authData.AccessToken;
        }
        
        /**
         * Returns the identity token.
         * If it is expired first attempts a refresh
         * throws SecurityException if no valid access token can be retrieved
         */
        public async Task<string> GetIdentityToken(CancellationToken ct = default)
        {
            if (_authData is null)
                throw new SecurityException("must login first");

            if (_authData.AccessTokenExpiration < DateTime.Now)
                return _authData.IdentityToken;

            var refresh = await _client.RefreshTokenAsync(_authData.RefreshToken, cancellationToken: ct);
            if (refresh.IsError) throw new SecurityException(refresh.Error);

            _authData = new AuthData(refresh);
            return _authData.IdentityToken;
        }
    }

    internal record AuthData(
        string AccessToken,
        string RefreshToken,
        string IdentityToken,
        DateTime AccessTokenExpiration)
    {
        public AuthData(LoginResult res) : this(
            res.AccessToken, res.RefreshToken, res.IdentityToken,
            res.AccessTokenExpiration) { }

        public AuthData(RefreshTokenResult res) : this(
            res.AccessToken, res.RefreshToken, res.IdentityToken,
            res.AccessTokenExpiration) { }
    }
}