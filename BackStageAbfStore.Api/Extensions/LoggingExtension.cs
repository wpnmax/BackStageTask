using Serilog;
using Serilog.Events;

namespace BackStageAbfStore.Api.Extensions;

public static class LoggingExtension
{
    public static async Task SetupSerilogExtension(WebApplicationBuilder builder, string serviceName)
    {
        builder.Host.UseSerilog((context, loggerConfig) =>
        {
            var config = builder.Configuration.GetSection("SeqConfiguration");
            
            loggerConfig
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .WriteTo
                .Seq(serverUrl: config["ServerUrl"]!, apiKey: config["ApiKey"]!)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("ServiceName", serviceName)
                .Enrich.WithProperty("MachineName", Environment.MachineName)
                .Enrich.WithProperty("ThreadId", Environment.CurrentManagedThreadId);
        });
    }
}