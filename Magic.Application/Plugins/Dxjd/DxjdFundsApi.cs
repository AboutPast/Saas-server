using Magic.Application.Plugins.Dxjd.Dto;

namespace Magic.Application.Plugins.Dxjd;

/// <summary>
/// 大象驾到资金系统接口
/// </summary>
[ApiDescriptionSettings("Application", Name = "DxjdFunds")]
public class DxjdFundsApi : IDxjdFundsApi, IDynamicApiController, ISingleton
{
    private readonly IDxjdHttpClient _dxjdHttpClient;

    public DxjdFundsApi(IDxjdHttpClient dxjdHttpClient)
    {
        _dxjdHttpClient = dxjdHttpClient;
        _dxjdHttpClient.Config(App.Configuration["DxjdFunds:AccessKeyId"], CommonConst.DxjdFundsHttpClientName, "资金系统");
    }

    #region 商户相关

    /// <summary>
    /// 获取商户信息
    /// </summary>
    /// <param name="input">查询参数</param>
    /// <returns>商户列表</returns>
    [HttpPost("/Dxjd/Merchant/Info")]
    public async Task<object> GetMerchantInfo([FromBody] GetMarketStoreInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<MarketStoreListOutput>("/Market/Store/Query/List/Block", input);
        return result;
    }

    /// <summary>
    /// 添加商户
    /// </summary>
    /// <param name="input">商户信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("/Dxjd/Merchant/Add")]
    public async Task<XnRestfulResult<MarketStoreOutPut>> CreateMarketStore([FromBody] AddMarketStoreInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<MarketStoreOutPut>("/Market/Store/Create", input);
        return result;
    }

    /// <summary>
    /// 更新商户信息
    /// </summary>
    /// <param name="input">商户信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("/Dxjd/Market/Store/Update/Data")]
    public async Task<XnRestfulResult<object>> UpdateMarketStore([FromBody] UpdateMarketStoreInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Market/Store/Update/Data", input);
        return result;
    }

    /// <summary>
    /// 审核商户
    /// </summary>
    /// <param name="input">审核信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("/Dxjd/Merchant/Audit")]
    public async Task<XnRestfulResult<object>> AuditMerchant([FromBody] AuditMarketStoreInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Market/Store/Update/Audit", input);
        return result;
    }

    #endregion

    #region 资金账户相关

    /// <summary>
    /// 创建收款账户
    /// </summary>
    /// <param name="input">账户信息</param>
    /// <returns>创建结果</returns>
    [HttpPost("/Dxjd/Funds/Collection/Account/Create")]
    public async Task<XnRestfulResult<CreateCollectionAccountOutput>> CreateCollectionAccount([FromBody] CreateCollectionAccountInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<CreateCollectionAccountOutput>("/Agile/Finance/Account/Create/Collection", input);
        return result;
    }

    /// <summary>
    /// 查询账户余额
    /// </summary>
    /// <param name="input">查询参数</param>
    /// <returns>账户余额</returns>
    [HttpPost("/Dxjd/Funds/Account/Balance")]
    public async Task<XnRestfulResult<QueryAccountBalanceOutput>> QueryAccountBalance([FromBody] QueryAccountBalanceInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<QueryAccountBalanceOutput>("/Agile/Finance/Account/Query/Balance", input);
        return result;
    }

    /// <summary>
    /// 个人实名认证
    /// </summary>
    /// <param name="input">认证参数</param>
    /// <returns>认证结果</returns>
    [HttpPost("/Dxjd/Funds/RealName")]
    public async Task<XnRestfulResult<object>> SetRealName([FromBody] SetRealNameInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Agile/Finance/Account/Set/Real/Name", input);
        return result;
    }

    /// <summary>
    /// 手机号认证
    /// </summary>
    /// <param name="input">认证参数</param>
    /// <returns>认证结果</returns>
    [HttpPost("/Dxjd/Funds/PhoneAuth")]
    public async Task<XnRestfulResult<object>> SetPhoneAuth([FromBody] SetPhoneAuthInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Agile/Finance/Account/Set/Phone/Auth", input);
        return result;
    }

    /// <summary>
    /// 手机验证码确认
    /// </summary>
    /// <param name="input">验证码确认参数</param>
    /// <returns>确认结果</returns>
    [HttpPost("/Dxjd/Funds/PhoneSubmit")]
    public async Task<XnRestfulResult<object>> SetPhoneSubmit([FromBody] SetPhoneSubmitInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Agile/Finance/Account/Set/Phone/Submit", input);
        return result;
    }

