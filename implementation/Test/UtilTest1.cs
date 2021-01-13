using System;
using Management;
using Management.Data.Model;
using Newtonsoft.Json;
using NUnit.Framework;


namespace Test
{
    public class Tests
    {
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