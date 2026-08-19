using Asisya.ProviderOptimizer.Application.DTOs;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace Asisya.ProviderOptimizer.IntegrationTests;

public class ProviderOptimizerApiIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProviderOptimizerApiIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAvailableProviders_ShouldReturnOkStatusWithProvidersList()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/provideroptimizer/providers/available");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var providers = await response.Content.ReadFromJsonAsync<List<AvailableProviderDto>>();
        providers.Should().NotBeNull();
        providers.Should().NotBeEmpty();
    }

    [Fact]
    public async Task PostOptimize_ShouldReturnOkWithAssignedProvider_WhenRequestIsValidAndAuthenticated()
    {
        // 1. Authenticate and obtain real JWT Token
        var loginPayload = new LoginRequestDto("operador.asisya@asisya.com", "admin123");
        var loginResponse = await _client.PostAsJsonAsync("/api/v1/auth/login", loginPayload);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
        authResult.Should().NotBeNull();
        authResult!.Token.Should().NotBeNullOrEmpty();

        // 2. Set Authorization Bearer Header
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.Token);

        // 3. Execute POST /optimize
        var request = new OptimizeProviderRequestDto(
            AssistanceRequestId: Guid.NewGuid().ToString(),
            ServiceType: "TowTruck",
            ClientLatitude: 4.6500,
            ClientLongitude: -74.0500,
            SearchRadiusKm: 25.0
        );

        var response = await _client.PostAsJsonAsync("/api/v1/provideroptimizer/optimize", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var assigned = await response.Content.ReadFromJsonAsync<ProviderResponseDto>();
        assigned.Should().NotBeNull();
        assigned!.ProviderId.Should().NotBeEmpty();
        assigned.ServiceType.Should().Be("TowTruck");
        assigned.EstimatedEtaMinutes.Should().BeGreaterThan(0);
    }
}