    /// <summary>
    /// 电子合同签约
    /// </summary>
    /// <param name="input">签约参数</param>
    /// <returns>签约页面地址</returns>
    [HttpPost("/Dxjd/Funds/SignContract")]
    public async Task<XnRestfulResult<SignContractOutput>> SignContract([FromBody] SignContractInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<SignContractOutput>("/Agile/Finance/Account/Sign/Contract", input);
        return result;
    }

    /// <summary>
    /// 电子合同签约成功确认
    /// </summary>
    /// <param name="input">确认参数</param>
    /// <returns>确认结果</returns>
    [HttpPost("/Dxjd/Funds/SignSubmit")]
    public async Task<XnRestfulResult<object>> SignSubmit([FromBody] SignSubmitInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Agile/Finance/Account/Sign/Submit", input);
        return result;
    }

    /// <summary>
    /// 企业信息认证
    /// </summary>
    /// <param name="input">认证参数</param>
    /// <returns>认证结果</returns>
    [HttpPost("/Dxjd/Funds/CompanyAuth")]
    public async Task<XnRestfulResult<object>> SetCompanyAuth([FromBody] SetCompanyAuthInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Agile/Finance/Account/Set/Company/Auth", input);
        return result;
    }

    /// <summary>
    /// 个人绑定银行卡
    /// </summary>
    /// <param name="input">绑定参数</param>
    /// <returns>绑定结果</returns>
    [HttpPost("/Dxjd/Funds/BindCard")]
    public async Task<XnRestfulResult<object>> BindCard([FromBody] BindCardInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Agile/Finance/Account/Bind/Card", input);
        return result;
    }

    /// <summary>
    /// 账户提现申请
    /// </summary>
    /// <param name="input">提现参数</param>
    /// <returns>提现结果</returns>
    [HttpPost("/Dxjd/Funds/AccountWithdrawApply")]
    public async Task<XnRestfulResult<AccountWithdrawApplyOutput>> AccountWithdrawApply([FromBody] AccountWithdrawApplyInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<AccountWithdrawApplyOutput>("/Agile/Finance/Account/Withdraw/Apply", input);
        return result;
    }

    /// <summary>
    /// 提现流水单查询
    /// </summary>
    /// <param name="id">账户ID</param>
    /// <returns>提现流水信息</returns>
    [HttpGet("/Dxjd/Funds/Withdraw/Query/{id}")]
    public async Task<XnRestfulResult<WithdrawQueryOutput>> WithdrawQuery(string id)
    {
        var result = await _dxjdHttpClient.GetAsync<WithdrawQueryOutput>($"/Agile/Finance/Account/Withdraw/Query/{id}", new { Id = id });
        return result;
    }

    #endregion

    #region 商品相关

    /// <summary>
    /// 创建产品
    /// </summary>
    /// <param name="input">产品信息</param>
    /// <returns>产品ID</returns>
    [HttpPost("/Dxjd/Product/Create")]
    public async Task<XnRestfulResult<CreateProductOutput>> CreateProduct([FromBody] CreateProductInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<CreateProductOutput>("/Product/Create", input);
        return result;
    }

    /// <summary>
    /// 更新产品
    /// </summary>
    /// <param name="input">产品信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("/Dxjd/Product/Update/Data")]
    public async Task<XnRestfulResult<object>> UpdateProduct([FromBody] CreateProductInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Product/Update/Data", input);
        return result;
    }

    /// <summary>
    /// 查询产品详情
    /// </summary>
    /// <param name="id">产品ID</param>
    /// <returns>产品详情</returns>
    [HttpGet("/Dxjd/Product/Query/Data/{id}")]
    public async Task<XnRestfulResult<QueryProductDetailOutput>> QueryProductDetail(string id)
    {
        var result = await _dxjdHttpClient.GetAsync<QueryProductDetailOutput>($"/Product/Query/Data/{id}", new { Id = id });
        return result;
    }

    /// <summary>
    /// 创建基础商品
    /// </summary>
    /// <param name="input">商品信息</param>
    /// <returns>产品ID</returns>
    [HttpPost("/Dxjd/Goods/Create")]
    public async Task<XnRestfulResult<CreateGoodsOutput>> CreateGoods([FromBody] CreateGoodsInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<CreateGoodsOutput>("/Agile/Goods/Create", input);
        return result;
    }

    /// <summary>
    /// 更新基础商品
    /// </summary>
    /// <param name="input">商品信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("/Dxjd/Goods/Update/Data")]
    public async Task<XnRestfulResult<object>> UpdateGoods([FromBody] UpdateDxjdGoodsInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Agile/Goods/Update/Data", input);
        return result;
    }

    /// <summary>
    /// 查询基础商品详情
    /// </summary>
    /// <param name="id">商品ID</param>
    /// <returns>商品详情</returns>
    [HttpGet("/Dxjd/Goods/Query/Data/{id}")]
    public async Task<XnRestfulResult<QueryGoodsDetailOutput>> QueryGoodsDetail(string id)
    {
        var result = await _dxjdHttpClient.GetAsync<QueryGoodsDetailOutput>($"/Goods/Query/Data/{id}", new { Id = id });
        return result;
    }

