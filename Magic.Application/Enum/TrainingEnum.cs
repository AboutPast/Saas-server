using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Enum;

/// <summary>
/// 科目2倒车入库错误动作
/// </summary>
public enum Subject2_DCRH
{
    /// <summary>
    /// 中途停车-5
    /// </summary>
    [Description("中途停车-5")]
    中途停车 = 1,
    /// <summary>
    /// 压线-100
    /// </summary>
    [Description("压线-100")]
    压线 =2,
    /// <summary>
    /// 没有停入库内-100
    /// </summary>
    [Description("没有停入库内-100")]
    没有停入库内=3,
    /// <summary>
    /// 倒车入库限时210秒-100
    /// </summary>
    [Description("倒车入库限时210秒-100")]
    倒车入库限时210秒=4,
    /// <summary>
    /// 前轮未过控制线-100
    /// </summary>
    [Description("前轮未过控制线-100")]
    前轮未过控制线=5,
    /// <summary>
    /// 因操作不当造成发动机熄火一次-10
    /// </summary>
    [Description("因操作不当造成发动机熄火一次-10")]
    因操作不当造成发动机熄火一次=6,
    /// <summary>
    /// 挂错档-10
    /// </summary>
    [Description("挂错档-10")]
    挂错档=7
}
/// <summary>
/// 科目2侧方停车错误动作
/// </summary>
public enum Subject2_CFTC
{
    /// <summary>
    /// 中途停车-5
    /// </summary>
    [Description("中途停车-5")]
    中途停车=1,
    /// <summary>
    /// 压线-10
    /// </summary>
    [Description("压线-10")]
    压线=2,
    /// <summary>
    /// 没有停入库内-100
    /// </summary>
    [Description("没有停入库内-100")]
    没有停入库内=3,
    /// <summary>
    /// 超过侧方停车限时-100
    /// </summary>
    [Description("超过侧方停车限时-100")]
    超过侧方停车限时=4,
    /// <summary>
    /// 转向灯操作不当-10
    /// </summary>
    [Description("转向灯操作不当-10")]
    转向灯操作不当=5,
    /// <summary>
    /// 因操作不当造成发动机熄火一次-10
    /// </summary>
    [Description("因操作不当造成发动机熄火一次-10")]
    因操作不当造成发动机熄火一次=6,
    /// <summary>
    /// 挂错档-10
    /// </summary>
    [Description("挂错档-10")]
    挂错档=7
}
/// <summary>
/// 科目2直角转弯错误动作
/// </summary>
public enum Subject_ZJZW
{
    /// <summary>
    /// 中途停车-5
    /// </summary>
    [Description("中途停车-5")]
    中途停车=1,
    /// <summary>
    /// 压线-100
    /// </summary>
    [Description("压线-100")]
    压线=2,
    /// <summary>
    /// 转向灯操作不当-10
    /// </summary>
    [Description("转向灯操作不当-10")]
    转向灯操作不当=3,
    /// <summary>
    /// 因操作不当造成发动机熄火一次-10
    /// </summary>
    [Description("因操作不当造成发动机熄火一次-10")]
    因操作不当造成发动机熄火一次=4,
    /// <summary>
    /// 挂错档-10
    /// </summary>
    [Description("挂错档-10")]
    挂错档=5     
}
/// <summary>
/// 科目2曲线行驶错误动作
/// </summary>
public enum Subject2_QXXS
{
    /// <summary>
    /// 中途停车-100
    /// </summary>
    [Description("中途停车-100")]
    中途停车=1,
    /// <summary>
    /// 压线-100
    /// </summary>
    [Description("压线-100")]
    压线=2,
    /// <summary>
    /// 因操作不当造成发动机熄火一次-100
    /// </summary>
    [Description("因操作不当造成发动机熄火一次-100")]
    因操作不当造成发动机熄火一次=3,
    /// <summary>
    /// 挂错档-10
    /// </summary>
    [Description("挂错档-10")]
    挂错档 = 4
}
/// <summary>
/// 科目2半坡起步
/// </summary>
public enum Subject_BPQB
{
    /// <summary>
    /// 压线-100
    /// </summary>
    [Description("压线-100")]
    压线=1,
    /// <summary>
    /// 停止后车身距离边缘线大于30CM小于50CM-10
    /// </summary>
    [Description("停止后车身距离边缘线大于30CM小于50CM-10")]
    停止后车身距离边缘线大于30CM小于50CM=2,
    /// <summary>
    /// 车辆停止后，汽车前保险杠未定于桩杆线上，若前后未超出50厘米-10
    /// </summary>
    [Description("车辆停止后，汽车前保险杠未定于桩杆线上，若前后未超出50厘米-10")]
    车辆停止后汽车前保险杠未定于桩杆线上若前后未超出50厘米=3,
    /// <summary>
    /// 车辆停止后，汽车前保险杠未定于桩杆线上，若前后超出50厘米-100 
    /// </summary>
    [Description("车辆停止后，汽车前保险杠未定于桩杆线上，若前后超出50厘米-100 ")]
    车辆停止后汽车前保险杠未定于桩杆线上若前后超出50厘米 = 4,
    /// <summary>
    /// 车辆半坡起步时,后溜小于30CM-10
    /// </summary>
    [Description("车辆半坡起步时,后溜小于30CM-10")]
    车辆半坡起步时,后溜小于30CM=5,
    /// <summary>
    /// 因操作不当造成发动机熄火一次-100
    /// </summary>
    [Description("因操作不当造成发动机熄火一次-100")]
    因操作不当造成发动机熄火一次=6,
    /// <summary>
    /// 挂错档-10
    /// </summary>
    [Description("挂错档-10")]
    挂错档=7
}

