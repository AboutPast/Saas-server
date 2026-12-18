using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using MiniExcelLibs.Attributes;

namespace Magic.Application.Service.SignIn.Dto;
public class FaceSignInOutput
{
    public long Id { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("registrationDate")]
    public string RegistrationDate { get; set; }

    [JsonPropertyName("subject2Base")]
    public string Subject2Base { get; set; }

    [JsonPropertyName("carType")]
    public string CarType { get; set; }

    [JsonPropertyName("subject2ExamStatus")]
    public string Subject2ExamStatus { get; set; }

    [JsonPropertyName("subject1Pass")]
    public string Subject1Pass { get; set; }

    [JsonPropertyName("subject2PracticeTimes")]
    public int Subject2PracticeTimes { get; set; }

    [JsonPropertyName("lastPracticeDate")]
    public string LastPracticeDate { get; set; }
}
public class SignInRecordExport: Entity.SignIn.SignIn
{
    /// <summary>
    /// 姓名
    /// </summary>
    [ExcelColumnName("姓名")]
    public string Name { get; set; }
    [ExcelColumnName("身份证号")]
    public string CardId { get; set; } 
}

public class SignInRecordOutput : Entity.SignIn.SignIn
{
    /// <summary>
    /// 姓名
    /// </summary>
    [ExcelColumnName("姓名")]
    public string Name { get; set; }
    [ExcelColumnName("身份证号")]
    public string CardId { get; set; }
    [ExcelColumnName("手机号码")]
    public string Phone { get; set; }
    [ExcelColumnName("门店")]
    public string Org { get; set; }
    [ExcelColumnName("签到类型")]
    public string TypeText { get; set; }
}