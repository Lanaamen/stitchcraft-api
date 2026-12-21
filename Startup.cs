using Scalar.AspNetCore;
using Serilog;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Stitchcraft.Api.Data;
using Stitchcraft.Api.Entities;
using Stitchcraft.Api.Settings;
using Stitchcraft.Api.Services;
using Stitchcraft.Api.Repositories;

namespace Stitchcraft.Api;

public static class Startup
{
    // ---------- CORS ----------
    // The names of the two CORS policies, so I don't misspell them below
    private const string FrontendPolicy = "Frontend";
    private const string FrontendDevPolicy = "FrontendDev";

    // The only methods and headers my frontend actually uses
    private static readonly string[] AllowedMethods = ["GET", "POST", "PUT", "PATCH", "DELETE"];
    private static readonly string[] AllowedHeaders = ["Content-Type", "Authorization"];

    // Registers services needed in the app, such as Serilog and controllers
    public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // Connects the ILogger in the controllers to serilog
        services.AddSerilog();

        // Connects to the PostgreSQL database on Neon, the connection string is in user secrets
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        // Creates an OpenAPI description of all endpoints
        services.AddOpenApi();

        // Registers the controllers as well
        // Enums are sent and received as text (e.g. "Crochet") instead of numbers
        services.AddControllers()
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        // Two CORS policies: the live site only lets Vercel in,
        // and localhost is only allowed when I run the API on my own computer
        services.AddCors(options =>
        {
            options.AddPolicy(FrontendPolicy, policy =>
            {
                policy.WithOrigins("https://stitchcraft-web.vercel.app")
                      .WithMethods(AllowedMethods)
                      .WithHeaders(AllowedHeaders);
            });

            options.AddPolicy(FrontendDevPolicy, policy =>
            {
                policy.WithOrigins("http://localhost:3000")
                      .WithMethods(AllowedMethods)
                      .WithHeaders(AllowedHeaders);
            });
        });

        // Sets up Identity for users, saved in db through dbcontext
        services.AddIdentityCore<User>(options =>
        {
            // Two accounts can't use the same email
            options.User.RequireUniqueEmail = true;
            // Password requirements
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 6;
        })
        .AddEntityFrameworkStores<AppDbContext>();

        // Reads the JWT settings from appsettings.json and user secrets
        var jwtSection = configuration.GetSection("Jwt");
        services.Configure<JwtSettings>(jwtSection);
        var jwtSettings = jwtSection.Get<JwtSettings>()!;

        // Checks the JWT that the frontend sends with each request
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Keeps the claim names as they are, e.g. "sub" and "email"
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.Key)),
                    // The token expires exactly on time
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = "name"
                };
            });

        // Lets controllers use [Authorize]
        services.AddAuthorization();
        // Creates JWT tokens when users log in or register
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPatternRepository, PatternRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
    }

    // Configures the HTTP request pipeline
    public static void Configure(WebApplication app)
    {
        // API documentation, only when running locally
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        // Picks the right CORS policy: localhost on my computer, Vercel on Render
        app.UseCors(app.Environment.IsDevelopment() ? FrontendDevPolicy : FrontendPolicy);
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
    }
}
