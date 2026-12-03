
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using WebGoatCore;

namespace WebGoat.Tests
{
    public class RateLimitTests
    {
        private static async Task<string> GetAntiforgeryToken(
            HttpClient client,
            string endpoint)
        {
            using var response = await client.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();

            var html = await response.Content.ReadAsStringAsync();

            var match = Regex.Match(
                html,
                @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");

            if (!match.Success)
                throw new InvalidOperationException(
                    "Could not find antiforgery token in the response.");

            return match.Groups[1].Value;
        }

        private static async Task TestRateLimit(
            string endpoint,
            int permittedRequests)
        {
            using var factory = new WebApplicationFactory<Program>();

            using var client = factory.CreateClient(
                new WebApplicationFactoryClientOptions
                {
                    AllowAutoRedirect = false
                });

            for (int i = 0; i <= permittedRequests; i++)
            {
                var token = await GetAntiforgeryToken(client, endpoint);

                using var content = new FormUrlEncodedContent(
                    new Dictionary<string, string>
                    {
                        ["__RequestVerificationToken"] = token
                    });

                using var response = await client.PostAsync(endpoint, content);

                if (i < permittedRequests)
                {
                    Assert.False(
                        response.StatusCode == HttpStatusCode.Redirect &&
                        response.Headers.Location?.OriginalString.Contains("code=429") == true,
                        $"Request {i + 1} was rate-limited unexpectedly.");
                }
                else
                {
                    Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

                    Assert.Contains(
                        "code=429",
                        response.Headers.Location?.OriginalString ?? "");
                }
            }
        }

        [Fact]
        public async Task Login_ShouldRejectRequest11()
        {
            await TestRateLimit("/Account/Login", 10);
        }

        [Fact]
        public async Task Register_ShouldRejectRequest4()
        {
            await TestRateLimit("/Account/Register", 3);
        }

        [Fact]
        public async Task ChangePassword_ShouldRejectRequest4()
        {
            // Requires an authenticated test user.
            // Implement after configuring test authentication.
            await Task.CompletedTask;
        }

        [Fact]
        public async Task GlobalLimiter_ShouldRejectRequest121()
        {
            using var factory = new WebApplicationFactory<Program>();

            using var client = factory.CreateClient(
                new WebApplicationFactoryClientOptions
                {
                    AllowAutoRedirect = false
                });

            for (int i = 0; i < 120; i++)
            {
                using var response = await client.GetAsync("/");
                
                Assert.False(
                    response.StatusCode == HttpStatusCode.Redirect &&
                    response.Headers.Location?.OriginalString.Contains("code=429") == true,
                    $"Global limiter rejected request {i + 1} unexpectedly.");
            }

            using var finalResponse = await client.GetAsync("/");

            Assert.Equal(HttpStatusCode.Redirect, finalResponse.StatusCode);
            Assert.Contains(
                "code=429",
                finalResponse.Headers.Location?.OriginalString ?? "");
        }
    }
}
