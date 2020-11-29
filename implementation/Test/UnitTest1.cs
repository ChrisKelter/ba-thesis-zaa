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
            const string firstName = "Peter";
            const string lastName = "Panierer";
            var user = new User(firstName, lastName);
            Console.Out.WriteLine(user);

            Assert.AreEqual(user.FirstName, firstName);
            Assert.AreEqual(user.LastName, lastName);
        }
    }
}