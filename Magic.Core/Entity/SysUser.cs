using Magic.Core.Attributes;
using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace Magic.Core.Entity;

/// <summary>
/// 用户表
/// </summary>
[SugarTable("sys_user")]
[Description("用户表")]
[SugarIndex("IX_Account", nameof(Account), OrderByType.Asc)]
[SugarIndex("IX_Name", nameof(Name), OrderByType.Asc)]
public class SysUser : DEntityBase<long>
{
    /// <summary>
    /// 账号/手机
    /// </summary>
    [Required, MaxLength(20)]
    [PhoneNumber(ErrorMessage = ("请输入正确的手机号码"))]
    [ExcelColumnName("账号/手机")]
    [SugarColumn(Length = 20)]
    public string Account { get; set; }

    /// <summary>
    /// 密码（默认MD5加密）
    /// </summary>
    [Required, MaxLength(50)]
    [ExcelIgnore]
    [SugarColumn(Length = 50)]
    public string Password { get; set; }

    /// <summary>
    /// 昵称
    /// </summary>
    [MaxLength(20)]
    [ExcelColumnName("昵称")]
    [ExcelIgnore]
    [SugarColumn(Length = 20, IsNullable = true)]
    public string NickName { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    [Required, MaxLength(20)]
    [ExcelColumnName("姓名")]
    [SugarColumn(Length = 20, IsNullable = true)]
    public string Name { get; set; }

    /// <summary>
    /// 头像
    /// </summary>
    [ExcelIgnore]
    [SugarColumn(Length = 500, IsNullable = true)]
    public string Avatar { get; set; }

    /// <summary>
    /// 出生日期
    /// </summary>
    [ExcelColumnName("出生日期")]
    public DateTime Birthday { get; set; }

    /// <summary>
    /// 性别-男_1、女_2
    /// </summary>
    [ExcelColumnName("性别")]
    [SugarColumn(Length = 10, IsNullable = true)]
    public string Sex { get; set; }

    /// <summary>
    /// 邮箱
    /// </summary>
    [MaxLength(20)]
    [ExcelColumnName("邮箱")]
    [SugarColumn(Length = 20, IsNullable = true)]
    public string Email { get; set; }

    /// <summary>
    /// 手机
    /// </summary>
    [Required, MaxLength(20)]
    [PhoneNumber(ErrorMessage = ("请输入正确的手机号码"))]
    [ExcelIgnore]
    [SugarColumn(Length = 20)]
    public string Phone { get; set; }

    /// <summary>
    /// 电话
    /// </summary>
    [MaxLength(20)]
    [ExcelIgnore]
    [SugarColumn(Length = 20, IsNullable = true)]
    public string Tel { get; set; }

    /// <summary>
    /// 最后登录IP
    /// </summary>
    [MaxLength(20)]
    [ExcelIgnore]
    [SugarColumn(Length = 20, IsNullable = true)]
    public string LastLoginIp { get; set; }

    /// <summary>
    /// 最后登录时间
    /// </summary>
    [ExcelIgnore]
    public DateTime LastLoginTime { get; set; }

    /// <summary>
    /// 管理员类型-超级管理员_1、非管理员_2
    /// </summary>
    [ExcelIgnore]
    public AdminType AdminType { get; set; }

    /// <summary>
    /// 状态-正常_0、停用_1、删除_2
    /// </summary>
    [ExcelColumnName("状态-正常_0、停用_1、删除_2")]
    [ExcelIgnore]
    public CommonStatus Status { get; set; } = CommonStatus.ENABLE;

    /// <summary>
    /// 是否教练
    /// </summary>
    [ExcelIgnore]
    public bool IsCoach { get; set; }

    [ExcelColumnName("是否教练")]
    [SugarColumn(IsIgnore = true)]
    public string IsCoachDescript { get; set; }

    /// <summary>
    /// 身份证号
    /// </summary>
    [ExcelColumnName("身份证号")]
    [SugarColumn(Length = 50, IsNullable = true)]
    public string CardId { get; set; }

    /// <summary>
    /// 教练教学车型
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    [Navigate(NavigateType.OneToMany, nameof(SysUserExamType.UserId))]
    [ExcelIgnore]
    public List<SysUserExamType> SysUserExamTypes { get; set; }

    /// <summary>
    /// 教练教学科目
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    [Navigate(NavigateType.OneToMany, nameof(SysUserTeachCourse.UserId))]
    [ExcelIgnore]
    public List<SysUserTeachCourse> SysUserTeachCourses { get; set; }

    /// <summary>
    /// 教练教学车型
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    [ExcelColumnName("教练教学车型")]
    public virtual string ExamTypes { get; set; }

    /// <summary>
    /// 教练教学科目
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    [ExcelColumnName("教练教学科目")]
    public virtual string TeachCourses { get; set; }

    /// <summary>
    /// 职位
    /// </summary>
    [ExcelColumnName("职位")]
    [SugarColumn(Length = 50, IsNullable = true)]
    public string Position { get; set; }

    /// <summary>
    /// 工号
    /// </summary>
    [ExcelColumnName("工号")]
    [SugarColumn(Length = 30, IsNullable = true)]
    public string JobNum { get; set; }

    /// <summary>
    /// 机构Id
    /// </summary>
    [ExcelIgnore]
    [SugarColumn(IsNullable = true)]
    public long? OrgId { get; set; }
    /// <summary>
    /// 机构名称
    /// </summary>
    [ExcelColumnName("机构名称")]
    [SugarColumn(Length = 50, IsNullable = true)]
    public string OrgName { get; set; }
}

/// <summary>
/// 所有租户的用户表
/// </summary>
[SugarTable("sys_all_user")]
[Description("所有租户的用户表")]
public class SysAllUser : PrimaryKeyEntity<long>
{
    /// <summary>
    /// 账号/手机
    /// </summary>
    [SugarColumn(Length = 20)]
    public string Account { get; set; }

    /// <summary>
    /// 密码（默认MD5加密）
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Password { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    [SugarColumn(Length = 20)]
    public string Name { get; set; }

    /// <summary>
    /// 管理员类型-超级管理员_1、非管理员_2
    /// </summary>
    public AdminType AdminType { get; set; }

    /// <summary>
    /// 状态-正常_0、停用_1、删除_2
    /// </summary>
    public CommonStatus Status { get; set; } = CommonStatus.ENABLE;

    /// <summary>
    /// 租户id
    /// </summary>
    /// <example>superAdmin</example>
    public long TenantId { get; set; }

    /// <summary>
    /// 机构Id
    /// </summary>
    [SugarColumn(IsNullable = true)]
    public long? OrgId { get; set; }
}