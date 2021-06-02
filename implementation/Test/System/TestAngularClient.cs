using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Test.System
{
    public class TestAngularClient
    {
        [Test]
        public async Task StartAndDisposeClient()
        {
            var angularClient = new AngularClient();
            await angularClient.Start();
            var httpClient = new HttpClient();
            
            var response = await httpClient.GetAsync("http://localhost:4200");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            angularClient.Dispose();

            Assert.ThrowsAsync<HttpRequestException>(async () => await httpClient.GetAsync("http://localhost:4200"));
        }
    }
}