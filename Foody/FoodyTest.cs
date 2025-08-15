using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;







namespace Foody
{
    [TestFixture]
    public class FoodyTests
    {
        private RestClient client;
        private static string createdFoodId;
        private object response;
        private const string baseUrl = "http://softuni-qa-loadbalancer-2137572849.eu-north-1.elb.amazonaws.com:86";

        public object FoodTests { get; private set; }

        [OneTimeSetUp]
        public void Setup()
        {
            string token = GetJwtToken("Ema1", "Ema123456");

            var options = new RestClientOptions(baseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };

            client = new RestClient(options);
        }

        private string GetJwtToken(string username, string password)
        {
            var logginClient = new RestClient(baseUrl);
            var request = new RestRequest("/api/User/Authentication", Method.Post);

            request.AddJsonBody(new { username, password });

            var response = logginClient.Execute(request);

            var json = JsonSerializer.Deserialize<JsonElement>(response.Content);

            return json.GetProperty("accessToken").GetString() ?? string.Empty;

 
        }


        // test 

        [Test,Order(1)]

            public void CreateFood_ShouldReturnCreated()
            { 
                var food = new
                {
                    Name = "New Food",
                    Description = "Delicious new food item",
                    Url = ""
                };

                var request = new RestRequest("/api/Food/Create", Method.Post);
                request.AddJsonBody(food);

                // act
                var response = client.Execute(request);

                // assert
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

                // Deserialize response and assert it contains foodId
                var json = JsonSerializer.Deserialize<JsonElement>(response.Content);

            // Save the created id in the static field
            createdFoodId = json.GetProperty("foodId").GetString() ?? string.Empty;
            Assert.That(createdFoodId, Is.Not.Null.And.Not.Empty, "Food ID should not be null or empty.");
            }



        [Test, Order(2)]
        public void EditFoodTitle_ShouldReurnOk()
        {
            var changes = new[]
            {
                new {path = "/name", op = "replace", value = "Updated food name"}
            };
            var request = new RestRequest($"/api/Food/Edit/{createdFoodId}", Method.Patch);

            request.AddJsonBody(changes);

            // act
            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            // Optionally, you can deserialize and assert the response content here if needed.
        }

        [Test, Order(3)]

        public void GetAllFoods_ShouldReturnNonEmptyList()
        {
            // arrange
            var request = new RestRequest("/api/Food/All", Method.Get);

            // act
            var response = this.client.Execute(request);

            // assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            // Deserialize and check that it returns a non-empty array
            var responseBody = JsonSerializer.Deserialize<JsonElement>(response.Content);

            Assert.That(responseBody.ValueKind, Is.EqualTo(JsonValueKind.Array), "Response should be an array");
            Assert.That(responseBody.GetArrayLength(), Is.GreaterThan(0), "Response array should not be empty");
        }


        [Test, Order(4)]
        public void DeleteFood_ShouldReturnSuccess()
        {
            var request = new RestRequest($"/api/Food/Delete/{createdFoodId}", Method.Delete);
            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }



        [Test,Order(5)]

        public void CreateFood_WithoutRequiredFields_ShouldReturnBadRequests()

        {
            var food = new
            {
                Name = "",
                Description = ""
            };

            var request = new RestRequest("/api/Food/Create", Method.Post);
            request.AddJsonBody(food);
            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo((HttpStatusCode)HttpStatusCode.BadRequest));

                
 
        }

        [Test, Order(6)]


        public void EditNonExistingFood_shoudReturnNotFound()
        {
            string fakeID = "123";
            var changes = new[]
            {
                new { path = "/name", op = "replace", value = "New Title"}

            };
            var request = new RestRequest($"/api/Food/Edit/{fakeID}", Method.Patch);
            request.AddJsonBody(changes);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));


        }


        [Test, Order(7)]

        public void DeleteNotExistingFood_ShouldReturnBadRequest()
        {
            string fakeID = "123";
            var request = new RestRequest($"/api/Food/Delete/{fakeID}", Method.Delete);
            var response = client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }


















        [OneTimeTearDown]
        public void Cleanup()
        {
            client?.Dispose();
        }
    }
}