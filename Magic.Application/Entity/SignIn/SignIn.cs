using System.ComponentModel;
using MiniExcelLibs.Attributes;
using Newtonsoft.Json;
using static Magic.Core.Extensions;

namespace Magic.Application.Entity.SignIn;
/// <summary>
/// 签到记录
/// </summary>
[SugarTable("signinrecord")]
[Description("考试记录")]
public class SignIn  : DEntityDataTenant<long>
{
    [ExcelIgnore]
    public long StudentId {  get; set; }
    [JsonConverter(typeof(DateOnlyConverter))]
    [ExcelColumnName("签到时间")]
    public DateTime SignInTime { get; set; }
    [ExcelIgnore]
    public int Type {  get; set; }  
}
