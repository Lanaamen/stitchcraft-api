using Scalar.AspNetCore;
using Serilog;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Stitchcraft.Api.Data;

namespace Stitchcraft.Api;

// Static class that handles the configuration of services and the HTTP request pipeline for the application.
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
        services.AddCors(options =>
        {
            options.AddPolicy("Frontend", builder =>
            {
                builder.WithOrigins("http://localhost:3000")
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            });
        });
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
        app.UseCors("Frontend");

        // Tells it to use the controllers
        app.MapControllers();
    }
}