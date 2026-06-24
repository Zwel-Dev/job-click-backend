using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using JobClick.Api.Middleware;
using JobClick.Application.Common;
using JobClick.Domain.Models;
using JobClick.Infrastructure;
using JobClick.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Don't advertise the server technology.
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

// ---- Services ---------------------------------------------------------------
builder.Services.AddHealthChecks();
builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        // camelCase JSON; enums serialize to the frontend's SCREAMING_SNAKE_CASE.
        o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper));
    });
builder.Services.AddEndpointsApiExplorer();

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddSwaggerGen(option =>
{
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your token.",
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// Clean Architecture wiring.
builder.Services.AddInfrastructure(
    builder.Configuration,
    builder.Configuration.GetConnectionString("constring"));
builder.Services.AddApplication();

// Strongly-typed options.
builder.Services.Configure<AppSetting>(builder.Configuration.GetSection("AppSetting"));
builder.Services.Configure<JwtAuth>(builder.Configuration.GetSection("JwtAuth"));

// ---- Auth (JWT access + rotated refresh tokens) -----------------------------
var jwtKey = builder.Configuration["JwtAuth:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.StartsWith("REPLACE"))
{
    // Dev fallback so the app boots before secrets are wired. Replace in prod.
    jwtKey = "dev-only-insecure-signing-key-change-me-please-32+chars";
}
var jwtIssuer = string.IsNullOrWhiteSpace(builder.Configuration["JwtAuth:Issuer"])
    ? "jobclick"
    : builder.Configuration["JwtAuth:Issuer"]!;

// Make the JwtTokenService sign with exactly the key/issuer the validator trusts.
builder.Services.PostConfigure<JwtAuth>(o =>
{
    o.Key = jwtKey;
    o.Issuer = jwtIssuer;
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtIssuer,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromSeconds(30),
        };

        // Allow the token via HTTP-only cookie or Authorization header.
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.TryGetValue("authToken", out var cookieToken))
                {
                    context.Token = cookieToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddHttpContextAccessor();

// CORS for the Angular admin/site (origins go to config later).
const string CorsPolicy = "CorsPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
        policy.WithOrigins(
                "http://localhost:4200", "http://127.0.0.1:4200",
                "http://localhost:5100", "http://127.0.0.1:5100")
            .AllowCredentials()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

// ---- Migrate + seed on startup ----------------------------------------------
// Applies pending EF migrations and seeds reference data. Wrapped so the app
// still boots (e.g. for Swagger) when the database is unreachable in dev.
using (var scope = app.Services.CreateScope())
{
    var sp = scope.ServiceProvider;
    var startupLogger = sp.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = sp.GetRequiredService<AppDbContext>();
        if (app.Configuration.GetValue("Database:AutoMigrate", false))
            db.Database.Migrate();
        await sp.GetRequiredService<DbSeeder>().SeedAsync();
    }
    catch (Exception ex)
    {
        startupLogger.LogWarning(ex, "Database migrate/seed skipped (is MySQL running and configured?).");
    }
}

// ---- Pipeline ---------------------------------------------------------------
// Catch-all error translation must wrap the whole pipeline.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment() ||
    app.Environment.EnvironmentName.Equals("QA", StringComparison.OrdinalIgnoreCase))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseForwardedHeaders();
app.UseHttpsRedirection();
app.UseRouting();

// Minimal security headers.
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers.Remove("Server");
    headers["X-Frame-Options"] = "DENY";
    headers["X-Content-Type-Options"] = "nosniff";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});

app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
