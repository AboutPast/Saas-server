using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Plugins.Dxjd.Dto;

/// <summary>
/// 商户列表响应
/// </summary>
public class MarketStoreListOutput
{
    /// <summary>
    /// 商户列表
    /// </summary>
    public List<MarketStoreOutput> List { get; set; }

    /// <summary>
    /// 总数
    /// </summary>
    public int Total { get; set; }
}

/// <summary>
/// 商户信息
/// </summary>
public class MarketStoreOutput
{
    /// <summary>
    /// 数据编号
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 编码路径
    /// </summary>
    public long Path { get; set; }

    /// <summary>
    /// 门店名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 归属区域负责人
    /// </summary>
    public string AreaPrincipal { get; set; }

    /// <summary>
    /// 开启状态（1:是, 2:否）
    /// </summary>
    public int Enable { get; set; }

    /// <summary>
    /// 类型（1:个人, 2:企业）
    /// </summary>
    public int Type { get; set; }

    /// <summary>
    /// 关联账户（开通收款账户，会生成账户信息）
    /// </summary>
    public string LinkAccount { get; set; }

    /// <summary>
    /// 法人名称
    /// </summary>
    public string ReprName { get; set; }

    /// <summary>
    /// 法人证件类型
    /// </summary>
    public string ReprGlobalType { get; set; }

    /// <summary>
    /// 证件号码
    /// </summary>
    public string ReprGlobalId { get; set; }

    /// <summary>
    /// 公司证件号码
    /// </summary>
    public string CompanyGlobalId { get; set; }

    /// <summary>
    /// 公司名称
    /// </summary>
    public string CompanyName { get; set; }

    /// <summary>
    /// 社会统一代码
    /// </summary>
    public string SocialCode { get; set; }

    /// <summary>
    /// 注册地址
    /// </summary>
    public string RegisteAddress { get; set; }

    /// <summary>
    /// 注册日期
    /// </summary>
    public string RegisteDate { get; set; }

    /// <summary>
    /// 有效期日期
    /// </summary>
    public string ExpiryDate { get; set; }

    /// <summary>
    /// 联系人姓名
    /// </summary>
    public string Contact { get; set; }

    /// <summary>
    /// 联系人电话
    /// </summary>
    public string ContactPhone { get; set; }

    /// <summary>
    /// 联系人地址
    /// </summary>
    public string ContactAddress { get; set; }

    /// <summary>
    /// 联系人邮箱
    /// </summary>
    public string ContactMail { get; set; }

    /// <summary>
    /// 审批状态（1:待审批, 2:审批通过, 3:审批驳回）
    /// </summary>
    public int? AuditState { get; set; }

    /// <summary>
    /// 审批人
    /// </summary>
    public string AuditPerson { get; set; }

    /// <summary>
    /// 审批时间
    /// </summary>
    public long? AuditTime { get; set; }

    /// <summary>
    /// 审核原因
    /// </summary>
    public string AuditReason { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public long CreateTime { get; set; }

    /// <summary>
    /// 修改时间
    /// </summary>
    public long UpdateTime { get; set; }
}


/// <summary>
/// 获取商户信息输入
/// </summary>
public class GetMarketStoreInput
{
    /// <summary>
    /// 页码
    /// </summary>
    public int index { get; set; } = 1;

    /// <summary>
    /// 页数据量（1~30）
    /// </summary>
    public int count { get; set; } = 10;

    /// <summary>
    /// 筛选条件
    /// </summary>
    public MarketStoreQueryFilter queries { get; set; }
}

/// <summary>
/// 商户查询筛选条件
/// </summary>
public class MarketStoreQueryFilter
{
    /// <summary>
    /// 商户名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 类型（1:个人, 2:企业）
    /// </summary>
    public int? Type { get; set; }

    /// <summary>
    /// 审批状态（1:待审批, 2:审批通过, 3:审批驳回）
    /// </summary>
    public int? AuditState { get; set; }

    /// <summary>
    /// 审核人
    /// </summary>
    public string AuditPerson { get; set; }

    /// <summary>
    /// 审核时间操作符
    /// </summary>
    public int? AuditTimeOpr { get; set; }

    /// <summary>
    /// 审核时间1
    /// </summary>
    public long? AuditTime1 { get; set; }

    /// <summary>
    /// 审核时间2
    /// </summary>
    public long? AuditTime2 { get; set; }

    /// <summary>
    /// 创建时间操作符
    /// </summary>
    public int? CreateTimeOpr { get; set; }

    /// <summary>
    /// 创建时间1
    /// </summary>
    public long? CreateTime1 { get; set; }

    /// <summary>
    /// 创建时间2
    /// </summary>
    public long? CreateTime2 { get; set; }
}

/// <summary>
/// 添加商户输入
/// </summary>
public class AddMarketStoreInput
{
    /// <summary>
    /// 区域负责人ID，固定：AP260407001
    /// </summary>
    public string AreaPrincipal { get; set; } = "AP260407001";

    /// <summary>
    /// 商户名称
    /// </summary>
    [Required]
    public string Name { get; set; }

