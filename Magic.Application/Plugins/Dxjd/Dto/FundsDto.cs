using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Plugins.Dxjd.Dto;

/// <summary>
/// 创建收款账户输入
/// </summary>
public class CreateCollectionAccountInput
{
    /// <summary>
    /// 商户ID
    /// </summary>
    public string MarketStore { get; set; }

    /// <summary>
    /// 账户类型（1:个人, 2:企业）
    /// </summary>
    public int Type { get; set; }
}

/// <summary>
/// 创建收款账户输出
/// </summary>
public class CreateCollectionAccountOutput
{
    /// <summary>
    /// 账户ID
    /// </summary>
    public string Id { get; set; }
}

/// <summary>
/// 查询账户余额输入
/// </summary>
public class QueryAccountBalanceInput
{
    /// <summary>
    /// 关联账户（商户LinkAccount字段）
    /// </summary>
    public string Id { get; set; }
}

/// <summary>
/// 查询账户余额输出
/// </summary>
public class QueryAccountBalanceOutput
{
    /// <summary>
    /// 关联账户
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 可用余额（单位：分）
    /// </summary>
    public long AvailableBalance { get; set; }

    /// <summary>
    /// 可提现余额（单位：分）
    /// </summary>
    public long WithdrawableBalance { get; set; }
}

/// <summary>
/// 个人实名认证输入
/// </summary>
public class SetRealNameInput
{
    /// <summary>
    /// 关联账户（商户LinkAccount字段）
    /// </summary>
    public string Id { get; set; }
}

/// <summary>
/// 手机号认证输入
/// </summary>
public class SetPhoneAuthInput
{
    /// <summary>
    /// 关联账户（商户LinkAccount字段）
    /// </summary>
    public string Account { get; set; }

    /// <summary>
    /// 手机号
    /// </summary>
    public string Phone { get; set; }
}

/// <summary>
/// 手机验证码确认输入
/// </summary>
public class SetPhoneSubmitInput
{
    /// <summary>
    /// 关联账户（商户LinkAccount字段）
    /// </summary>
    public string Account { get; set; }

    /// <summary>
    /// 手机号
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// 短信验证码
    /// </summary>
    public string VerificationCode { get; set; }
}

/// <summary>
/// 电子合同签约输入
/// </summary>
public class SignContractInput
{
    /// <summary>
    /// 关联账户（商户LinkAccount字段）
    /// </summary>
    public string Account { get; set; }

    /// <summary>
    /// 前端跳转页面
    /// </summary>
    public string JumpUrl { get; set; }
}

/// <summary>
/// 电子合同签约输出
/// </summary>
public class SignContractOutput
{
    /// <summary>
    /// 签约页面地址
    /// </summary>
    public string SignUrl { get; set; }
}

/// <summary>
/// 电子合同签约成功确认输入
/// </summary>
public class SignSubmitInput
{
    /// <summary>
    /// 关联账户（商户LinkAccount字段）
    /// </summary>
    public string Id { get; set; }
}

/// <summary>
/// 企业信息认证输入
/// </summary>
public class SetCompanyAuthInput
{
    /// <summary>
    /// 关联账户（商户LinkAccount字段）
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 企业名称
    /// </summary>
    public string CompanyName { get; set; }

    /// <summary>
    /// 企业地址
    /// </summary>
    public string CompanyAddress { get; set; }

    /// <summary>
    /// 统一社会信用/营业执照到期时间（yyyy-MM-dd，无限期：9999-12-31）
    /// </summary>
    public string ExpLicense { get; set; }

    /// <summary>
    /// 法人姓名
    /// </summary>
    public string LegalName { get; set; }

    /// <summary>
    /// 法人证件类型（1:身份证, 2:护照, 3:军官证, 4:回乡证, 5:台胞证, 6:警官证, 7:士兵证, 99:其它证件）
    /// </summary>
    public long IdentityType { get; set; }

    /// <summary>
    /// 法人证件号码
    /// </summary>
    public string LegalIds { get; set; }

    /// <summary>
    /// 法人手机号码
    /// </summary>
    public string LegalPhone { get; set; }

    /// <summary>
    /// 认证类型（1:三证, 2:一证）
    /// </summary>
    public long AuthType { get; set; }

    /// <summary>
    /// 统一社会信用（一证，认证类型为2时必传）
    /// </summary>
    public string UniCredit { get; set; }

    /// <summary>
    /// 营业执照号（三证，认证类型为1时必传）
    /// </summary>
    public string BusinessLicense { get; set; }

    /// <summary>
    /// 组织机构代码（三证，认证类型为1时必传）
    /// </summary>
    public string OrganizationCode { get; set; }

    /// <summary>
    /// 税务登记证（三证，认证类型为1时必传）
    /// </summary>
    public string TaxRegister { get; set; }

    /// <summary>
    /// 企业对公账户
    /// </summary>
    public string AccountNo { get; set; }

