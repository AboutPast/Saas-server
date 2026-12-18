using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Magic.Application;
public enum ExamState
{
    [Description("不合格")]
    不合格 =0,
    [Description("合格")]
    合格 =1,
    [Description("约考成功")]
    约考成功 =2,
    [Description("取消约考")]
    取消约考 =3,
    [Description("缺考")]
    缺考 =4
}
