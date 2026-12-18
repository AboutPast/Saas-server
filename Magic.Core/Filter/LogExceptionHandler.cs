using Furion;
using Furion.DependencyInjection;
using Furion.FriendlyException;
using Furion.Logging.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Magic.Core;

/// <summary>
/// 全局异常处理
/// </summary>
public class LogExceptionHandler : IGlobalExceptionHandler, ISingleton
{
    private readonly ILogger<LogExceptionHandler> _logger;

    public LogExceptionHandler(ILogger<LogExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async Task OnExceptionAsync(ExceptionContext context)
    {
        var url = context.HttpContext.Request.QueryString;
        var loginUser = UserManager.GetLoginUser();
        _logger.LogError( context.Exception, "账号:{0} 名称:{1} 租户:{2} IP:{3} query:{4}", loginUser.Account, loginUser.Name, loginUser.TenantName, context.HttpContext.GetRemoteIpAddressToIPv4(), url);
    }
}