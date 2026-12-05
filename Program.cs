using Stitchcraft.Api;
using Serilog;
using Serilog.Events;

// Serilog configuration before the application starts, to catch any startup errors
// Override Microsoft logging to warning, shows warning level and up, used to clean up log to show important warnings when they occur
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .WriteTo.Console()
    .CreateLogger();
try
{
    Log.Information("Starting API application");
    var builder = WebApplication.CreateBuilder(args);

    // Registers all services via the Startup class
    Startup.ConfigureServices(builder.Services, builder.Configuration);

    var app = builder.Build();

    // Configures the HTTP request pipeline via the Startup class
    Startup.Configure(app);

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    // Catching any unhandled errors that occur during startup or runtime and logging them to the console
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    // Ensures all pending logs are written out before application exits
    Log.CloseAndFlush();
}
