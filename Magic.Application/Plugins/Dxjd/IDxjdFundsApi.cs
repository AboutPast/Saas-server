using Magic.Application.Plugins.Dxjd.Dto;

namespace Magic.Application.Plugins.Dxjd;

public interface IDxjdFundsApi
{
    #region 商户相关

    /// <summary>
    /// 获取商户信息
    /// </summary>
    Task<object> GetMerchantInfo(GetMarketStoreInput input);

    /// <summary>
    /// 添加商户
    /// </summary>
    Task<XnRestfulResult<MarketStoreOutPut>> CreateMarketStore(AddMarketStoreInput input);

    /// <summary>
    /// 更新商户信息
    /// </summary>
    Task<XnRestfulResult<object>> UpdateMarketStore(UpdateMarketStoreInput input);

    /// <summary>
    /// 审核商户
    /// </summary>
    Task<XnRestfulResult<object>> AuditMerchant(AuditMarketStoreInput input);

    #endregion

    #region 资金账户相关

    /// <summary>
    /// 创建收款账户
    /// </summary>
    Task<XnRestfulResult<CreateCollectionAccountOutput>> CreateCollectionAccount(CreateCollectionAccountInput input);

    /// <summary>
    /// 查询账户余额
    /// </summary>
    Task<XnRestfulResult<QueryAccountBalanceOutput>> QueryAccountBalance(QueryAccountBalanceInput input);

    /// <summary>
    /// 个人实名认证
    /// </summary>
    Task<XnRestfulResult<object>> SetRealName(SetRealNameInput input);

    /// <summary>
    /// 手机号认证
    /// </summary>
    Task<XnRestfulResult<object>> SetPhoneAuth(SetPhoneAuthInput input);

    /// <summary>
    /// 手机验证码确认
    /// </summary>
    Task<XnRestfulResult<object>> SetPhoneSubmit(SetPhoneSubmitInput input);

    /// <summary>
    /// 电子合同签约
    /// </summary>
    Task<XnRestfulResult<SignContractOutput>> SignContract(SignContractInput input);

    /// <summary>
    /// 电子合同签约成功确认
    /// </summary>
    Task<XnRestfulResult<object>> SignSubmit(SignSubmitInput input);

    /// <summary>
    /// 企业信息认证
    /// </summary>
    Task<XnRestfulResult<object>> SetCompanyAuth(SetCompanyAuthInput input);

    /// <summary>
    /// 个人绑定银行卡
    /// </summary>
    Task<XnRestfulResult<object>> BindCard(BindCardInput input);

    /// <summary>
    /// 账户提现申请
    /// </summary>
    Task<XnRestfulResult<AccountWithdrawApplyOutput>> AccountWithdrawApply(AccountWithdrawApplyInput input);

    /// <summary>
    /// 提现流水单查询
    /// </summary>
    Task<XnRestfulResult<WithdrawQueryOutput>> WithdrawQuery(string id);

    #endregion

    #region 商品相关

    /// <summary>
    /// 创建产品
    /// </summary>
    Task<XnRestfulResult<CreateProductOutput>> CreateProduct(CreateProductInput input);

    /// <summary>
    /// 更新产品
    /// </summary>
    Task<XnRestfulResult<object>> UpdateProduct(CreateProductInput input);

    /// <summary>
    /// 查询产品详情
    /// </summary>
    Task<XnRestfulResult<QueryProductDetailOutput>> QueryProductDetail(string id);

    /// <summary>
    /// 创建基础商品
    /// </summary>
    Task<XnRestfulResult<CreateGoodsOutput>> CreateGoods(CreateGoodsInput input);

    /// <summary>
    /// 更新基础商品
    /// </summary>
    Task<XnRestfulResult<object>> UpdateGoods(UpdateDxjdGoodsInput input);

    /// <summary>
    /// 查询基础商品详情
    /// </summary>
    Task<XnRestfulResult<QueryGoodsDetailOutput>> QueryGoodsDetail(string id);

    /// <summary>
    /// 修改基础商品上下架状态
    /// </summary>
    Task<XnRestfulResult<object>> UpdateGoodsStatus(UpdateGoodsStatusInput input);

    /// <summary>
    /// 创建商品渠道
    /// </summary>
    Task<XnRestfulResult<CreateGoodsChannelOutput>> CreateGoodsChannel(CreateGoodsChannelInput input);

    /// <summary>
    /// 更新商品渠道
    /// </summary>
    Task<XnRestfulResult<object>> UpdateGoodsChannel(UpdateGoodsChannelInput input);

    /// <summary>
    /// 通过商户ID获取商品渠道
    /// </summary>
    Task<object> GetGoodsChannelByMerchant(GetGoodsChannelInput input);

    /// <summary>
    /// 创建营销商品信息
    /// </summary>
    Task<XnRestfulResult<CreateMarketingGoodsOutput>> CreateMarketingGoods(CreateMarketingGoodsInput input);

    /// <summary>
    /// 更新营销商品信息
    /// </summary>
    Task<XnRestfulResult<object>> UpdateMarketingGoods(UpdateMarketingGoodsInput input);

    /// <summary>
    /// 创建营销商品分成信息
    /// </summary>
    Task<XnRestfulResult<CreateMarketingGoodsShareOutput>> CreateMarketingGoodsShare(CreateMarketingGoodsShareInput input);

    /// <summary>
    /// 更新营销商品分成信息
    /// </summary>
    Task<XnRestfulResult<object>> UpdateMarketingGoodsShare(UpdateMarketingGoodsShareInput input);

    /// <summary>
    /// 查询营销商品分成信息
    /// </summary>
    Task<object> QueryMarketingGoodsShare(string id);

    /// <summary>
    /// 查询营销商品详情
    /// </summary>
    Task<object> QueryMarketingGoodsDetail(string id);

    /// <summary>
    /// 修改营销商品上下架状态
    /// </summary>
    Task<XnRestfulResult<object>> UpdateMarketingGoodsStatus(UpdateGoodsStatusInput input);

    #endregion

    #region 支付类

    /// <summary>
    /// 创建预订单
    /// </summary>
    Task<XnRestfulResult<CreatePreOrderOutput>> CreatePreOrder(CreatePreOrderInput input);

    /// <summary>
    /// 申请微信H5支付参数
    /// </summary>
    Task<XnRestfulResult<ApplyWechatH5PayOutput>> ApplyWechatH5Pay(ApplyWechatH5PayInput input);

    /// <summary>
    /// 申请支付宝H5支付参数
    /// </summary>
    Task<XnRestfulResult<ApplyAlipayH5PayOutput>> ApplyAlipayH5Pay(ApplyAlipayH5PayInput input);

    /// <summary>
    /// 申请微信Native支付参数
    /// </summary>
    Task<object> ApplyWechatNativePay(ApplyWechatNativePayInput input);

    #endregion

    #region 订单类

    /// <summary>
    /// 查询订单列表（分页）
    /// </summary>
    Task<dynamic> QueryOrderList(QueryOrderListInput input);

    /// <summary>
    /// 订单申请退款（主流接口）
    /// </summary>
    Task<XnRestfulResult<OrderRefundApplyMainstreamOutput>> OrderRefundApplyMainstream(OrderRefundApplyMainstreamInput input);

    /// <summary>
    /// 退款流水查询（主流接口）
    /// </summary>
    Task<XnRestfulResult<RefundQueryOutput>> RefundQueryMainstream(string id);

    /// <summary>
    /// 查询订单列表（分页）
    /// </summary>
    Task<XnRestfulResult<QueryOrderListOutput>> QuerySalesOrderList(QueryOrderListInput input);

    #endregion
}