    /// <summary>
    /// 修改基础商品上下架状态
    /// </summary>
    /// <param name="input">状态信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("/Dxjd/Goods/Update/Status")]
    public async Task<XnRestfulResult<object>> UpdateGoodsStatus([FromBody] UpdateGoodsStatusInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Goods/Update/Status", input);
        return result;
    }

    /// <summary>
    /// 创建商品渠道
    /// </summary>
    /// <param name="input">渠道信息</param>
    /// <returns>渠道ID</returns>
    [HttpPost("/Dxjd/Goods/Channel/Create")]
    public async Task<XnRestfulResult<CreateGoodsChannelOutput>> CreateGoodsChannel([FromBody] CreateGoodsChannelInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<CreateGoodsChannelOutput>("/Agile/Goods/Channel/Create", input);
        return result;
    }

    /// <summary>
    /// 更新商品渠道
    /// </summary>
    /// <param name="input">渠道信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("/Dxjd/Goods/Channel/Update/Data")]
    public async Task<XnRestfulResult<object>> UpdateGoodsChannel([FromBody] UpdateGoodsChannelInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Goods/Channel/Update/Data", input);
        return result;
    }

    /// <summary>
    /// 通过商户ID获取商品渠道
    /// </summary>
    /// <param name="input">商户信息</param>
    /// <returns>渠道列表</returns>
    [HttpPost("/Dxjd/Goods/Channel/Get/MarketStore")]
    public async Task<object> GetGoodsChannelByMerchant([FromBody] GetGoodsChannelInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<List<GoodsChannelItemOutput>>("/Agile/Goods/Channel/Get/MarketStore", input);
        return result;
    }

    /// <summary>
    /// 创建营销商品信息
    /// </summary>
    /// <param name="input">商品信息</param>
    /// <returns>商品ID</returns>
    [HttpPost("/Dxjd/Goods/Publish/Create")]
    public async Task<XnRestfulResult<CreateMarketingGoodsOutput>> CreateMarketingGoods([FromBody] CreateMarketingGoodsInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<CreateMarketingGoodsOutput>("/Agile/Goods/Publish/Create", input);
        return result;
    }

    /// <summary>
    /// 更新营销商品信息
    /// </summary>
    /// <param name="input">商品信息</param>
    /// <returns>商品ID</returns>
    [HttpPost("/Dxjd/Goods/Publish/Update/Data")]
    public async Task<XnRestfulResult<object>> UpdateMarketingGoods([FromBody] UpdateMarketingGoodsInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Goods/Publish/Update/Data", input);
        return result;
    }

    /// <summary>
    /// 创建营销商品分成信息
    /// </summary>
    /// <param name="input">分成信息</param>
    /// <returns>商品ID</returns>
    [HttpPost("/Dxjd/Goods/Publish/ShareBenefit/Create")]
    public async Task<XnRestfulResult<CreateMarketingGoodsShareOutput>> CreateMarketingGoodsShare([FromBody] CreateMarketingGoodsShareInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<CreateMarketingGoodsShareOutput>("/Agile/Goods/Publish/Normal/ShareBenefit/Create", input);
        return result;
    }

    /// <summary>
    /// 更新营销商品分成信息
    /// </summary>
    /// <param name="input">分成信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("/Dxjd/Goods/Publish/ShareBenefit/Update/Members")]
    public async Task<XnRestfulResult<object>> UpdateMarketingGoodsShare([FromBody] UpdateMarketingGoodsShareInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Agile/Goods/Publish/Normal/ShareBenefit/Update/Members", input);
        return result;
    }

    /// <summary>
    /// 查询营销商品分成信息
    /// </summary>
    /// <param name="id">商品ID</param>
    /// <returns>分成信息</returns>
    [HttpGet("/Dxjd/Goods/Publish/ShareBenefit/Query/Data/{id}")]
    public async Task<object> QueryMarketingGoodsShare(string id)
    {
        var result = await _dxjdHttpClient.GetAsync<QueryMarketingGoodsShareOutput>($"/Agile/Goods/Publish/Normal/ShareBenefit/Query/Data/{id}", new { Id = id });
        return result;
    }

    /// <summary>
    /// 查询营销商品详情
    /// </summary>
    /// <param name="id">商品ID</param>
    /// <returns>商品详情</returns>
    [HttpGet("/Dxjd/Goods/Publish/Query/Data/{id}")]
    public async Task<object> QueryMarketingGoodsDetail(string id)
    {
        var result = await _dxjdHttpClient.GetAsync<QueryMarketingGoodsDetailOutput>($"/Goods/Publish/Query/Data/{id}", new { Id = id });
        return result;
    }

