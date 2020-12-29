using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AuthenticationService.Controllers.DTO
{
    public class OAuthError : BadRequestObjectResult
    {
        public static OAuthError InvalidRequest(string? errorDescription = null) =>
            new("invalid_request", errorDescription);

        public static OAuthError InvalidClient(string? errorDescription = null) =>
            new("invalid_client", errorDescription);

        public static OAuthError InvalidGrant(string? errorDescription = null) =>
            new("invalid_grant", errorDescription);

        public static OAuthError InvalidScope(string? errorDescription = null) =>
            new("invalid_scope", errorDescription);

        public static OAuthError UnauthorizedClient(string? errorDescription = null) =>
            new("unauthorized_client", errorDescription);

        public static OAuthError UnsupportedGrantType(string? errorDescription = null) =>
            new("unsupported_grant_type", errorDescription);

        private OAuthError(string error, string? errorDescription = null) : base(new
        {
            error, error_description = errorDescription
        }){}
    }
}