using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using BistroCore.Api.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BistroCore.Tests;

public class DishesAndAuthIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public DishesAndAuthIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetDishes_ReturnsOkWithSeededMenu()
    {
        var response = await _client.GetAsync("/api/dishes");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var dishes = await response.Content.ReadFromJsonAsync<List<DishDto>>();
        Assert.NotNull(dishes);
        Assert.NotEmpty(dishes);
    }

    [Fact]
    public async Task LoginAndGetProfile_WithSeededAdmin_ReturnsAdminProfile()
    {
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = "admin@bistrocore.local",
            Password = "Admin123!"
        });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        var tokens = await loginResponse.Content.ReadFromJsonAsync<AuthTokensResponseDto>();
        Assert.NotNull(tokens);
        Assert.False(string.IsNullOrWhiteSpace(tokens!.AccessToken));

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

        var meResponse = await _client.GetAsync("/api/users/me");
        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);

        var profile = await meResponse.Content.ReadFromJsonAsync<UserProfileDto>();
        Assert.NotNull(profile);
        Assert.Equal("admin@bistrocore.local", profile!.Email);
    }

    [Fact]
    public async Task CreateDish_WithoutAuth_ReturnsUnauthorized()
    {
        var response = await _client.PostAsJsonAsync("/api/dishes", new CreateDishDto
        {
            Name = "Test Pasta",
            Category = "Pasta",
            Price = 11.50m,
            PrepTimeMinutes = 12
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UnsupportedAcceptLanguageHeader_ReturnsNotAcceptable()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/dishes");
        request.Headers.Add("Accept-Language", "fr-FR");

        var response = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.NotAcceptable, response.StatusCode);
    }
}
