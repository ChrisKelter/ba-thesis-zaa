using System;
using Management.Data.Model;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;

// ReSharper disable InconsistentNaming
namespace Auth.DTO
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
        public Product? product { get; }
        public string? message { get; }
        public OpenIddictRequest request { get;}

        public LoginViewModel(OpenIddictRequest request, Product? product, string? message)
        {
            this.product = product;
            this.message = message;
            this.request = request;
        }
    }
}