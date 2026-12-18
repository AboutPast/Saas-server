
using System.ComponentModel;

namespace Magic.Application;
/// <summary>
/// 考试科目
/// </summary>
public enum Subject
{
    [Description("科目一")]
    科目一 = 1,
    [Description("科目二")]
    科目二 = 2,
    [Description("科目三")]
    科目三 = 3,
    [Description("科目四")]
    科目四 = 4
}

