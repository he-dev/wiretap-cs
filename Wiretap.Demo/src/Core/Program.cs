using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;
using Wiretap.Demo.Core;
using Wiretap.Extensions.Serilog.Core;

var builder = WebApplication.CreateBuilder(args);

builder
    .Configuration
    .AddJsonFile("appsettings.Serilog.json", optional: true, reloadOnChange: true)
    .AddCommandLine(args);

builder
    .Logging
    .ClearProviders();

builder
    .Services
    // ReadFrom.Services discovers the same sink that Demo subscribes to.
    .AddSingleton<ObservableSink>()
    .AddSingleton<ILogEventSink>(services => services.GetRequiredService<ObservableSink>())
    .AddScoped<Demo>()
    .AddSerilog((services, configuration) =>
        configuration
            .ReadFrom.Services(services)
            .ReadFrom.Configuration(builder.Configuration)
    );

await using var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var demo = scope.ServiceProvider.GetRequiredService<Demo>();

    demo.ShowsActivityScopes();
    await demo.ShowsAsyncActivities();
    demo.ShowsActivityEvents();
    demo.ShowsCustomProperties();
    demo.ShowsLogEventBuffer();
    demo.ShowsActivityIntel();
}

//app.MapGet("/", () => "Hello Wiretap!");

//app.Run();
