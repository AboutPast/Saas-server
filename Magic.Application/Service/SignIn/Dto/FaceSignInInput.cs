using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.SignIn.Dto;

public class FaceSignInInput
{
    public string Img {  get; set; }
}

public class SingInInput
{
    public long StudentId { get; set; }
    public int Type { get; set; }
}

public class SignInRecordInput : PageInputBase
{
    /// <summary>
    /// 报名日期查询范围
    /// </summary>
    public DateTime[] SignInTime { get; set; }

    public int Type {  set; get; }  
}
