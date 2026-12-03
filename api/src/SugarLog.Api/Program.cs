using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using SugarLog.Infrastructure.Persistence;
using SugarLog.Api.Configuration;
using SugarLog.Application.Interfaces.PatientProfiles;
using SugarLog.Infrastructure.Persistence.Repositories.PatientProfiles;
using SugarLog.Application.Services.PatientProfiles;
using SugarLog.Application.Interfaces.GlucoseReadings;
using SugarLog.Infrastructure.Persistence.Repositories.GlucoseReadings;
using SugarLog.Application.Services.GlucoseReadings;
using SugarLog.Application.Interfaces.Users;
using SugarLog.Application.Services.Users;
using SugarLog.Infrastructure.Persistence.Repositories.Users;
using System.Security.Claims;
using Azure.Core;
using Azure.Identity;
using Npgsql;
using SugarLog.Api.Observability;
using Azure.Monitor.OpenTelemetry.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

if (!string.IsNullOrWhiteSpace(
        builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
{
    builder.Services.AddOpenTelemetry().UseAzureMonitor();
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(
        builder.Configuration.GetSection("AzureAd"));

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ApiAccess", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireAssertion(context =>
        {
            var scopeValue =
                context.User.FindFirst("scp")?.Value ??
                context.User.FindFirst("scope")?.Value ??
                context.User
                    .FindFirst("http://schemas.microsoft.com/identity/claims/scope")
                    ?.Value;

            return scopeValue?
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Contains("access_as_user", StringComparer.Ordinal) == true;
        });
    });
});

builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

if (allowedOrigins.Length == 0)
{
    throw new InvalidOperationException(
        "At least one CORS allowed origin must be configured.");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("WebApp", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var configuredConnection =
    builder.Configuration.GetConnectionString("SugarLog")
    ?? throw new InvalidOperationException(
        "Connection string 'SugarLog' was not found.");

var useManagedIdentity =
    builder.Configuration.GetValue<bool>("Database:UseManagedIdentity");

var npgsqlConnectionString = useManagedIdentity
    ? configuredConnection
    : PostgresConnectionStringParser.ToNpgsql(configuredConnection);

var dataSourceBuilder =
    new NpgsqlDataSourceBuilder(npgsqlConnectionString);

if (useManagedIdentity)
{
    var managedIdentityClientId =
        builder.Configuration["Database:ManagedIdentityClientId"];

    if (string.IsNullOrWhiteSpace(managedIdentityClientId))
    {
        throw new InvalidOperationException(
            "Database:ManagedIdentityClientId is required when managed identity is enabled.");
    }

    var credential = new DefaultAzureCredential(
        new DefaultAzureCredentialOptions
        {
            ManagedIdentityClientId = managedIdentityClientId
        });

    builder.Services.AddSingleton<TokenCredential>(credential);

    dataSourceBuilder.UsePeriodicPasswordProvider(
        async (_, cancellationToken) =>
        {
            var token = await credential.GetTokenAsync(
                new TokenRequestContext(
                [
                    "https://ossrdbms-aad.database.windows.net/.default"
                ]),
                cancellationToken);

            return token.Token;
        },
        successRefreshInterval: TimeSpan.FromMinutes(50),
        failureRefreshInterval: TimeSpan.FromSeconds(10));
}

var dataSource = dataSourceBuilder.Build();
builder.Services.AddSingleton(dataSource);

builder.Services.AddDbContext<SugarLogDbContext>(options =>
    options.UseNpgsql(dataSource));

//Repo and Service Register
builder.Services.AddScoped<IPatientProfileRepository, PatientProfileRepository>();
builder.Services.AddScoped<PatientProfileService>();
builder.Services.AddScoped<IGlucoseReadingRepository, GlucoseReadingRepository>();
builder.Services.AddScoped<GlucoseReadingService>();
builder.Services.AddScoped<IUserIdentityRepository, UserIdentityRepository>();
builder.Services.AddScoped<UserAccountService>();

var app = builder.Build();

app.UseCors("WebApp");
app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapGet("/", () => "Hello World!");
app.MapHealthChecks("/health");


app.MapGet(
    "/api/me",
    async (
        ClaimsPrincipal principal,
        UserAccountService userAccountService,
        CancellationToken cancellationToken) =>
    {
        var issuer = principal.FindFirst("iss")?.Value;

        var subject =
            principal.FindFirst("sub")?.Value ??
            principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(issuer) ||
            string.IsNullOrWhiteSpace(subject))
        {
            return Results.Unauthorized();
        }

        var userId = await userAccountService.ResolveUserIdAsync(
            issuer,
            subject,
            cancellationToken);

        return Results.Ok(new { userId });
    })
    .RequireAuthorization("ApiAccess");

app.Run();

public partial class Program { }
