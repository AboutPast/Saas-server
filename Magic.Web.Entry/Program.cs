using Serilog;
using Serilog.Events;

try
{
    Serve.Run(RunOptions.Default.ConfigureBuilder(builder =>
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
            .MinimumLevel.Override("Hangfire", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("App", builder.Environment.IsProduction() ? "模拟器后台" : "test模拟器后台")
            .WriteTo.Console()
            .WriteTo.Seq("http://localhost:5341")  // Seq 服务器地址，请根据实际情况修改
            .CreateLogger();

        builder.Host.UseSerilog();  // 使用 Serilog
    }));
}
finally
{
    Log.CloseAndFlush();
}