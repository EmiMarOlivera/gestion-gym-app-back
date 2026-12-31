using AppLogic.Interfaces;
using AppLogic.UseCases;
using Azure.Identity;
using DataAccess;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System;
using System.Text.Json.Serialization;
using TrainerApp.DataAccess;
using TrainerApp.DataAccess.Seeding;
using WebApi.Endpoints;
using WebApi.Infrastructure;
using WebApi.Security;


var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddHealthChecks();

var keyVaultUri = builder.Configuration["KeyVaultUri"];
if (!string.IsNullOrEmpty(keyVaultUri))
{
    builder.Configuration.AddAzureKeyVault(new Uri(keyVaultUri), new DefaultAzureCredential());
}

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        };
        return Task.CompletedTask;
    });
});

// Authentication: plain JwtBearer. The authority is the External ID (ciamlogin.com) v2.0 endpoint; issuer and
// signing keys come from its OIDC metadata, so the ciamlogin issuer format is never hardcoded here.
var azureAd = builder.Configuration.GetSection(AuthConstants.AzureAdSection);
var instance = (azureAd["Instance"] ?? string.Empty).TrimEnd('/');
var tenantId = azureAd["TenantId"];
var clientId = azureAd["ClientId"];
var audience = azureAd["Audience"];

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = $"{instance}/{tenantId}/v2.0";
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidAudiences = new[] { clientId, audience }.Where(a => !string.IsNullOrWhiteSpace(a)).Select(a => a!).ToArray(),
            ClockSkew = TimeSpan.FromMinutes(2)
        };
    });



builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>(
    customTestQuery: async (db, ct) =>
    {
        await db.Database.OpenConnectionAsync(ct);
        await db.Database.CloseConnectionAsync();
        return true;
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(AuthConstants.RequireAccessAsUserPolicy, policy => policy
        .RequireAuthenticatedUser()
        .RequireAssertion(ctx => ctx.User.HasScope(AuthConstants.AccessAsUserScope)))
    .SetFallbackPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireAssertion(ctx => ctx.User.HasScope(AuthConstants.AccessAsUserScope))
        .Build());

var origins = builder.Configuration.GetSection(AuthConstants.CorsSection).Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy(AuthConstants.CorsPolicy, p => p
    .WithOrigins(origins)
    .WithHeaders("Authorization", "Content-Type")
    .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")));

builder.Services.AddDataAccess(builder.Configuration);
builder.Services.AddScoped<IGetCurrentUser, GetCurrentUserUseCase>();
builder.Services.AddScoped<ICreateProfessionalAccount, CreateProfessionalAccountUseCase>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "WebApi v1"));

    if (app.Configuration.GetValue<bool>("Seed:Enabled"))
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        await DevelopmentSeeder.SeedAsync(db, app.Configuration, CancellationToken.None);
    }
}

app.UseHttpsRedirection();
app.UseCors(AuthConstants.CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();


app.MapMeEndpoints();
app.MapControllers();
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        var result = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                error = app.Environment.IsProduction() ? null : entry.Value.Exception?.Message
            })
        };
        await context.Response.WriteAsJsonAsync(result);
    }
}).AllowAnonymous();
await app.RunAsync();
public partial class Program;
