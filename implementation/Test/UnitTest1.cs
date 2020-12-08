using System;
using AuthenticationService.Data.Model;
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
            var user = new User(){UserName = userName, Email = email};
            Console.Out.WriteLine(user);

            Assert.AreEqual(user.UserName, userName);
            Assert.AreEqual(user.Email, email);
        }
    }
}