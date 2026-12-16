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

        // Allows the Next.js frontend to call the API from the browser,
        // both locally and on Vercel
        services.AddCors(options =>
        {
            options.AddPolicy("Frontend", policy =>
            {
                policy.WithOrigins(
                          "http://localhost:3000",
                          "https://stitchcraft-web.vercel.app")
                      .AllowAnyMethod()
                      .AllowAnyHeader();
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

        // Uses the CORS policy
        app.UseCors("Frontend");
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
    }
}