    /// <summary>
    /// 开户银行名称
    /// </summary>
    public string ParentBankName { get; set; }

    /// <summary>
    /// 开户行支行名称
    /// </summary>
    public string BankName { get; set; }

    /// <summary>
    /// 支付行号
    /// </summary>
    public string UnionBank { get; set; }
}

/// <summary>
/// 个人绑定银行卡输入
/// </summary>
public class BindCardInput
{
    /// <summary>
    /// 关联账户（商户LinkAccount字段）
    /// </summary>
    public string Account { get; set; }

    /// <summary>
    /// 开户支行名称
    /// </summary>
    public string SubBank { get; set; }

    /// <summary>
    /// 银行卡号码
    /// </summary>
    public string BankAcctNo { get; set; }

    /// <summary>
    /// 接收者银行预留手机号
    /// </summary>
    public string Mobile { get; set; }

    /// <summary>
    /// 持卡人姓名
    /// </summary>
    public string LegalName { get; set; }

    /// <summary>
    /// 持卡人身份证
    /// </summary>
    public string LegalIdCard { get; set; }
}

/// <summary>
/// 账户提现申请输入
/// </summary>
public class AccountWithdrawApplyInput
{
    /// <summary>
    /// 商户[LinkAccount]字段
    /// </summary>
    [Required(ErrorMessage = "关联账户不能为空")]
    public string Account { get; set; }

    /// <summary>
    /// 商户编号
    /// </summary>
    [Required(ErrorMessage = "商户编号不能为空")]
    public string MarketStore { get; set; }

    /// <summary>
    /// 提现金额，单位：分
    /// </summary>
    [Required(ErrorMessage = "提现金额不能为空")]
    [Range(1, int.MaxValue, ErrorMessage = "提现金额必须大于0")]
    public int Amount { get; set; }

    /// <summary>
    /// 提现备注，不能超过20个字符
    /// </summary>
    [Required(ErrorMessage = "备注不能为空")]
    [StringLength(20, ErrorMessage = "备注长度不能超过20个字符")]
    public string Memo { get; set; }

    /// <summary>
    /// 操作人用户编号
    /// </summary>
    [Required(ErrorMessage = "操作人不能为空")]
    public string Operator { get; set; }

    /// <summary>
    /// 操作人名称，格式为：XXX[XWMN]，比如：admin[XWMN]
    /// </summary>
    [Required(ErrorMessage = "操作人名称不能为空")]
    public string OperatorName { get; set; }

    /// <summary>
    /// 自定义提现的业务编号
    /// </summary>
    public string BusinessNatureId { get; set; }

    /// <summary>
    /// 自定义提现的业务名称
    /// </summary>
    public string BusinessNatureName { get; set; }
}

/// <summary>
/// 账户提现申请输出
/// </summary>
public class AccountWithdrawApplyOutput
{
    /// <summary>
    /// 提现流水号
    /// </summary>
    public string CashSerial { get; set; }
}

/// <summary>
/// 提现流水单查询输出
/// </summary>
public class WithdrawQueryOutput
{
    /// <summary>
    /// 流水号（必填）
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 关联账户（必填）
    /// </summary>
    public string AccountId { get; set; }

    /// <summary>
    /// 提现金额（单位：分，必填）
    /// </summary>
    public int Amount { get; set; }

    /// <summary>
    /// 提现状态（必填，1:待处理;2:处理中;3:成功;4:失败）
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 提现失败消息（只有提现失败才有此字段，必填）
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// 手续费（单位：分，必填）
    /// </summary>
    public int CommissionFee { get; set; }

    /// <summary>
    /// 操作人用户编号（必填）
    /// </summary>
    public string Operator { get; set; }

    /// <summary>
    /// 操作人名称（格式：XXX[XWMN]，比如：admin[XWMN]，必填）
    /// </summary>
    public string OperatorName { get; set; }

    /// <summary>
    /// 提现银行卡概要（格式：绑定银行支行名称(卡号后六位)，比如：广发银行股份有限公司广州增城支行(191817)，必填）
    /// </summary>
    public string BankCardId { get; set; }

    /// <summary>
    /// 创建时间（毫秒级时间戳，必填）
    /// </summary>
    public long CreateTime { get; set; }

    /// <summary>
    /// 修改时间（毫秒级时间戳，必填）
    /// </summary>
    public long UpdateTime { get; set; }

    /// <summary>
    /// 提现的业务编号（自定义，非必填）
    /// </summary>
    public string BusinessNatureId { get; set; }

    /// <summary>
    /// 提现的业务名称（自定义，非必填）
    /// </summary>
    public string BusinessNatureName { get; set; }
}

/// <summary>
/// 创建产品输入
/// </summary>
public class CreateProductInput
{
    /// <summary>
    /// 产品ID，可以自定义，不传系统自生成
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 应用ID，固定：AM260407001
    /// </summary>
    public string Apply { get; set; } = "AM260407001";

