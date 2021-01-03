using System;
using Microsoft.AspNetCore.Mvc;

// ReSharper disable InconsistentNaming
namespace AuthenticationService.Controllers.DTO
{
    [BindProperties]
    public record TokenRequest
    {
        public string? refresh_token { get; set; }
        public string? grant_type { get; set; }
        public string? code { get; set; }
        public string? redirect_uri { get; set; }
        public string? client_id { get; set; }
        public string? code_verifier { get; set; }
    }

    [BindProperties]
    public record AuthorizationRequest
    {
        public string? response_type { get; set; }
        public string? client_id { get; set; }
        public Uri? redirect_uri { get; set; }
        public string? code_challenge { get; set; }
        public string? code_challenge_method { get; set; }
        public string? state { get; set; }
        public string? scope { get; set; }
    }

    public record LoginViewModel
    {
        public Data.Model.Product? product { get; set; }
        public string? message { get; set; }
    }
}