    /// <summary>
    /// 修改营销商品上下架状态
    /// </summary>
    /// <param name="input">状态信息</param>
    /// <returns>操作结果</returns>
    [HttpPost("/Dxjd/Goods/Publish/Update/Status")]
    public async Task<XnRestfulResult<object>> UpdateMarketingGoodsStatus([FromBody] UpdateGoodsStatusInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<object>("/Agile/Goods/Publish/Update/Status", input);
        return result;
    }

    #endregion

    #region 支付类

    /// <summary>
    /// 创建预订单
    /// </summary>
    /// <param name="input">订单信息</param>
    /// <returns>订单ID</returns>
    [HttpPost("/Dxjd/Pay/Ready/Order/Create")]
    public async Task<XnRestfulResult<CreatePreOrderOutput>> CreatePreOrder([FromBody] CreatePreOrderInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<CreatePreOrderOutput>("/User/Pay/Ready/Order/Create", input);
        return result;
    }

    /// <summary>
    /// 申请微信H5支付参数
    /// </summary>
    /// <param name="input">支付参数</param>
    /// <returns>支付信息</returns>
    [HttpPost("/Dxjd/Pay/Mainstream/H5/Pay/Apply")]
    public async Task<XnRestfulResult<ApplyWechatH5PayOutput>> ApplyWechatH5Pay([FromBody] ApplyWechatH5PayInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<ApplyWechatH5PayOutput>("/User/Pay/Mainstream/H5/Pay/Apply", input);
        return result;
    }

    /// <summary>
    /// 申请支付宝H5支付参数
    /// </summary>
    /// <param name="input">支付参数</param>
    /// <returns>支付信息</returns>
    [HttpPost("/Dxjd/Pay/Mainstream/Alipay/H5/Pay/Apply")]
    public async Task<XnRestfulResult<ApplyAlipayH5PayOutput>> ApplyAlipayH5Pay([FromBody] ApplyAlipayH5PayInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<ApplyAlipayH5PayOutput>("/User/Pay/Mainstream/Alipay/H5/Pay/Apply", input);
        return result;
    }

    /// <summary>
    /// 申请微信Native支付参数
    /// </summary>
    /// <param name="input">支付参数</param>
    /// <returns>支付信息</returns>
    [HttpPost("/Dxjd/Pay/Mainstream/Native/Pay/Apply")]
    public async Task<object> ApplyWechatNativePay([FromBody] ApplyWechatNativePayInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<ApplyWechatNativePayOutput>("/User/Pay/Mainstream/Native/Pay/Apply", input);
        return result;
    }

    #endregion

    #region 订单类

    /// <summary>
    /// 查询订单列表（分页）
    /// </summary>
    /// <param name="input">查询参数</param>
    /// <returns>订单列表</returns>
    [HttpPost("/Dxjd/Order/List/Query")]
    public async Task<dynamic> QueryOrderList([FromBody] QueryOrderListInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<dynamic>("/User/Pay/Order/List/Query", input);
        return result;
    }

    /// <summary>
    /// 订单申请退款（主流接口）
    /// </summary>
    /// <param name="input">退款参数</param>
    /// <returns>退款流水号</returns>
    [HttpPost("/Dxjd/Order/Refund/Mainstream/Apply")]
    public async Task<XnRestfulResult<OrderRefundApplyMainstreamOutput>> OrderRefundApplyMainstream([FromBody] OrderRefundApplyMainstreamInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<OrderRefundApplyMainstreamOutput>("/Agile/Refund/Order/Mainstream/Apply", input);
        return result;
    }

    /// <summary>
    /// 退款流水查询（主流接口）
    /// </summary>
    /// <param name="id">退款流水号</param>
    /// <returns>退款流水信息</returns>
    [HttpGet("/Dxjd/Order/Refund/Mainstream/Query/{id}")]
    public async Task<XnRestfulResult<RefundQueryOutput>> RefundQueryMainstream(string id)
    {
        var result = await _dxjdHttpClient.GetAsync<RefundQueryOutput>($"/Agile/Refund/Order/Mainstream/Query/{id}", new { Id = id });
        return result;
    }

    /// <summary>
    /// 查询订单列表（分页）
    /// </summary>
    /// <param name="input">查询参数</param>
    /// <returns>订单列表</returns>
    [HttpPost("/Dxjd/Sales/Order/Query/List/Block")]
    public async Task<XnRestfulResult<QueryOrderListOutput>> QuerySalesOrderList([FromBody] QueryOrderListInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<QueryOrderListOutput>("/Sales/Order/Query/List/Block", input);
        return result;
    }

    #endregion
}