using Hangfire.Dashboard;
using System;
using System.Threading.Tasks;

namespace Magic.Web.Core.Handlers;

public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        return true;
    }
}