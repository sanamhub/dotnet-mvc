using App.Configurations;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

try
{
    Log.Information("Starting the web host");

    var builder = WebApplication.CreateBuilder(args);
    builder.AddServicesToContainer();

    var app = builder.Build();
    app.ConfigureHttpRequestPipeline();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException) // thrown on purpose by the EF tools
{
    Log.Fatal(ex, "Host terminated unexpectedly");
    return 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}

return 0;
