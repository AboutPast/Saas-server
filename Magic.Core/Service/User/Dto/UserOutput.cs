using Magic.Core.Attributes;
using Magic.Core.Entity;
using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Magic.Core.Service;

/// <summary>
/// 用户参数
/// </summary>
public class UserOutput
{
    /// <summary>
    /// Id
    /// </summary>
    public virtual string Id { get; set; }

    /// <summary>
    /// 账号
    /// </summary>
    public virtual string Account { get; set; }

    /// <summary>
    /// 昵称
    /// </summary>
    public virtual string NickName { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public virtual string Name { get; set; }

    /// <summary>
    /// 头像
    /// </summary>
    public virtual string Avatar { get; set; }

    /// <summary>
    /// 生日
    /// </summary>
    public virtual DateTime Birthday { get; set; }

    /// <summary>
    /// 性别-男_1、女_2
    /// </summary>
    public virtual string Sex { get; set; }

    /// <summary>
    /// 邮箱
    /// </summary>
    public virtual string Email { get; set; }

    /// <summary>
    /// 手机
    /// </summary>
    public virtual string Phone { get; set; }

    /// <summary>
    /// 电话
    /// </summary>
    public virtual string Tel { get; set; }

    /// <summary>
    /// 状态-正常_0、停用_1、删除_2
    /// </summary>
    public virtual int Status { get; set; }

    ///// <summary>
    ///// 员工信息
    ///// </summary>
    //public EmpOutput SysEmpInfo { get; set; }

    /// <summary>
    /// 所属租户
    /// </summary>
    public long? TenantId { get; set; }

    public string TenantName { get; set; }
    /// <summary>
    /// 是否教练
    /// </summary>
    public bool IsCoach { get; set; }
    /// <summary>
    /// 身份证号
    /// </summary>
    public string CardId { get; set; }
    /// <summary>
    /// 教练教学车型
    /// </summary>
    public string[] ExamTypes { get; set; }
    /// <summary>
    /// 教练教学科目
    /// </summary>
    public string[] TeachCourses { get; set; }
    /// <summary>
    /// 职位
    /// </summary>
    public string Position { get; set; }
    /// <summary>
    /// 工号
    /// </summary>
    public string JobNum { get; set; }
    /// <summary>
    /// 机构Id
    /// </summary>
    public long OrgId { get; set; }
    /// <summary>
    /// 机构名称
    /// </summary>
    public string OrgName { get; set; }
}
public class UserExportOutput : SysUser
{
    [ExcelColumnName("教练教学科目")]
    public override string TeachCourses { get; set; }
    [ExcelColumnName("教练教学车型")]
    public override string ExamTypes { get; set; }
}
