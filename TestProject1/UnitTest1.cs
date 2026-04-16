using System;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using RestSharp;
using RestSharp.Authenticators;
using TestProject1.Models;

namespace ExamPrepIdeaCenter
{
    [TestFixture]
    public class Tests
    {
        private RestClient client;
        private static lastCreatedIdeaId;

        private const string BaseUrl = "http://144.91.123.158:82";
        private const string staticToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJKd3RTZXJ2aWNlQWNjZXNzVG9rZW4iLCJqdGkiOiI1NjQzMjdlMi1lY2NmLTQ2MTYtYjgwZS04NTQyZDQwN2M4NDAiLCJpYXQiOiIwNC8xMy8yMDI2IDE2OjIxOjAzIiwiVXNlcklkIjoiOGY5ZjkwZTctZDUyOC00ODAzLTUzNmItMDhkZTc2YTJkM2VjIiwiRW1haWwiOiJ0ZXN0X3VzZXJfQkUxQG1haWwuY29tIiwiVXNlck5hbWUiOiJ0ZXN0X3VzZXJfQkUxIiwiZXhwIjoxNzc2MTE4ODYzLCJpc3MiOiJJZGVhQ2VudGVyX0FwcF9Tb2Z0VW5pIiwiYXVkIjoiSWRlYUNlbnRlcl9XZWJBUElfU29mdFVuaSJ9.8UKIK4sM4OtDGOfo58W_A8ruRY7ug7megj-qBC0n4IA";

        private const string loginEmail = "test_user_BE1@mail.com";
        private const string loginPassword = "123123";

        [OneTimeSetUp]
        public void Setup()
        {
            string jwtToken;

            if (string.IsNullOrWhiteSpace(staticToken))
            {
                jwtToken = staticToken;
            }
            else
            {
                jwtToken = GetJwtToken(loginEmail, loginPassword);
            }

            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(jwtToken)
            };

            this.client = new RestClient(options);
        }

        private string GetJwtToken(string email, string password)
        {
            var tempClient = new RestClient(BaseUrl);
            var request = new RestRequest("/api/User/Authentication", Method.Post);
            request.AddJsonBody(new { email, password });

            var response = tempClient.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var content = JsonSerializer.Deserialize<JsonElement>(response.Content);
                var token = content.GetProperty("token").GetString();

                if (string.IsNullOrWhiteSpace(token))
                {
                    throw new InvalidOperationException("Token not found in the response.");
                }

                return token;
            }
            else
            {
                throw new InvalidOperationException($"Failed to authenticate. Status code: {response.StatusCode}, Response: {response.Content}");
            }
        }

        [Order(1)]
        [Test]
        public void CreateIdea_WithRequiredFields_ShouldReturnSuccess()
        {
            var ideaData = new ideaDTO
            {
                Title = "Test Idea",
                Description = "Initial description",
                Url = ""
            };

            var request = new RestRequest("/api/Idea/Create", Method.Post);
            request.AddJsonBody(ideaData);

            var response = this.client.Execute(request);

            var creteResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expected status code is 200 OK".);
            Assert.That(createResponse.Msg, Is.EqualTo("Successfully created!"));
        }

        [Order(2)]
        [Test]
        public void GetAllIdeas_ShouldreturnSuucess()
        {
            var request = new RestRequest("/api/Idea/All", Method.Get);
            var response = this.client.Execute(request);

            var responseItems = JsonSerilizer.Deserialize<List<ApiResponseDTO>> (response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expected status code is 200 OK".);
            Assert.That(responseItems, Is.Not.Empty);
            Assert.That(responseItems, Is.Not.Null);

            lastCreatedIdeaId = responseItems.LastOrDefault()?.Id;
        }

        [Order(3)]
        [Test]
        pubic void EditExistingIdea_SouldReturnSuccess()
        {
            var editReuestData = new ideaDTO
            {
                Title = "Edited Idea",
                Description = "Edited description",
                Url = ""
            };

            var request = new RestRequest("/api/Idea/Edit", Method.Put);

            request.AddQueryParameter("ideaId", lastCreatedIdeaId);
            request.AddJsonBody(editRequestData);

            var response = this.client.Execute(request);

            var ediResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expected status code is 200 OK".);
            Assert.That(editResponse.Msg, Is.EqualTo("Edited successfully"));
        }

        [Order(4)]
        [Test]
        public void DeleteEditedIdea_ShouldReturnSuccess()
        {
            var request = new RestRequest("/api/Idea/Delete", Method.Delete);
            request.AddQueryParameter("ideaId", lastCreatedIdeaId);
            var response = this.client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Expected status code is 200 OK".);
            Assert.That(deleteResponse.Content, Is.EqualTo("\"The idea is deleted!\""));
        }

        [Order(5)]
        [Test]
        public void CreateIdea_WithMissingRequiredFields_ShouldReturnBadRequest()
        {
            var ideaData = new ideaDTO
            {
                Title = "",
                Description = "Other descripion",
                Url = ""
            }
            var request = new RestRequest("/api/Idea/Create", Method.Post);
            request.AddJsonBody(ideaData);

            var response = this.client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), "Expected status code 400 Bad Request".);
        }

        [Order(6)]
        [Test]
        public void EditNonExistingIdea_ShoudReturnBadRequest()
        {
            string nonExistingId = "99999";
            var editRequestData = new ideaDTO
            {
                Title = "Edited Title",
                Description = "Ba bla",
                Url = ""
            };
            var request = new RestRequest("/api/Idea/Edit", Method.Put);
            request.AddQueryParameter("ideaId", nonExistingId);
            request.AddJsonBody(editRequestData);

            var response = this.client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), "Expected status code 404 Bad Request.");
        }

        [Order(7)]
        [Test]
        public void DeleteNonExistingIdea_ShouldReturnBadRequest()
        {
            string nonExistingId = "99999";
            var request = new RestRequest("/api/Idea/Delete", Method.Delete);
            request.AddQueryParameter("ideaId", nonExistingId);

            var response = this.client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo.BadRequest, "Expected status code is 404 Bad Request");
            Assert.That(response.Content, Is.EqualTo("\"There is no such idea!\"");
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            this.client?.Dispose();
        }
    }
}