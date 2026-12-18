using System;

namespace Magic.Core;

/// <summary>
/// 允许学员登录后调用的接口
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class StudentApiAttribute : Attribute
{

}