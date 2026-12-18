using Magic.Application.Plugins.AnHuiJiShi;
using Magic.Application.Plugins.Dxjd;
using Microsoft.Extensions.DependencyInjection;

namespace Magic.Application;

public class Startup : AppStartup
{
    public void ConfigureServices(IServiceCollection services)
    {
        // 注册大象驾到HttpClient
        DxjdHttpClient.ConfigureHttpClient(services);
        AnHuiJiShiHttpClient.ConfigureHttpClient(services);
    }
}
