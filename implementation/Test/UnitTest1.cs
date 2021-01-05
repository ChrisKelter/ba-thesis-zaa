using System;
using System.Linq;
using System.Text.Json.Serialization;
using Management;
using Management.Data.Model;
using Newtonsoft.Json;
using NUnit.Framework;


namespace Test
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
            Console.Out.WriteLine("setup goes here");
        }

        [Test]
        public void Test1()
        {
            const string userName = "admin";
            const string email = "admin@example.com";
            var user = new User {UserName = userName, Email = email};
            Console.Out.WriteLine(user);

            Assert.AreEqual(user.UserName, userName);
            Assert.AreEqual(user.Email, email);
        }

        [Test]
        public void RandomString()
        {
            for (var len = 0; len < 128; len++)
            {
                var s = Util.RandomString(len);
                Assert.AreEqual(s.Length, len);
            }
        }

        [Test]
        public void jsonLoop()
        {
            var user = new User() {UserName = "u"};
            var product = new Product() {Name = "p"};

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