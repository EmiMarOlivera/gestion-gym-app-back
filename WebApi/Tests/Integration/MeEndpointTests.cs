using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Tests.Integration;

public class MeEndpointTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public MeEndpointTests(ApiFactory factory)
    {
        _factory = factory;
        _factory.Seed();
    }

    private HttpClient Client(string? oid, string? scope = "access_as_user")
    {
        var client = _factory.CreateClient();
        if (oid is not null) client.DefaultRequestHeaders.Add(TestAuthHandler.OidHeader, oid);
        if (scope is not null) client.DefaultRequestHeaders.Add(TestAuthHandler.ScopeHeader, scope);
        return client;
    }

    [Fact]
    public async Task Me_returns_200_for_personal_trainer_with_organization()
    {
        var response = await Client(ApiFactory.PtOid).GetAsync("/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("PersonalTrainer", json.GetProperty("role").GetString());
        Assert.Equal(ApiFactory.OrganizationId, json.GetProperty("organizationId").GetGuid());
    }

    [Fact]
    public async Task Me_returns_200_for_alumn_without_organization()
    {
        var response = await Client(ApiFactory.AlumnOid).GetAsync("/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Alumn", json.GetProperty("role").GetString());
        Assert.Equal(JsonValueKind.Null, json.GetProperty("organizationId").ValueKind);
    }

    [Fact]
    public async Task Me_returns_404_for_unknown_oid()
    {
        var response = await Client("unknown").GetAsync("/me");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("ACCOUNT_NOT_FOUND", json.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Me_returns_401_without_token()
    {
        var response = await Client(null, null).GetAsync("/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_returns_403_without_required_scope()
    {
        var response = await Client(ApiFactory.PtOid, "other_scope").GetAsync("/me");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Health_is_anonymous()
    {
        var response = await Client(null, null).GetAsync("/health");

        Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.NotEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
