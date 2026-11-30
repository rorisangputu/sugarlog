using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SugarLog.Application.Interfaces.Users;

namespace SugarLog.Api.Tests;

public sealed class ApiMeEndpointTests
{
    [Fact]
    public async Task GetMe_WithValidScope_ResolvesTheTokenIdentity()
    {
        var repository = new RecordingUserIdentityRepository();
        var issuer = "https://issuer.example/";
        var subject = "external-subject-123";

        using var factory = CreateFactory(
            repository,
            new Claim("iss", issuer),
            new Claim("sub", subject),
            new Claim("scp", "access_as_user"));

        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<MeResponse>();

        Assert.NotNull(body);
        Assert.Equal(repository.UserId, body.UserId);
        Assert.Equal(issuer, repository.Issuer);
        Assert.Equal(subject, repository.Subject);
    }

    [Fact]
    public async Task GetMe_WithoutRequiredScope_ReturnsForbidden()
    {
        using var factory = CreateFactory(
            new RecordingUserIdentityRepository(),
            new Claim("iss", "https://issuer.example/"),
            new Claim("sub", "external-subject-123"));

        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static WebApplicationFactory<Program> CreateFactory(
        RecordingUserIdentityRepository repository,
        params Claim[] claims)
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<IUserIdentityRepository>();
                    services.AddSingleton<IUserIdentityRepository>(repository);
                    services.AddSingleton(new TestClaims(claims));

                    services
                        .AddAuthentication(options =>
                        {
                            options.DefaultAuthenticateScheme =
                                TestAuthHandler.SchemeName;
                            options.DefaultChallengeScheme =
                                TestAuthHandler.SchemeName;
                        })
                        .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                            TestAuthHandler.SchemeName,
                            _ => { });
                });
            });
    }

    private sealed record MeResponse(Guid UserId);

    private sealed record TestClaims(IEnumerable<Claim> Claims);

    private sealed class RecordingUserIdentityRepository
        : IUserIdentityRepository
    {
        public Guid UserId { get; } = Guid.NewGuid();
        public string? Issuer { get; private set; }
        public string? Subject { get; private set; }

        public Task<Guid> GetOrCreateUserIdAsync(
            string issuer,
            string subject,
            CancellationToken cancellationToken = default)
        {
            Issuer = issuer;
            Subject = subject;
            return Task.FromResult(UserId);
        }
    }

    private sealed class TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        TestClaims testClaims)
        : AuthenticationHandler<AuthenticationSchemeOptions>(
            options,
            logger,
            encoder)
    {
        public const string SchemeName = "Test";

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var identity = new ClaimsIdentity(testClaims.Claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
