using NUnit.Framework;

namespace Test.System
{
    public class TestAngularClient
    {
        [Test]
        public void StartClient()
        {
            AngularClient angularClient = new AngularClient();
            angularClient.start();
        }
    }
}