using AuthenticationService;
using Microsoft.AspNetCore.Mvc;

namespace Auth.DTO
{
    public static class OAuthError
    {
        public static ActionResult InvalidRequest(string? errorDescription = null,
            AuthorizationRequest? request = null) =>
            Error("invalid_request", errorDescription, request);

        public static ActionResult AccessDenied(AuthorizationRequest? request = null,
            string? errorDescription = null) =>
            Error("access_denied", errorDescription, request);

        public static ActionResult
            InvalidClient(string? errorDescription = null, AuthorizationRequest? request = null) =>
            Error("invalid_client", errorDescription, request);

        public static ActionResult
            InvalidGrant(string? errorDescription = null, AuthorizationRequest? request = null) =>
            Error("invalid_grant", errorDescription, request);

        public static ActionResult
            InvalidScope(string? errorDescription = null, AuthorizationRequest? request = null) =>
            Error("invalid_scope", errorDescription, request);

        public static ActionResult UnauthorizedClient(string? errorDescription = null,
            AuthorizationRequest? request = null) =>
            Error("unauthorized_client", errorDescription, request);

        public static ActionResult UnsupportedGrantType(string? errorDescription = null,
            AuthorizationRequest? request = null) =>
            Error("unsupported_grant_type", errorDescription, request);


        private static ActionResult Error(string error, string? errorDescription = null,
            AuthorizationRequest? authorizationRequest = null)
        {
            if (authorizationRequest?.redirect_uri is not null)
                return new RedirectResult(authorizationRequest.redirect_uri.AppendArguments(
                    new("error", error),
                    new("error_description", errorDescription),
                    new("state", authorizationRequest.state)));

            if (errorDescription is null)
                return new BadRequestObjectResult(new {error});

            return new BadRequestObjectResult(new
            {
                error,
                error_description = errorDescription,
            });
        }
    }
}