    /// <summary>
    /// 产品名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 产品描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 单位
    /// </summary>
    public string Unit { get; set; }

    /// <summary>
    /// 参考价格
    /// </summary>
    public int ReferencePrice { get; set; }

    /// <summary>
    /// 使用模式（1.无限制 2.次数 3.分钟）
    /// </summary>
    public int UseModel { get; set; }

    /// <summary>
    /// 使用值（使用模式为1时，此值为0）
    /// </summary>
    public int UseValue { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 产品介绍
    /// </summary>
    public string Introduction { get; set; }
}

/// <summary>
/// 创建产品输出
/// </summary>
public class CreateProductOutput
{
    /// <summary>
    /// 产品ID
    /// </summary>
    public string Id { get; set; }
}

/// <summary>
/// 查询产品详情输出
/// </summary>
public class QueryProductDetailOutput
{
    /// <summary>
    /// 商品编号
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 机构路径
    /// </summary>
    public long Path { get; set; }

    /// <summary>
    /// 应用编号，固定：AM260407001
    /// </summary>
    public string Apply { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 产品描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 单位
    /// </summary>
    public string Unit { get; set; }

    /// <summary>
    /// 参考价格
    /// </summary>
    public int ReferencePrice { get; set; }

    /// <summary>
    /// 使用模式（1.无限制 2.次数 3.分钟）
    /// </summary>
    public int UseModel { get; set; }

    /// <summary>
    /// 使用值
    /// </summary>
    public int UseValue { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 产品介绍
    /// </summary>
    public string Introduction { get; set; }

    /// <summary>
    /// 是否启用（1.是 2.否）
    /// </summary>
    public int Enable { get; set; }

    /// <summary>
    /// 创建时间（毫秒级时间戳）
    /// </summary>
    public long CreateTime { get; set; }

    /// <summary>
    /// 修改时间（毫秒级时间戳）
    /// </summary>
    public long UpdateTime { get; set; }
}

/// <summary>
/// 创建基础商品输入
/// </summary>
public class CreateGoodsInput
{
    /// <summary>
    /// 应用ID，固定：AM260407001
    /// </summary>
    public string Apply { get; set; } = "AM260407001";

    /// <summary>
    /// 商品名称
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 封面
    /// </summary>
    public string CoverImage { get; set; }

    /// <summary>
    /// 图片集
    /// </summary>
    public List<string> Images { get; set; }

    /// <summary>
    /// 产品集（产品ID集合，可以单个或者多个）
    /// </summary>
    public string[] Products { get; set; }

    /// <summary>
    /// 商品介绍
    /// </summary>
    public string Introduction { get; set; }

    /// <summary>
    /// 价格（单位：分）
    /// </summary>
    public int Price { get; set; }

    /// <summary>
    /// 价格上限（单位：分）
    /// </summary>
    public int PriceUpper { get; set; }

    /// <summary>
    /// 价格下限（单位：分）
    /// </summary>
    public int PriceLower { get; set; }

    /// <summary>
    /// 状态（1.上架 2.下架）
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 是否重复购买（1.是 2.否）
    /// </summary>
    public int IsRepeat { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }
}

/// <summary>
/// 修改基础商品输入
/// </summary>
public class UpdateDxjdGoodsInput
{
    /// <summary>
    /// 产品ID
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 商品名称
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 封面
    /// </summary>
    public string CoverImage { get; set; }

    /// <summary>
    /// 图片集
    /// </summary>
    public List<string> Images { get; set; }

    /// <summary>
    /// 产品集（产品ID集合，可以单个或者多个）
    /// </summary>
    public string[] Products { get; set; }

    /// <summary>
    /// 商品介绍
    /// </summary>
    public string Introduction { get; set; }

    /// <summary>
    /// 价格（单位：分）
    /// </summary>
    public int Price { get; set; }

    /// <summary>
    /// 价格上限（单位：分）
    /// </summary>
    public int PriceUpper { get; set; }

    /// <summary>
    /// 价格下限（单位：分）
    /// </summary>
    public int PriceLower { get; set; }

    /// <summary>
    /// 状态（1.上架 2.下架）
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 是否重复购买（1.是 2.否）
    /// </summary>
    public int IsRepeat { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }
}

/// <summary>
/// 创建基础商品输出
/// </summary>
public class CreateGoodsOutput
{
    /// <summary>
    /// 产品ID
    /// </summary>
    public string Id { get; set; }
}

/// <summary>
/// 查询基础商品详情输出
/// </summary>
public class QueryGoodsDetailOutput
{
    /// <summary>
    /// 商品编号
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 机构路径
    /// </summary>
    public long Path { get; set; }

    /// <summary>
    /// 应用编号，固定：AM260407001
    /// </summary>
    public string Apply { get; set; }

    /// <summary>
    /// 商品名称
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// 商品描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 封面
    /// </summary>
    public string CoverImage { get; set; }

    /// <summary>
    /// 图片集合
    /// </summary>
    public string[] Images { get; set; }

    /// <summary>
    /// 价格
    /// </summary>
    public int Price { get; set; }

    /// <summary>
    /// 价格上限
    /// </summary>
    public int PriceUpper { get; set; }

    /// <summary>
    /// 价格下限
    /// </summary>
    public int PriceLower { get; set; }

    /// <summary>
    /// 状态（1.上架 2.下架）
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 是否重复购买（1.是 2.否）
    /// </summary>
    public int IsRepeat { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int Index { get; set; }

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
/// 修改基础商品上下架状态输入
/// </summary>
public class UpdateGoodsStatusInput
{
    /// <summary>
    /// 商品ID
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 上下状态（1.上架 2.下架）
    /// </summary>
    public GoodsStatusEnum Status { get; set; }
}

/// <summary>
/// 创建商品渠道输入
/// </summary>
public class CreateGoodsChannelInput
{
    /// <summary>
    /// 商户id
    /// </summary>
    public string MarketStore { get; set; } = CommonConst.MarketStoreXwjx;

    /// <summary>
    /// 渠道名称
    /// </summary>
    [Required]
    public string Name { get; set; }

    /// <summary>
    /// 渠道描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 排序号
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// 标识/标记
    /// </summary>
    public string FeatureCode { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }
}

/// <summary>
/// 更新商品渠道输入
/// </summary>
public class UpdateGoodsChannelInput
{
    /// <summary>
    /// 渠道ID
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 渠道名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 渠道描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 排序号
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// 标识/标记
    /// </summary>
    public string FeatureCode { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }
}

/// <summary>
/// 创建商品渠道输出
/// </summary>
public class CreateGoodsChannelOutput
{
    /// <summary>
    /// 渠道id
    /// </summary>
    public string Id { get; set; }
}

/// <summary>
/// 获取商品渠道输入
/// </summary>
public class GetGoodsChannelInput
{
    /// <summary>
    /// 商户id
    /// </summary>
    public string Id { get; set; }
}

/// <summary>
/// 商品渠道项输出
/// </summary>
public class GoodsChannelItemOutput
{
    /// <summary>
    /// 渠道id
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 机构路径
    /// </summary>
    public long Path { get; set; }

    /// <summary>
    /// 渠道名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 是否启用（1.是 2.否）
    /// </summary>
    public int Enable { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// 标识/标记
    /// </summary>
    public string FeatureCode { get; set; }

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
/// 创建营销商品信息输入
/// </summary>
public class CreateMarketingGoodsInput
{
    /// <summary>
    /// 商户ID
    /// </summary>
    public string MarketStore { get; set; } = CommonConst.MarketStoreXwjx;

    /// <summary>
    /// 商品渠道
    /// </summary>
    public string GoodsChannel { get; set; }

    /// <summary>
    /// 商品名称
    /// </summary>
    public string GoodsName { get; set; }

    /// <summary>
    /// 宣传标题
    /// </summary>
    public string GoodsTitle { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 封面图片
    /// </summary>
    public string CoverImage { get; set; }

    /// <summary>
    /// 内容图片集
    /// </summary>
    public List<string> Images { get; set; }

    /// <summary>
    /// 商品介绍
    /// </summary>
    public string Introduction { get; set; }

    /// <summary>
    /// 基础商品ID（单个基础商品）
    /// </summary>
    public string Goods { get; set; }

    /// <summary>
    /// 价格（单位：分）
    /// </summary>
    public int Price { get; set; }

    /// <summary>
    /// 动态价格范围上限（单位：分）
    /// </summary>
    public int PriceUpper { get; set; }

    /// <summary>
    /// 动态价格范围下限（单位：分）
    /// </summary>
    public int PriceLower { get; set; }

    /// <summary>
    /// 是否允许重复购买（1.是 2.否）
    /// </summary>
    public int IsRepeat { get; set; }

    /// <summary>
    /// 排序号
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 苹果商品ID（针对苹果虚拟商品机制）
    /// </summary>
    public string AppleGoodsId { get; set; }

    /// <summary>
    /// 苹果商品价格（针对苹果虚拟商品机制）
    /// </summary>
    public int AppleGoodsPrice { get; set; }
}

/// <summary>
/// 产品项
/// </summary>
public class ProductItem
{
    /// <summary>
    /// 产品ID
    /// </summary>
    public string Product { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 使用模式
    /// </summary>
    public int UseModel { get; set; }

    /// <summary>
    /// 使用值
    /// </summary>
    public int UseValue { get; set; }
}

/// <summary>
/// 更新营销商品信息输入
/// </summary>
public class UpdateMarketingGoodsInput
{
    /// <summary>
    /// 营销商品id
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 商品渠道
    /// </summary>
    public string GoodsChannel { get; set; }

    /// <summary>
    /// 商品名称
    /// </summary>
    public string GoodsName { get; set; }

    /// <summary>
    /// 宣传标题
    /// </summary>
    public string GoodsTitle { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 封面图片
    /// </summary>
    public string CoverImage { get; set; }

    /// <summary>
    /// 内容图片集
    /// </summary>
    public List<string> Images { get; set; }

    /// <summary>
    /// 商品介绍
    /// </summary>
    public string Introduction { get; set; }

    ///// <summary>
    ///// 基础商品ID（单个基础商品）
    ///// </summary>
    //public string Goods { get; set; }

    ///// <summary>
    ///// 产品集
    ///// </summary>
    //public ProductItem[] Products { get; set; }

    /// <summary>
    /// 价格（单位：分）
    /// </summary>
    public int Price { get; set; }

    /// <summary>
    /// 动态价格范围上限（单位：分）
    /// </summary>
    public int PriceUpper { get; set; }

    /// <summary>
    /// 动态价格范围下限（单位：分）
    /// </summary>
    public int PriceLower { get; set; }

    /// <summary>
    /// 是否允许重复购买（1.是 2.否）
    /// </summary>
    public int IsRepeat { get; set; }

    /// <summary>
    /// 排序号
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 苹果商品ID（针对苹果虚拟商品机制）
    /// </summary>
    public string AppleGoodsId { get; set; }

    /// <summary>
    /// 苹果商品价格（针对苹果虚拟商品机制）
    /// </summary>
    public int AppleGoodsPrice { get; set; }
}

/// <summary>
/// 创建营销商品信息输出
/// </summary>
public class CreateMarketingGoodsOutput
{
    /// <summary>
    /// 商品ID
    /// </summary>
    public string Id { get; set; }
}

/// <summary>
/// 分成信息组成员
/// </summary>
public class ShareMember
{
    /// <summary>
    /// 账户编号（为商户中[关联账户]）
    /// </summary>
    public int AccountNumber { get; set; }

    /// <summary>
    /// 分成金额类型（1:金额, 2:比例）
    /// </summary>
    public int ShareType { get; set; }

    /// <summary>
    /// 类型值（为1时单位为分，为2时，4000 -> 40%）
    /// </summary>
    public int ShareValue { get; set; }

    /// <summary>
    /// 动态接受方（1.是 2.否）
    /// </summary>
    public int DynamicRecipient { get; set; }
}

/// <summary>
/// 创建营销商品分成信息输入
/// </summary>
public class CreateMarketingGoodsShareInput
{
    /// <summary>
    /// 商品ID（营销商品ID）
    /// </summary>
    public string GoodsId { get; set; }

    /// <summary>
    /// 分成信息组
    /// </summary>
    public ShareMember[] Members { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }
}

/// <summary>
/// 更新营销商品分成信息输入
/// </summary>
public class UpdateMarketingGoodsShareInput
{
    /// <summary>
    /// 商品ID（营销商品ID）
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 分成信息组
    /// </summary>
    public ShareMember[] Members { get; set; }
}

/// <summary>
/// 创建营销商品分成信息输出
/// </summary>
public class CreateMarketingGoodsShareOutput
{
    /// <summary>
    /// 商品ID
    /// </summary>
    public string Id { get; set; }
}

/// <summary>
/// 查询营销商品分成信息输出
/// </summary>
public class QueryMarketingGoodsShareOutput
{
    /// <summary>
    /// 数据ID
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 商品ID（营销商品ID）
    /// </summary>
    public string GoodsId { get; set; }

    /// <summary>
    /// 主题（normal）
    /// </summary>
    public string Subject { get; set; }

    /// <summary>
    /// 分成信息组
    /// </summary>
    public ShareMember[] Members { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }
}

/// <summary>
/// 查询营销商品详情输出
/// </summary>
public class QueryMarketingGoodsDetailOutput
{
    /// <summary>
    /// 数据编号
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 归属应用，固定：AM260407001
    /// </summary>
    public string Apply { get; set; }

    /// <summary>
    /// 归属商户
    /// </summary>
    public string MarketStore { get; set; }

    /// <summary>
    /// 营销渠道
    /// </summary>
    public string GoodsChannel { get; set; }

    /// <summary>
    /// 区域负责人，固定：AP260407001
    /// </summary>
    public string AreaPrincipal { get; set; }

    /// <summary>
    /// 商品名称
    /// </summary>
    public string GoodsName { get; set; }

    /// <summary>
    /// 营销范围（ALL：全平台）
    /// </summary>
    public string[] SalesRangeGroup { get; set; }

    /// <summary>
    /// 宣传标题
    /// </summary>
    public string GoodsTitle { get; set; }

    /// <summary>
    /// 商品描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 封面
    /// </summary>
    public string CoverImage { get; set; }

    /// <summary>
    /// 图片集
    /// </summary>
    public string[] Images { get; set; }

    /// <summary>
    /// 商品介绍
    /// </summary>
    public string Introduction { get; set; }

    /// <summary>
    /// 基础商品编号
    /// </summary>
    public string Goods { get; set; }

    /// <summary>
    /// 价格（单位：分）
    /// </summary>
    public int Price { get; set; }

    /// <summary>
    /// 价格上限（单位：分）
    /// </summary>
    public int PriceUpper { get; set; }

    /// <summary>
    /// 价格下限（单位：分）
    /// </summary>
    public int PriceLower { get; set; }

    /// <summary>
    /// 上下架状态（1.上架 2.下架）
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 是否允许重复购买（1.是 2.否）
    /// </summary>
    public int IsRepeat { get; set; }

    /// <summary>
    /// 排序号
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public long CreateTime { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public long UpdateTime { get; set; }
}

/// <summary>
/// 创建预订单输入
/// </summary>
public class CreatePreOrderInput
{
    /// <summary>
    /// 销售商品编号
    /// </summary>
    public string GoodsPublish { get; set; }

    /// <summary>
    /// 关联ID（辅助查询字段，建议为驾校ID）
    /// </summary>
    public string LinkBusiness { get; set; }

    /// <summary>
    /// 关联名称（辅助查询字段，建议为驾校名称）
    /// </summary>
    public string LinkBusinessName { get; set; }

    /// <summary>
    /// 用户ID（此字段在系统中，变更为必填，可以为系统中用户唯一ID）
    /// </summary>
    public string User { get; set; }

    /// <summary>
    /// 用户名称（辅助查询字段，建议填入）
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// 用户扩展（辅助查询字段，建议填入用户相关信息）
    /// </summary>
    public string UserBusiness { get; set; }

    /// <summary>
    /// 用户手机号（辅助查询字段，建议填入）
    /// </summary>
    public string UserPhone { get; set; }

    /// <summary>
    /// 用户证件号（辅助查询字段，建议填入）
    /// </summary>
    public string UserNumber { get; set; }

    /// <summary>
    /// 用户区域码（辅助查询字段，建议填入，汉字改为行政区域码如：110100）
    /// </summary>
    public int UserRegion { get; set; }

    /// <summary>
    /// 附加数据（业务回调地址通知并原样返回，可作为自定义参数使用）
    /// </summary>
    public string AttachData { get; set; }

    /// <summary>
    /// 回调地址（支付成功通知后端地址）
    /// </summary>
    public string CallBackUrl { get; set; }

    /// <summary>
    /// 支付渠道（填入：小程序：W06，HS：H01）
    /// </summary>
    public string PayChannel { get; set; }

    /// <summary>
    /// 订单来源（填入：APP：APP，HS：H5）
    /// </summary>
    public string CredentialSource { get; set; }

    /// <summary>
    /// 系统来源（填入：XWMN）
    /// </summary>
    public string SystemSource { get; set; } = "XWMN";
}

/// <summary>
/// 创建预订单输出
/// </summary>
public class CreatePreOrderOutput
{
    /// <summary>
    /// 订单ID
    /// </summary>
    public string Id { get; set; }
}

/// <summary>
/// 申请微信H5支付参数输入
/// </summary>
public class ApplyWechatH5PayInput
{
    /// <summary>
    /// 订单ID
    /// </summary>
    public string OrderId { get; set; }

    /// <summary>
    /// 支付类型（填入：H5_CASHIER_VSP）
    /// </summary>
    public string PayMethod { get; set; } = "H5_CASHIER_VSP";

    /// <summary>
    /// 微信Code
    /// </summary>
    public string Code { get; set; }

    /// <summary>
    /// 前端跳转地址（H5支付必填）
    /// </summary>
    public string FrontUrl { get; set; }
}

/// <summary>
/// 申请微信H5支付参数输出
/// </summary>
public class ApplyWechatH5PayOutput
{
    /// <summary>
    /// 订单ID
    /// </summary>
    public string OrderId { get; set; }

    /// <summary>
    /// 支付参数（返回H5地址）
    /// </summary>
    public string PayInfo { get; set; }

    /// <summary>
    /// 支付状态
    /// </summary>
    public string PayStatus { get; set; }

    /// <summary>
    /// 完成时间
    /// </summary>
    public string FinishTime { get; set; }
}

/// <summary>
/// 申请支付宝H5支付参数输入
/// </summary>
public class ApplyAlipayH5PayInput
{
    /// <summary>
    /// 订单ID
    /// </summary>
    public string OrderId { get; set; }

    /// <summary>
    /// 支付类型（填入：H5_CASHIER_VSP）
    /// </summary>
    public string PayMethod { get; set; } = "H5_CASHIER_VSP";

    /// <summary>
    /// 前端跳转地址（H5支付必填）
    /// </summary>
    public string FrontUrl { get; set; }
}

/// <summary>
/// 申请支付宝H5支付参数输出
/// </summary>
public class ApplyAlipayH5PayOutput
{
    /// <summary>
    /// 订单ID
    /// </summary>
    public string OrderId { get; set; }

    /// <summary>
    /// 支付参数（返回H5地址）
    /// </summary>
    public string PayInfo { get; set; }

    /// <summary>
    /// 支付状态
    /// </summary>
    public string PayStatus { get; set; }

    /// <summary>
    /// 完成时间
    /// </summary>
    public string FinishTime { get; set; }
}

/// <summary>
/// 申请微信Native支付参数输入
/// </summary>
public class ApplyWechatNativePayInput
{
    /// <summary>
    /// 订单ID
    /// </summary>
    public string OrderId { get; set; }

    /// <summary>
    /// 支付类型（填入：Native_VSP）
    /// </summary>
    public string PayMethod { get; set; }
}

/// <summary>
/// 申请微信Native支付参数输出
/// </summary>
public class ApplyWechatNativePayOutput
{
    /// <summary>
    /// 订单ID
    /// </summary>
    public string OrderId { get; set; }

    /// <summary>
    /// 支付参数（返回二维码链接）
    /// </summary>
    public string PayInfo { get; set; }

    /// <summary>
    /// 支付状态
    /// </summary>
    public string PayStatus { get; set; }

    /// <summary>
    /// 完成时间
    /// </summary>
    public string FinishTime { get; set; }
}

/// <summary>
/// 订单查询筛选条件
/// </summary>
public class OrderQueryFilter
{
    /// <summary>
    /// 状态（-1:全部 0:待支付 1:成功 2:失败 3:退款中 4:已退款 5:取消订单）
    /// </summary>
    public int Status { get; set; } = -1;

    /// <summary>
    /// 应用ID集合（此分页字段为必传，默认为：AM260407001）
    /// </summary>
    public string[] Apply { get; set; } = new string[] { "AM260407001" };

    /// <summary>
    /// 订单ID集合
    /// </summary>
    public string[] Ids { get; set; }

    /// <summary>
    /// 支付渠道（W06:微信小程序支付 H01:H5支付）
    /// </summary>
    public string[] PayChannel { get; set; }

    /// <summary>
    /// 业务用户名称（支持模糊查询）
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// 业务用户手机号
    /// </summary>
    public string UserPhone { get; set; }

    /// <summary>
    /// 业务用户证件号
    /// </summary>
    public string UserNumber { get; set; }

    /// <summary>
    /// 发布商品ID集合
    /// </summary>
    public string[] GoodsPublish { get; set; }

    /// <summary>
    /// 操作符（0:无操作 1:等于 2:大于 3:大于等于 4:小于 5:小于等于 6:介于两值之间 7:不等于，需配合UserRegion1和UserRegion2一起使用）
    /// </summary>
    public int UserRegionOpr { get; set; }

    /// <summary>
    /// 行政区划代码1
    /// </summary>
    public long UserRegion1 { get; set; }

    /// <summary>
    /// 行政区划代码2
    /// </summary>
    public long UserRegion2 { get; set; }

    /// <summary>
    /// 支付时间操作符（0:无操作 1:等于 2:大于 3:大于等于 4:小于 5:小于等于 6:介于两值之间 7:不等于，需配合PayTicks1和PayTicks2一起使用）
    /// </summary>
    public int PayTicksOpr { get; set; }

    /// <summary>
    /// 支付时间1
    /// </summary>
    public long PayTicks1 { get; set; }

    /// <summary>
    /// 支付时间2
    /// </summary>
    public long PayTicks2 { get; set; }

    /// <summary>
    /// 创建时间操作符（0:无操作 1:等于 2:大于 3:大于等于 4:小于 5:小于等于 6:介于两值之间 7:不等于，需配合CreateTime1和CreateTime2一起使用）
    /// </summary>
    public int CreateTimeOpr { get; set; }

    /// <summary>
    /// 创建时间1
    /// </summary>
    public long CreateTime1 { get; set; }

    /// <summary>
    /// 创建时间2
    /// </summary>
    public long CreateTime2 { get; set; }

    /// <summary>
    /// 商户ID集合
    /// </summary>
    public string[] MarketStore { get; set; }
}

/// <summary>
/// 查询订单列表输入
/// </summary>
public class QueryOrderListInput
{
    /// <summary>
    /// 页码
    /// </summary>
    [JsonProperty("index")]
    public int Index { get; set; }

    /// <summary>
    /// 页数据量（1~30）
    /// </summary>
    [JsonProperty("count")]
    public int Count { get; set; }

    /// <summary>
    /// 筛选条件
    /// </summary>
    [JsonProperty("queries")]
    public OrderQueryFilter Queries { get; set; }
}

/// <summary>
/// 查询订单列表输出
/// </summary>
public class QueryOrderListOutput
{
    /// <summary>
    /// 总记录数
    /// </summary>
    public int Rows { get; set; }

    /// <summary>
    /// 订单列表
    /// </summary>
    public OrderItem[] List { get; set; }
}

/// <summary>
/// 订单项
/// </summary>
public class OrderItem
{
    /// <summary>
    /// 数据ID
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 应用ID
    /// </summary>
    public string Apply { get; set; }

    /// <summary>
    /// 商户ID
    /// </summary>
    public string MarketStore { get; set; }

    /// <summary>
    /// 商户名称
    /// </summary>
    public string MarketStoreName { get; set; }

    /// <summary>
    /// 关联ID（一般是驾校ID）
    /// </summary>
    public string LinkBusiness { get; set; }

    /// <summary>
    /// 关联名称（驾校名称）
    /// </summary>
    public string LinkBusinessName { get; set; }

    /// <summary>
    /// 营销商品ID
    /// </summary>
    public string GoodsPublish { get; set; }

    /// <summary>
    /// 营销商品名称
    /// </summary>
    public string GoodsPublishName { get; set; }

    /// <summary>
    /// 业务用户ID
    /// </summary>
    public string User { get; set; }

    /// <summary>
    /// 业务用户名称
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// 业务用户扩展
    /// </summary>
    public string UserBusiness { get; set; }

    /// <summary>
    /// 业务用户手机号
    /// </summary>
    public string UserPhone { get; set; }

    /// <summary>
    /// 业务用户号
    /// </summary>
    public string UserNumber { get; set; }

    /// <summary>
    /// 业务用户区域代码
    /// </summary>
    public int? UserRegion { get; set; }

    /// <summary>
    /// 应付金额（单位：分）
    /// </summary>
    public string Amount { get; set; }

    /// <summary>
    /// 状态（0:待支付 1:成功 2:失败 3:退款中 4:已退款 5:取消订单）
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 实付金额（单位：分）
    /// </summary>
    public int PayAmount { get; set; }

    /// <summary>
    /// 支付渠道（W06:微信小程序支付 H01:H5支付）
    /// </summary>
    public string PayChannel { get; set; }

    /// <summary>
    /// 支付时间（毫秒级时间戳）
    /// </summary>
    public long PayTicks { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 创建时间（毫秒级时间戳）
    /// </summary>
    public string CreateTime { get; set; }

    /// <summary>
    /// 修改时间（毫秒级时间戳）
    /// </summary>
    public string UpdateTime { get; set; }

    /// <summary>
    /// 订单来源
    /// </summary>
    public string CredentialSource { get; set; }

    /// <summary>
    /// 订单系统来源
    /// </summary>
    public string SystemSource { get; set; }

    /// <summary>
    /// 发起支付流水号
    /// </summary>
    public string PayApplySerial { get; set; }
}

/// <summary>
/// 订单申请退款输入（主流接口）
/// </summary>
public class OrderRefundApplyMainstreamInput
{
    /// <summary>
    /// 支付订单号
    /// </summary>
    [Required]
    public string OrderId { get; set; }

    /// <summary>
    /// 退款说明（限制为15个字符）
    /// </summary>
    [Required, MaxLength(15)]
    public string Memo { get; set; }
}

/// <summary>
/// 订单申请退款输出（主流接口）
/// </summary>
public class OrderRefundApplyMainstreamOutput
{
    /// <summary>
    /// 退款流水号
    /// </summary>
    public string RefundSerial { get; set; }
}

/// <summary>
/// 退款流水单查询输出
/// </summary>
public class RefundQueryOutput
{
    /// <summary>
    /// 退款流水号
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 应用ID
    /// </summary>
    public string Apply { get; set; }

    /// <summary>
    /// 商户ID
    /// </summary>
    public string MarketStore { get; set; }

    /// <summary>
    /// 商户名称
    /// </summary>
    public string MarketStoreName { get; set; }

    /// <summary>
    /// 支付订单ID
    /// </summary>
    public string OrderId { get; set; }

    /// <summary>
    /// 描述（申请退款的说明）
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 退款金额（单位：分）
    /// </summary>
    public int Amount { get; set; }

    /// <summary>
    /// 退款状态（1:待退款 2:已退款 3:退款失败 4:取消退款 5:退款中）
    /// </summary>
    public int RefundStatus { get; set; }

    /// <summary>
    /// 退款失败原因
    /// </summary>
    public string RefundMessage { get; set; }

    /// <summary>
    /// 退款时间（毫秒级时间戳）
    /// </summary>
    public long? RefundTime { get; set; }

    /// <summary>
    /// 退款原始流水号
    /// </summary>
    public string OriginalSerial { get; set; }

    /// <summary>
    /// 创建时间（毫秒级时间戳）
    /// </summary>
    public long CreateTime { get; set; }

    /// <summary>
    /// 修改时间（毫秒级时间戳）
    /// </summary>
    public long? UpdateTime { get; set; }
}