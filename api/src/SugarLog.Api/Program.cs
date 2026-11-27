using Microsoft.EntityFrameworkCore;
using SugarLog.Infrastructure.Persistence;
using SugarLog.Api.Configuration;
using SugarLog.Application.Interfaces.PatientProfiles;
using SugarLog.Infrastructure.Persistence.Repositories.PatientProfiles;
using SugarLog.Application.Services.PatientProfiles;
using SugarLog.Application.Interfaces.GlucoseReadings;
using SugarLog.Infrastructure.Persistence.Repositories.GlucoseReadings;
using SugarLog.Application.Services.GlucoseReadings;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();

var connectionUrl =
    builder.Configuration.GetConnectionString("SugarLog")
    ?? throw new InvalidOperationException(
        "Connection string 'SugarLog' was not found.");

var connectionString =
    PostgresConnectionStringParser.ToNpgsql(connectionUrl);

builder.Services.AddDbContext<SugarLogDbContext>(options =>
    options.UseNpgsql(connectionString));

//Repo and Service Register
builder.Services.AddScoped<IPatientProfileRepository, PatientProfileRepository>();
builder.Services.AddScoped<PatientProfileService>();
builder.Services.AddScoped<IGlucoseReadingRepository, GlucoseReadingRepository>();
builder.Services.AddScoped<GlucoseReadingService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapGet("/", () => "Hello World!");
app.MapHealthChecks("/health");

app.Run();

public partial class Program { }