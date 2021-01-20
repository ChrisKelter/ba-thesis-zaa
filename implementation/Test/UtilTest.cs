using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Web;
using Management;
using Management.Data.Model;
using Newtonsoft.Json;
using NUnit.Framework;


namespace Test
{
    public class Tests
    {
        
        [Test]
        public void GenerateRsa()
        {
           using RSA rsa = RSA.Create();
           Console.WriteLine($"-----Private key-----{Environment.NewLine}{Convert.ToBase64String(rsa.ExportRSAPrivateKey())}{Environment.NewLine}");
           Console.WriteLine($"-----Public key-----{Environment.NewLine}{Convert.ToBase64String(rsa.ExportRSAPublicKey())}");
        }
        [Test]
        public void RandomString()
        {
            for (uint len = 0; len < 128; len++)
            {
                var s = Util.RandomString(len);
                Assert.AreEqual(s.Length, len);
            }
        }

        [Test]
        public void AppendArgument()
        {
            var uriString = "https://example.com";
            var uri = new Uri(uriString);
            
            var uriWithArguments = uri.AppendArguments(new ("kA", "vA"), new("kB", "vB"));

            var arguments = HttpUtility.ParseQueryString(new Uri(uriWithArguments).Query);
            Assert.IsTrue(uriWithArguments.StartsWith(uriString));
            Assert.AreEqual(arguments["kA"], "vA");
            Assert.AreEqual(arguments["kB"], "vB");
        }

        [Test]
        public void JsonLoop()
        {
            var user = new User {UserName = "u"};
            var product = new Product {Name = "p"};

            user.Products.Add(product);
            product.Users.Add(user);

            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
            };
            var s = JsonConvert.SerializeObject(product, settings);
            Console.WriteLine(s);
        }
    }
}