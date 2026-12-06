using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace WebGoat.Tests;

public class AccessRestrictionTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public AccessRestrictionTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private async Task<HttpResponseMessage> SendRequest(
        string method,
        string endpoint,
        string? userType = null)
    {
        var client = _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        if (userType != null)
            client.DefaultRequestHeaders.Add("X-Test-User", userType);

        var request = new HttpRequestMessage(
            new HttpMethod(method), endpoint);

        return await client.SendAsync(request);
    }

    private static bool IsAuthenticationRejected(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized ||
            response.StatusCode == HttpStatusCode.Forbidden)
            return true;

        var location = response.Headers.Location?.OriginalString ?? "";

        return response.StatusCode == HttpStatusCode.Redirect &&
            (location.Contains("Login", StringComparison.OrdinalIgnoreCase) ||
                location.Contains("AccessDenied", StringComparison.OrdinalIgnoreCase) ||
                location.Contains("StatusCode?code=401", StringComparison.OrdinalIgnoreCase) ||
                location.Contains("StatusCode?code=403", StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsForbidden(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.Forbidden)
            return true;

        var location = response.Headers.Location?.OriginalString ?? "";

        return response.StatusCode == HttpStatusCode.Redirect &&
            (location.Contains("AccessDenied", StringComparison.OrdinalIgnoreCase) ||
                location.Contains("StatusCode?code=403", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("GET", "/Account/Login")]
    [InlineData("POST", "/Account/Login")]
    [InlineData("GET", "/Account/Register")]
    [InlineData("POST", "/Account/Register")]
    [InlineData("GET", "/Blog/Index")]
    [InlineData("GET", "/Cart/Index")]
    [InlineData("POST", "/Cart/AddOrder")]
    [InlineData("GET", "/Cart/RemoveOrder")]
    [InlineData("GET", "/Home/Index")]
    [InlineData("GET", "/Home/About")]
    [InlineData("GET", "/Home/Error")]
    [InlineData("GET", "/Product/Search")]
    [InlineData("GET", "/StatusCode/StatusCode")]
    public async Task PublicEndpoints_ShouldAllowAnonymousUsers(
        string method,
        string endpoint)
    {
        using var response = await SendRequest(method, endpoint);

        Assert.False(
            IsAuthenticationRejected(response),
            $"{method} {endpoint} unexpectedly rejected an anonymous user.");
    }

    [Theory]
    [InlineData("GET", "/Account/Logout")]
    [InlineData("GET", "/Account/MyAccount")]
    [InlineData("GET", "/Account/ViewAccountInfo")]
    [InlineData("GET", "/Account/ChangeAccountInfo")]
    [InlineData("POST", "/Account/ChangeAccountInfo")]
    [InlineData("GET", "/Account/ChangePassword")]
    [InlineData("POST", "/Account/ChangePassword")]
    [InlineData("GET", "/Blog/Comment/1")]
    [InlineData("POST", "/Blog/Comment/1")]
    [InlineData("GET", "/Checkout/Checkout")]
    [InlineData("POST", "/Checkout/Checkout")]
    [InlineData("GET", "/Checkout/Receipt")]
    [InlineData("GET", "/Checkout/Receipts")]
    [InlineData("GET", "/Checkout/PackageTracking")]
    [InlineData("GET", "/Checkout/GoToExternalTracker")]
    public async Task AuthenticatedEndpoints_ShouldRejectAnonymousUsers(
        string method,
        string endpoint)
    {
        using var response = await SendRequest(method, endpoint);

        Assert.True(
            IsAuthenticationRejected(response),
            $"{method} {endpoint} was not rejected as expected. " +
            $"Status: {(int)response.StatusCode} ({response.StatusCode}). " +
            $"Location: {response.Headers.Location}");
    }

    [Theory]
    [InlineData("GET", "/Account/AddUserTemp")]
    [InlineData("POST", "/Account/AddUserTemp")]
    [InlineData("GET", "/Blog/Create")]
    [InlineData("POST", "/Blog/Create")]
    [InlineData("GET", "/Home/Admin")]
    [InlineData("GET", "/Product/Manage")]
    [InlineData("GET", "/Product/Add")]
    [InlineData("POST", "/Product/Add")]
    [InlineData("GET", "/Product/Edit/1")]
    [InlineData("POST", "/Product/Edit/1")]
    public async Task AdminEndpoints_ShouldRejectAnonymousUsers(
        string method,
        string endpoint)
    {
        using var response = await SendRequest(method, endpoint);

        Assert.True(
            IsAuthenticationRejected(response),
            $"{method} {endpoint} did not reject an anonymous user.");
    }

    [Theory]
    [InlineData("GET", "/Account/AddUserTemp")]
    [InlineData("POST", "/Account/AddUserTemp")]
    [InlineData("GET", "/Blog/Create")]
    [InlineData("POST", "/Blog/Create")]
    [InlineData("GET", "/Home/Admin")]
    [InlineData("GET", "/Product/Manage")]
    [InlineData("GET", "/Product/Add")]
    [InlineData("POST", "/Product/Add")]
    [InlineData("GET", "/Product/Edit/1")]
    [InlineData("POST", "/Product/Edit/1")]
    public async Task AdminEndpoints_ShouldRejectOrdinaryUsers(
        string method,
        string endpoint)
    {
        using var response = await SendRequest(method, endpoint, "User");

        Assert.True(
            IsForbidden(response),
            $"{method} {endpoint} did not forbid an ordinary authenticated user.");
    }

    [Theory]
    [InlineData("GET", "/Account/AddUserTemp")]
    [InlineData("POST", "/Account/AddUserTemp")]
    [InlineData("GET", "/Blog/Create")]
    [InlineData("POST", "/Blog/Create")]
    [InlineData("GET", "/Home/Admin")]
    [InlineData("GET", "/Product/Manage")]
    [InlineData("GET", "/Product/Add")]
    [InlineData("POST", "/Product/Add")]
    [InlineData("GET", "/Product/Edit/1")]
    [InlineData("POST", "/Product/Edit/1")]
    public async Task AdminEndpoints_ShouldNotRejectAdministrators(
        string method,
        string endpoint)
    {
        using var response = await SendRequest(method, endpoint, "Admin");

        Assert.False(
            IsAuthenticationRejected(response),
            $"{method} {endpoint} unexpectedly rejected an administrator.");
    }

}
