using System;
using System.Collections.Generic;
using System.Security.Claims;
using OpenIddict.Abstractions;

namespace Test.Authentication
{
    public class TestClaimsProvider
    {
        public IList<Claim> Claims { get; }
 
        public TestClaimsProvider(IList<Claim> claims)
        {
            Claims = claims;
        }
 
        public TestClaimsProvider()
        {
            Claims = new List<Claim>();
        }
 
        public static TestClaimsProvider WithAdminClaims()
        {
            var provider = new TestClaimsProvider();
            provider.Claims.Add(new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()));
            provider.Claims.Add(new Claim(OpenIddictConstants.Claims.Subject, "user-id-admin"));    //changed to OpenIddict Claims

            return provider;
        } 
        
        public static TestClaimsProvider WithWindowsAuth()
        {
            var provider = new TestClaimsProvider();
            provider.Claims.Add(new Claim(ClaimTypes.Name, "DOMAIN\\WindowsIdentity"));
            return provider;
        }
 
        public static TestClaimsProvider WithSusiClaims()
        {
            var provider = new TestClaimsProvider();
            provider.Claims.Add(new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()));
            provider.Claims.Add(new Claim(OpenIddictConstants.Claims.Subject, "user-id-susi"));
 
            return provider;
        }
    }
}