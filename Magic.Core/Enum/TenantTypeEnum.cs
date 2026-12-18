using System.ComponentModel;

namespace Magic.Core;

public enum TenantTypeEnum
{
    [Description("驾校")]
    School = 1,

    [Description("测试")]
    Test = 2,

    [Description("代理")]
    Agent = 3,

    [Description("内部租户")]
    Internal = 4,
}
