namespace Magic.Application.Enum
{
    /// <summary>
    /// 商户审核状态枚举
    /// </summary>
    public enum MerchantAuditStateEnum
    {
        /// <summary>
        /// 待审批
        /// </summary>
        Pending = 1,

        /// <summary>
        /// 审批通过
        /// </summary>
        Approved = 2,

        /// <summary>
        /// 审批驳回
        /// </summary>
        Rejected = 3
    }
}
