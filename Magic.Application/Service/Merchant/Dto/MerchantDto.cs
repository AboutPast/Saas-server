using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.Merchant.Dto
{
    /// <summary>
    /// 获取商户列表输入
    /// </summary>
    public class GetMerchantInput : PageInputBase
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
        /// 只查询已签约商户
        /// </summary>
        public bool OnlySign { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? DateTime { get; set; }
    }

    /// <summary>
    /// 商户输出
    /// </summary>
    public class MerchantOutput : AddMerchantInput
    {
        public string Id { get; set; }
        public string AccountId { get; set; }

        /// <summary>
        /// 成功签约时间
        /// </summary>
        public DateTime? SignTime { get; set; }
        //public DateTime? CreatedTime { get; set; }
        //public DateTime? UpdatedTime { get; set; }
    }

    /// <summary>
    /// 添加商户输入
    /// </summary>
    public class AddMerchantInput
    {
        /// <summary>
        /// 商户名称
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// 类型（1:个人 2:企业）
        /// </summary>
        [Required, Range(1, 2)]
        public int Type { get; set; }

        ///// <summary>
        ///// 法人名称（企业类型需填写法人相关信息；个人类型需填写哪张银行卡绑定的持卡人对应信息）
        ///// </summary>
        //[Required]
        //public string ReprName { get; set; }

        ///// <summary>
        ///// 法人证件类型（1:身份证, 2:护照, 3:军官证, 4:回乡证, 5:台胞证, 6:警官证, 7:士兵证, 99:其它证件）
        ///// </summary>
        //[Required, Range(1, 99)]
        //public int ReprGlobalType { get; set; }

        ///// <summary>
        ///// 证件号码（企业类型需填写法人相关信息；个人类型需填写哪张银行卡绑定的持卡人对应信息）
        ///// </summary>
        //[Required]
        //public string ReprGlobalId { get; set; }

        /// <summary>
        /// 联系人姓名（企业类型可为其他联系人）
        /// </summary>
        [Required]
        public string Contact { get; set; }

        /// <summary>
        /// 联系人电话（企业类型可为其他联系电话）
        /// </summary>
        [Required]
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

        /// <summary>
        /// 企业信息
        /// </summary>
        public AddMerchantCompanyInput CompanyInfo { get; set; }

        /// <summary>
        /// 个人信息
        /// </summary>
        public AddMerchantPersonalInput PersonalInfo { get; set; }
    }

    /// <summary>
    /// 手机验证码确认输入
    /// </summary>
    public class MerchantPhoneSubmitInput
    {
        ///// <summary>
        ///// 关联账户（商户LinkAccount字段）
        ///// </summary>
        //public string Account { get; set; }

        ///// <summary>
        ///// 手机号
        ///// </summary>
        //public string Phone { get; set; }

        /// <summary>
        /// 短信验证码
        /// </summary>
        public string VerificationCode { get; set; }
    }

    /// <summary>
    /// 企业绑定银行卡输入
    /// </summary>
    public class AddMerchantCompanyInput
    {
        /// <summary>
        /// 公司证件号码
        /// </summary>
        [Required]
        public string CompanyGlobalId { get; set; }

        /// <summary>
        /// 公司名称（企业名称中有使用[]括号的，需要使用中文括号）
        /// </summary>
        [Required]
        public string CompanyName { get; set; }

        /// <summary>
        /// 注册地址
        /// </summary>
        [Required]
        public string RegisteAddress { get; set; }

        /// <summary>
        /// 注册日期（格式：yyyy-MM-dd）
        /// </summary>
        [Required]
        public string RegisteDate { get; set; }

        /// <summary>
        /// 企业地址
        /// </summary>
        public string CompanyAddress { get; set; }

        /// <summary>
        /// 统一社会信用/营业执照到期时间（yyyy-MM-dd，无限期：9999-12-31）
        /// </summary>
        [Required]
        public string ExpLicense { get; set; }

        /// <summary>
        /// 法人姓名
        /// </summary>
        [Required]
        public string LegalName { get; set; }

        /// <summary>
        /// 法人证件类型（1:身份证, 2:护照, 3:军官证, 4:回乡证, 5:台胞证, 6:警官证, 7:士兵证, 99:其它证件）
        /// </summary>
        [Required, Range(1, 99)]
        public long IdentityType { get; set; }

        /// <summary>
        /// 法人证件号码
        /// </summary>
        public string LegalIds { get; set; }

        /// <summary>
        /// 法人手机号码
        /// </summary>
        [Required]
        public string LegalPhone { get; set; }

        /// <summary>
        /// 认证类型（1:三证, 2:一证）
        /// </summary>
        [Required, Range(1, 2)]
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
        [Required]
        public string AccountNo { get; set; }

        /// <summary>
        /// 开户银行名称
        /// </summary>
        [Required]
        public string ParentBankName { get; set; }

        /// <summary>
        /// 开户行支行名称
        /// </summary>
        [Required]
        public string BankName { get; set; }

        /// <summary>
        /// 支付行号
        /// </summary>
        [Required]
        public string UnionBank { get; set; }
    }

    /// <summary>
    /// 个人绑定银行卡输入
    /// </summary>
    public class AddMerchantPersonalInput
    {
        /// <summary>
        /// 开户支行名称
        /// </summary>
        [Required]
        public string SubBank { get; set; }

        /// <summary>
        /// 银行卡号码
        /// </summary>
        [Required]
        public string BankAcctNo { get; set; }

        /// <summary>
        /// 接收者银行预留手机号
        /// </summary>
        [Required]
        public string Mobile { get; set; }

        /// <summary>
        /// 持卡人姓名
        /// </summary>
        [Required]
        public string LegalName { get; set; }

        /// <summary>
        /// 持卡人身份证
        /// </summary>
        [Required]
        public string LegalIdCard { get; set; }
    }

    /// <summary>
    /// 账户提现申请输入
    /// </summary>
    public class MerchantWithdrawApplyInput
    {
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
    }

    ///// <summary>
    ///// 商户详情输入
    ///// </summary>
    //public class MerchantDetailInput
    //{
    //    public long Id { get; set; }
    //}

    ///// <summary>
    ///// 更新商户输入
    ///// </summary>
    //public class UpdateMerchantInput
    //{
    //    public long Id { get; set; }

    //    /// <summary>
    //    /// 区域负责人id（固定：AP28040700）
    //    /// </summary>
    //    public string AreaPrincipal { get; set; }

    //    /// <summary>
    //    /// 商户名称
    //    /// </summary>
    //    public string Name { get; set; }

    //    /// <summary>
    //    /// 类型（1:个人, 2:企业）
    //    /// </summary>
    //    public int Type { get; set; }

    //    /// <summary>
    //    /// 法人名称
    //    /// </summary>
    //    public string ReprName { get; set; }

    //    /// <summary>
    //    /// 法人证件
    //    /// </summary>
    //    public string ReprGlobalType { get; set; }

    //    /// <summary>
    //    /// 证件号码
    //    /// </summary>
    //    public string ReprGlobalId { get; set; }

    //    /// <summary>
    //    /// 公司证件号码
    //    /// </summary>
    //    public string CompanyGlobalId { get; set; }

    //    /// <summary>
    //    /// 公司名称
    //    /// </summary>
    //    public string CompanyName { get; set; }

    //    /// <summary>
    //    /// 注册地址
    //    /// </summary>
    //    public string RegisteAddress { get; set; }

    //    /// <summary>
    //    /// 注册日期
    //    /// </summary>
    //    public string RegisteDate { get; set; }

    //    /// <summary>
    //    /// 有效期日期
    //    /// </summary>
    //    public string ExpiryDate { get; set; }

    //    /// <summary>
    //    /// 联系人姓名
    //    /// </summary>
    //    public string Contact { get; set; }

    //    /// <summary>
    //    /// 联系人电话
    //    /// </summary>
    //    public string ContactPhone { get; set; }

    //    /// <summary>
    //    /// 联系人地址
    //    /// </summary>
    //    public string ContactAddress { get; set; }

    //    /// <summary>
    //    /// 联系人邮箱
    //    /// </summary>
    //    public string ContactMail { get; set; }

    //    /// <summary>
    //    /// 备注
    //    /// </summary>
    //    public string Remark { get; set; }
    //}

    ///// <summary>
    ///// 审核商户输入
    ///// </summary>
    //public class AuditMerchantInput
    //{
    //    public long Id { get; set; }

    //    /// <summary>
    //    /// 审核状态（2:审批通过, 3:审批驳回）
    //    /// </summary>
    //    public int AuditState { get; set; }

    //    /// <summary>
    //    /// 审核原因（驳回时必填）
    //    /// </summary>
    //    public string AuditReason { get; set; }
    //}

    ///// <summary>
    ///// 同步商户到第三方输入
    ///// </summary>
    //public class SyncMerchantInput
    //{
    //    public long Id { get; set; }
    //}

    /// <summary>
    /// 导出商户输入
    /// </summary>
    public class ExportMerchantInput
    {
        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 类型（1:个人, 2:企业）
        /// </summary>
        public int? Type { get; set; }

        ///// <summary>
        ///// 审批状态
        ///// </summary>
        //public int? AuditState { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? DateTime { get; set; }

        /// <summary>
        /// 导出Id
        /// </summary>
        public List<string> Ids { get; set; }
    }
}