    /// <summary>
    /// 类型（1:个人 3:企业）
    /// </summary>
    public int Type { get; set; }

    /// <summary>
    /// 法人名称（企业类型需填写法人相关信息；个人类型需填写哪张银行卡绑定的持卡人对应信息）
    /// </summary>
    public string ReprName { get; set; }

    /// <summary>
    /// 法人证件类型（企业类型需填写法人相关信息；个人类型需填写哪张银行卡绑定的持卡人对应信息）
    /// 法人证件类型（1:身份证, 2:护照, 3:军官证, 4:回乡证, 5:台胞证, 6:警官证, 7:士兵证, 99:其它证件）
    /// </summary>
    public string ReprGlobalType { get; set; }

    /// <summary>
    /// 证件号码（企业类型需填写法人相关信息；个人类型需填写哪张银行卡绑定的持卡人对应信息）
    /// </summary>
    public string ReprGlobalId { get; set; }

    /// <summary>
    /// 公司证件号码（一般为社会统一信用代码，个人类型不必填，企业必填）
    /// </summary>
    public string CompanyGlobalId { get; set; }

    /// <summary>
    /// 公司名称（企业名称中有使用[]括号的，需要使用中文括号；个人类型不必填，企业必填）
    /// </summary>
    public string CompanyName { get; set; }

    /// <summary>
    /// 注册地址（个人类型不必填，企业必填）
    /// </summary>
    public string RegisteAddress { get; set; }

    /// <summary>
    /// 注册日期（格式：yyyy-MM-dd，个人类型不必填，企业必填）
    /// </summary>
    public string RegisteDate { get; set; }

    /// <summary>
    /// 有效期日期（格式：yyyy-MM-dd，无限期：9999-12-31，个人类型不必填，企业必填）
    /// </summary>
    public string ExpiryDate { get; set; }

    /// <summary>
    /// 联系人姓名（企业类型可为其他联系人）
    /// </summary>
    public string Contact { get; set; }

    /// <summary>
    /// 联系人电话（企业类型可为其他联系电话）
    /// </summary>
    public string ContactPhone { get; set; }

    /// <summary>
    /// 联系人地址
    /// </summary>
    public string ContactAddress { get; set; }

    /// <summary>
    /// 联系人邮箱
    /// </summary>
    public string ContactMail { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }
}

/// <summary>
/// 添加商户输出
/// </summary>
public class MarketStoreOutPut
{
    public string Id { get; set; }
}

/// <summary>
/// 修改商户输入
/// </summary>
public class UpdateMarketStoreInput
{
    /// <summary>
    /// 商户ID
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 区域负责人id（固定：AP28040700）
    /// </summary>
    public string AreaPrincipal { get; set; } = "AP28040700";

    /// <summary>
    /// 商户名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 类型（1:个人, 2:企业）
    /// </summary>
    public int Type { get; set; }

    /// <summary>
    /// 法人名称
    /// </summary>
    public string ReprName { get; set; }

    /// <summary>
    /// 法人证件
    /// </summary>
    public string ReprGlobalType { get; set; }

    /// <summary>
    /// 证件号码
    /// </summary>
    public string ReprGlobalId { get; set; }

    /// <summary>
    /// 公司证件号码
    /// </summary>
    public string CompanyGlobalId { get; set; }

    /// <summary>
    /// 公司名称
    /// </summary>
    public string CompanyName { get; set; }

    /// <summary>
    /// 注册地址
    /// </summary>
    public string RegisteAddress { get; set; }

    /// <summary>
    /// 注册日期（格式：yyyy-MM-dd）
    /// </summary>
    public string RegisteDate { get; set; }

    /// <summary>
    /// 有效期日期（格式：yyyy-MM-dd）
    /// </summary>
    public string ExpiryDate { get; set; }

    /// <summary>
    /// 联系人姓名
    /// </summary>
    public string Contact { get; set; }

    /// <summary>
    /// 联系人电话
    /// </summary>
    public string ContactPhone { get; set; }

    /// <summary>
    /// 联系人地址
    /// </summary>
    public string ContactAddress { get; set; }

    /// <summary>
    /// 联系人邮箱
    /// </summary>
    public string ContactMail { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }
}

///// <summary>
///// 删除商户输入
///// </summary>
//public class DeleteMerchantInput
//{
//    /// <summary>
//    /// 商户ID
//    /// </summary>
//    public string id { get; set; }
//}

/// <summary>
/// 审核商户输入
/// </summary>
public class AuditMarketStoreInput
{
    /// <summary>
    /// 商户ID
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 审核状态（2:审批通过, 3:审批驳回）
    /// </summary>
    public int AuditState { get; set; }

    /// <summary>
    /// 审批人
    /// </summary>
    public string AuditPerson { get; set; }

    /// <summary>
    /// 审批时间 毫秒级时间戳
    /// </summary>
    public long AuditTime { get; set; }

    /// <summary>
    /// 审核原因（驳回时必填）
    /// </summary>
    public string AuditReason { get; set; }
}