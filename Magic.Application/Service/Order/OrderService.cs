using Hangfire;
using Magic.Application.Entity;
using Magic.Application.Plugins.Dxjd;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.Order.Dto;
using Magic.Core.SqlSugar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.Order
{
    [ApiDescriptionSettings("Application", Name = "Order")]
    public class OrderService : IOrderService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<Entity.Order> _orderRep;
        private readonly IDxjdFundsApi _dxjdFundsApi;
        private readonly ILogger<OrderService> _logger;
        private readonly SqlSugarRepository<Entity.Product> _productRep;
        private readonly IHubContext<DeviceHub> _hubContext;
        private readonly SqlSugarRepository<AgentTenant> _agentTenantRep;

        public OrderService(SqlSugarRepository<Entity.Order> orderRep,
            IDxjdFundsApi dxjdFundsApi,
            SqlSugarRepository<Entity.Product> productRep,
            SqlSugarRepository<AgentTenant> agentTenantRep,
            IHubContext<DeviceHub> hubContext,
            ILogger<OrderService> logger)
        {
            _orderRep = orderRep;
            _dxjdFundsApi = dxjdFundsApi;
            _logger = logger;
            _productRep = productRep;
            _hubContext = hubContext;
            _agentTenantRep = agentTenantRep;
        }

        [HttpGet("/order/get")]
        [StudentApi]
        public async Task<dynamic> GetOrderAsync([FromQuery] GetOrderInput input)
        {
            var loginUser = UserManager.GetLoginUser();
            var query = _orderRep.Queryable;

            switch (loginUser.AdminType)
            {
                case AdminType.None:
                    input.TenantId = loginUser.TenantId;
                    break;
                case AdminType.Student:
                    input.UserPhone = loginUser.Account;
                    break;
                case AdminType.Agent:

                    if (input.TenantId > 0)
                    {

                    }
                    else
                    {
                        query = query.InnerJoin<AgentTenant>((u, o) => o.TenantId == u.TenantId)
                .Where((u, o) => o.UserId == loginUser.UserId);//代理只能看他代理驾校的订单
                    }

                    break;
                default:
                    break;
            }

            var orders = await query
                .WhereIF(!string.IsNullOrEmpty(input.GoodsName), u => u.GoodsName.Contains(input.GoodsName))
                .WhereIF(!string.IsNullOrEmpty(input.BaseGoodsId), u => u.BaseGoodsId == input.BaseGoodsId)
                .WhereIF(!string.IsNullOrEmpty(input.UserName), u => u.UserName.Contains(input.UserName))
                .WhereIF(!string.IsNullOrEmpty(input.UserPhone), u => u.UserPhone == input.UserPhone)
                .WhereIF(input.Status != null, u => u.Status == input.Status)
                .WhereIF(input.TenantId != null, u => u.TenantId == input.TenantId)
                .WhereIF(input.NotTest, u => u.Amount > 500) //只统计大于5元的订单，排除测试订单
                .WhereIF(input.RefundStatus > 0, u => u.RefundStatus == input.RefundStatus)
                .WhereIF(!string.IsNullOrEmpty(input.PayChannel), u => u.PayChannel == input.PayChannel)
                .WhereIF(!string.IsNullOrEmpty(input.CredentialSource), u => u.CredentialSource == input.CredentialSource)
                .WhereIF(!input.CreateDate.IsNullOrZero(), u => u.CreatedTime >= input.CreateDate.Value.Date)
                .WhereIF(!input.EndDate.IsNullOrZero(), u => u.CreatedTime < input.EndDate.Value.Date.AddDays(1))
                .OrderByDescending(u => u.CreatedTime)
                //.Select(u => new OrderOutput
                //{
                //    Id = u.Id,
                //    OrderNo = u.OrderNo,
                //    ChannelId = u.ChannelId,
                //    ChannelName = u.ChannelName,
                //    ProductId = u.ProductId,
                //    ProductName = u.ProductName,
                //    UserId = u.UserId,
                //    UserName = u.UserName,
                //    OrderAmount = u.OrderAmount,
                //    PayAmount = u.PayAmount,
                //    OrderStatus = u.OrderStatus,
                //    //OrderStatusText = u.OrderStatus.GetDescription(),
                //    PayType = u.PayType,
                //    //PayTypeText = u.PayType.GetDescription(),
                //    PayTime = u.PayTime,
                //    Remark = u.Remark,
                //    CreatedTime = u.CreatedTime,
                //    UpdatedTime = u.UpdatedTime
                //})
                .ToPagedListAsync(input.PageNo, input.PageSize);


            foreach (var order in orders.Items)
            {
                await CheckStatus(order);
            }

            return orders.XnPagedResult();
        }

        [HttpPost("/order/getStats")]
        public async Task<dynamic> GetOrderStats(GetOrderStatsInput input)
        {
            var query = _orderRep.Queryable;
            var baseDate = new DateTime(2026, 1, 1);

            var lst = await query
                //.WhereIF(!string.IsNullOrEmpty(input.GoodsName), u => u.GoodsName.Contains(input.GoodsName))
                //.WhereIF(!string.IsNullOrEmpty(input.UserName), u => u.UserName.Contains(input.UserName))
                //.WhereIF(!string.IsNullOrEmpty(input.UserPhone), u => u.UserPhone == input.UserPhone)
                .WhereIF(input.Status != null, u => u.Status == input.Status)
                .WhereIF(input.BaseGoodsIds?.Count > 0, u => input.BaseGoodsIds.Contains(u.BaseGoodsId))
                .Where(u => input.TenantIds.Contains(u.TenantId.Value))
                .WhereIF(input.NotTest, u => u.Amount > 500) //只统计大于5元的订单，排除测试订单
                //.WhereIF(input.RefundStatus > 0, u => u.RefundStatus == input.RefundStatus)
                //.WhereIF(!string.IsNullOrEmpty(input.PayChannel), u => u.PayChannel == input.PayChannel)
                //.WhereIF(!string.IsNullOrEmpty(input.CredentialSource), u => u.CredentialSource == input.CredentialSource)
                .WhereIF(!input.CreateDate.IsNullOrZero(), u => u.CreatedTime >= input.CreateDate.Value.Date)
                .WhereIF(!input.EndDate.IsNullOrZero(), u => u.CreatedTime < input.EndDate.Value.Date.AddDays(1))
                //    UserName = u.UserName,
                .GroupBy(u => new
                {
                    u.TenantId,
                    Days = SqlFunc.DateDiff(DateType.Day, baseDate, u.CreatedTime.Value)
                })
                .Select(u => new
                {
                    u.TenantId,
                    Days = SqlFunc.DateDiff(DateType.Day, baseDate, u.CreatedTime.Value),
                    Count = SqlFunc.AggregateCount(u.Id),
                    PayAmount = SqlFunc.AggregateSum(u.PayAmount)
                })
                .ToListAsync();

            return lst.OrderByDescending(o => o.Days).Select(o => new
            {
                o.TenantId,
                o.Count,
                Date = baseDate.AddDays(o.Days).ToString(CommonConst.DateFormat),
                o.PayAmount
            }).ToList();
        }

        [HttpPost("/order/add")]
        [StudentApi]
        public async Task<Entity.Order> AddOrderAsync(AddOrderInput input)
        {
            var goodsRep = App.GetService<SqlSugarRepository<Goods>>();
            var goods = goodsRep.Single(input.GoodsId);

            if (goods == null || goods.Status == GoodsStatusEnum.OffShelf)
            {
                throw Oops.Bah("商品不存在或已下架");
            }

            var loginUser = UserManager.GetLoginUser();

            var cinput = new CreatePreOrderInput
            {
                CallBackUrl = CommonConst.ApiHost + "/order/payNotify",
                CredentialSource = input.CredentialSource,
                PayChannel = input.PayChannel,
                GoodsPublish = input.GoodsId,
                LinkBusiness = loginUser.TenantId.ToString(),
                LinkBusinessName = loginUser.TenantName,
                User = loginUser.UserId.ToString(),
                UserName = loginUser.Name,
                UserPhone = loginUser.Account
            };
            var result = await _dxjdFundsApi.CreatePreOrder(cinput);

            if (!result.Success)
            {
                _logger.LogError("添加订单失败 {0} {1}", result.Message, JSON.Serialize(cinput));
                throw Oops.Bah("添加订单失败 {0}", result.Message);
            }

            var order = cinput.Adapt<Entity.Order>();
            order.Id = result.Data.Id;
            order.Amount = goods.Price;
            order.GoodsId = goods.Id;
            order.GoodsName = goods.GoodsName;
            order.BaseGoodsId = goods.BaseGoodsId;
            order.Ip = App.HttpContext.GetRemoteIpAddressToIPv4();
            order.DeviceId = loginUser.DeviceId;
            await _orderRep.InsertAsync(order);
            return order;
        }

        /// <summary>
        /// 申请支付宝H5支付参数
        /// </summary>
        /// <param name="input">支付参数</param>
        /// <returns>支付信息</returns>
        [HttpPost("/order/alipay")]
        [StudentApi]
        public async Task<ApplyAlipayH5PayOutput> ApplyAlipay([FromBody] ApplyAlipayH5PayInput input)
        {
            var result = await _dxjdFundsApi.ApplyAlipayH5Pay(input);

            if (!result.Success)
            {
                _logger.LogError("申请支付宝H5支付参数失败 {0} {1}", result.Message, JSON.Serialize(input));
                throw Oops.Bah("申请支付宝H5支付参数失败 {0}", result.Message);
            }

            BackgroundJob.Schedule(() => CheckOrder(input.OrderId), TimeSpan.FromMinutes(1));
            return result.Data;
        }

        ///// <summary>
        ///// 申请微信H5支付参数
        ///// </summary>
        ///// <param name="input">支付参数</param>
        ///// <returns>支付信息</returns>
        //[HttpPost("/order/wechatH5Pay")]
        //[StudentApi]
        //public async Task<ApplyWechatH5PayOutput> WechatH5Pay([FromBody] ApplyWechatH5PayInput input)
        //{
        //    var result = await _dxjdFundsApi.ApplyWechatH5Pay(input);

        //    if (!result.Success)
        //    {
        //        _logger.LogError("申请微信H5支付参数失败 {0} {1}", result.Message, JSON.Serialize(input));
        //        throw Oops.Bah("申请微信H5支付参数失败 {0}", result.Message);
        //    }

        //    BackgroundJob.Schedule(() => CheckOrder(input.OrderId), TimeSpan.FromMinutes(1));
        //    return result.Data;
        //}

        /// <summary>
        /// H5获得微信code后重定向到微信支付链接
        /// </summary>
        /// <param name="code"></param>
        /// <param name="st"></param>
        /// <returns></returns>
        [HttpGet("/order/wechatCallback")]
        [AllowAnonymous]
        public async Task WechatCallback([Required] string code, [Required] string st)
        {
            //_logger.LogDebug("wechatCallback {0} {1}", code, st);
            var sp = st.Split(',');
            var order = await _orderRep.SingleAsync(o => o.Id == sp[0]);
            var backUrl = sp[1];

            if (order != null)
            {
                var result = await _dxjdFundsApi.ApplyWechatH5Pay(new ApplyWechatH5PayInput
                {
                    Code = code,
                    FrontUrl = backUrl,
                    OrderId = order.Id
                });

                if (!result.Success)
                {
                    _logger.LogError("申请微信H5支付参数失败 {0} {1}", result.Message, JSON.Serialize(order));
                }
                else
                {
                    backUrl = result.Data.PayInfo;
                    BackgroundJob.Schedule(() => CheckOrder(order.Id), TimeSpan.FromMinutes(1));
                }
            }

            App.HttpContext.Response.Redirect(backUrl, false);
        }

        /// <summary>
        /// 订单申请退款
        /// </summary>
        /// <param name="input">退款参数</param>
        /// <returns>退款流水号</returns>
        [HttpPost("/order/applyRefund")]
        [StudentApi]
        public async Task ApplyRefund([FromBody] OrderRefundApplyMainstreamInput input)
        {
            var order = await CheckRefund(input);
            order.RefundReason = input.Memo;
            order.ApplyRefundTime = DateTime.Now;
            order.RefundStatus = 1;
            await _orderRep.UpdateAsync(order);
        }

        /// <summary>
        /// 订单退款
        /// </summary>
        /// <param name="input">退款参数</param>
        /// <returns>退款流水号</returns>
        [HttpPost("/order/refund")]
        public async Task Refund([FromBody] OrderRefundApplyMainstreamInput input)
        {
            var order = await CheckRefund(input);

            var result = await _dxjdFundsApi.OrderRefundApplyMainstream(input);

            if (!result.Success)
            {
                _logger.LogError("申请退款失败 {0} {1}", result.Message, JSON.Serialize(input));
                throw Oops.Bah("申请退款失败 {0}", result.Message);
            }

            if (order.ApplyRefundTime == null) //主动退款
            {
                order.RefundReason = input.Memo;
                order.ApplyRefundTime = DateTime.Now;
            }
            else //审核同意退款
            {
                order.RefundReason = $"{order.RefundReason}  审核结果：{input.Memo}";
            }

            order.RefundStatus = 5;
            order.RefundSerial = result.Data.RefundSerial;
            await _orderRep.UpdateAsync(order);
            BackgroundJob.Schedule(() => CheckOrder(order.Id), TimeSpan.FromMinutes(1));
        }

        public async Task CheckOrder(string orderId)
        {
            var order = _orderRep.Single(orderId);

            if (order == null || order.Status != 0 && order.RefundStatus != 5)
            {
                return;
            }

            await CheckStatus(order);

            if (order.Status == 0 || order.RefundStatus == 5)
            {
                //每隔10秒主动拉取订单状态
                BackgroundJob.Schedule(() => CheckOrder(order.Id), TimeSpan.FromSeconds(10));
            }
        }

        /// <summary>
        /// 申请退款和执行退款之前检查能否退款
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private async Task<Entity.Order> CheckRefund(OrderRefundApplyMainstreamInput input)
        {
            var order = _orderRep.Single(input.OrderId);

            if (order == null)
            {
                throw Oops.Bah("不存在此订单");
            }

            switch (order.Status)
            {
                case 0:
                case 2:
                case 5:
                    throw Oops.Bah("此订单无法退款");
                case 4:
                    throw Oops.Bah("此订单已退款");
                case 3: //退款中
                    await CheckStatus(order);

                    switch (order.RefundStatus)
                    {
                        case 2:
                            throw Oops.Bah("此订单已退款");
                        case 3:
                            throw Oops.Bah("此订单退款失败，若需退款请到APP内的投诉建议里申请");
                        case 4:
                            throw Oops.Bah("此订单已拒绝退款，若需退款请到APP内的投诉建议里申请");
                        case 5:
                            throw Oops.Bah("此订单退款中，请稍后再试");
                    }

                    break;
                case 1:
                    switch (order.RefundStatus)
                    {
                        case 3:
                            throw Oops.Bah("此订单退款失败，若需退款请到APP内的投诉建议里申请");
                        case 4:
                            throw Oops.Bah("此订单已拒绝退款，若需退款请到APP内的投诉建议里申请");
                    }
                    break;
            }

            return order;
        }

        /// <summary>
        /// 拒绝退款申请
        /// </summary>
        /// <param name="input">拒绝退款参数</param>
        /// <returns>退款流水号</returns>
        [HttpPost("/order/refuseRefund")]
        public async Task RefuseRefund([FromBody] OrderRefundApplyMainstreamInput input)
        {
            var order = _orderRep.Single(input.OrderId);

            if (order == null)
            {
                throw Oops.Bah("不存在此订单");
            }

            if (order.Status != 1)
            {
                throw Oops.Bah("仅已支付订单才能调此接口");
            }

            order.RefundMessage = input.Memo;
            order.RefundStatus = 4;
            await _orderRep.UpdateAsync(order);
        }

        [HttpPost("/order/delete")]
        [StudentApi]
        public async Task DeleteOrderAsync(DeleteOrderInput input)
        {
            var order = await _orderRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            if (order == null) throw Oops.Bah("订单记录不存在");
            var loginUser = UserManager.GetLoginUser();

            if (loginUser.IsStudent && order.UserPhone != loginUser.Account)
            {
                throw Oops.Bah("只能删除自己的订单");
            }

            await _orderRep.DeleteAsync(order);
        }

        [HttpGet("/order/detail/{id}")]
        [StudentApi]
        public async Task<dynamic> OrderDetailAsync(string id)
        {
            var order = await _orderRep.Context.Queryable<Entity.Order>()
                .Where(u => u.Id == id)
                //.Select<OrderOutput>()
                .FirstAsync();
            return order;
        }

        //[HttpPost("/order/update")]
        //public async Task UpdateOrderAsync(UpdateOrderInput input)
        //{
        //    var num = await _orderRep.AsUpdateable()
        //        .SetColumns(u => u.OrderNo == input.OrderNo)
        //        .SetColumns(u => u.ChannelId == input.ChannelId)
        //        .SetColumns(u => u.ChannelName == input.ChannelName)
        //        .SetColumns(u => u.ProductId == input.ProductId)
        //        .SetColumns(u => u.ProductName == input.ProductName)
        //        .SetColumns(u => u.UserId == input.UserId)
        //        .SetColumns(u => u.UserName == input.UserName)
        //        .SetColumns(u => u.OrderAmount == input.OrderAmount)
        //        .SetColumns(u => u.PayAmount == input.PayAmount)
        //        .SetColumns(u => u.OrderStatus == input.OrderStatus)
        //        .SetColumns(u => u.PayType == input.PayType)
        //        .SetColumns(u => u.PayTime == input.PayTime)
        //        .SetColumns(u => u.Remark == input.Remark)
        //        .Where(u => u.Id == input.Id)
        //        .ExecuteCommandAsync();
        //    if (num == 0) throw Oops.Bah("更新失败");
        //}

        [HttpPost("/order/payNotify")]
        [AllowAnonymous]
        public async Task PayNotify(PaymentCallbackModel input)
        {
            if (input.Status == "SUCCESS" && input.Result == 1)
            {
                var order = await _orderRep.FirstOrDefaultAsync(o => o.Id == input.OrderId);

                if (order == null)
                {
                    return;
                }

                _logger.LogInformation("支付回调 {0} {1}", JSON.Serialize(input), JSON.Serialize(order));
                await CheckStatus(order);
            }
            else
            {
                _logger.LogWarning("支付回调失败 {0}", JSON.Serialize(input));
            }
        }

        /// <summary>
        /// 去资金系统检查订单状态是否更改
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task CheckStatus(Entity.Order order)
        {
            switch (order.Status)
            {
                case 0:
                    var orderResult = await _dxjdFundsApi.QuerySalesOrderList(new QueryOrderListInput
                    {
                        Count = 1,
                        Index = 1,
                        Queries = new OrderQueryFilter
                        {
                            Ids = new[] { order.Id }
                        }
                    });

                    if (orderResult.Success)
                    {
                        if (orderResult.Data.Rows == 0)
                        {
                            _logger.LogWarning("资金系统未找到订单 {0}", JSON.Serialize(order));
                        }
                        else
                        {
                            var zjOrder = orderResult.Data.List[0];

                            if (zjOrder.Status == 0 && order.CreatedTime.Value.AddMinutes(10) < DateTime.Now)
                            {
                                zjOrder.Status = 5;//10分钟未支付则取消订单
                            }
                            else if (order.Status == zjOrder.Status)
                            {
                                return;
                            }

                            if (zjOrder.Status == 1)
                            {
                                var products = await _productRep.Queryable
                .InnerJoin<BaseGoodsProduct>((p, bgp) => bgp.ProductId == p.Id)
                .Where((p, bgp) => bgp.BaseGoodsId == order.BaseGoodsId && p.Type == 1).ToListAsync();

                                if (products.Count > 0)
                                {
                                    var tdb = SqlSugarFactory.GetClient(nameof(Student), order.TenantId);
                                    var student = await tdb.Queryable<Entity.Student.Student>().SingleAsync(o => o.Id == order.CreatedUserId);

                                    if (student == null)
                                    {
                                        _logger.LogWarning("不存在此学员 {0}", JSON.Serialize(order));
                                        return;
                                    }

                                    if (products.Any(o => o.UseModel == ProductTypeEnum.Permanent))
                                    {
                                        order.TrainMinute = student.TrainLeftMinute = -1;
                                    }
                                    else
                                    {
                                        order.TrainMinute = products.Where(o => o.UseModel == ProductTypeEnum.Duration).Sum(o => o.UseValue);

                                        if (student.TrainLeftMinute > -1)
                                        {
                                            student.TrainLeftMinute += order.TrainMinute.Value;
                                            await tdb.Queryable<Entity.Student.Student>().Context.Updateable<Entity.Student.Student>()
                                                .Where(o => o.Id == student.Id)
                                                .SetColumns(o => new Entity.Student.Student
                                                {
                                                    TrainLeftMinute = o.TrainLeftMinute + order.TrainMinute.Value
                                                })
                                                .ExecuteCommandAsync();
                                        }
                                    }

                                    await tdb.Insertable(new TrainTimeLog
                                    {
                                        AddMinute = student.TrainLeftMinute == -1 ? 0 : order.TrainMinute.Value,
                                        StudentId = student.Id,
                                        TrainLeftMinute = student.TrainLeftMinute,
                                        Remark = student.TrainLeftMinute == -1 ? "充值无限制模拟训练" : "充值训练时长",
                                        TenantId = order.TenantId,
                                        CreatedTime = DateTime.Now,
                                        CreatedUserId = order.CreatedUserId,
                                        CreatedUserName = order.CreatedUserName,
                                        CreateOrgId = order.CreateOrgId,
                                        DeviceId = order.DeviceId
                                    }).ExecuteCommandAsync();

                                    _logger.LogDebug("AddTrainTime{0}分钟{1}元 {2} {3}", order.TrainMinute, order.Amount /100, JSON.Serialize(student), order.DeviceId);

                                    var loginStudent = await tdb.Queryable<Entity.Device.Device>().Where(o => o.Id == order.DeviceId).Select(o => o.LoginStudent).FirstAsync();

                                    if (loginStudent == order.CreatedUserName)
                                    {
                                        await _hubContext.Clients.Group(order.DeviceId.ToString()).SendAsync("AddTrainTime", student, order.TrainMinute);
                                    }
                                }
                                else
                                {
                                    _logger.LogWarning("未找到基础商品{0}", JSON.Serialize(order));
                                }
                            }

                            order.Status = zjOrder.Status;
                            order.PayAmount = zjOrder.PayAmount;
                            order.PayChannel = zjOrder.PayChannel;
                            order.PayTime = zjOrder.PayTicks.ToDateTime();
                            order.UpdatedTime = DateTime.Now;
                            await _orderRep.UpdateAsync(order);
                        }
                    }
                    else
                    {
                        _logger.LogError("查询订单失败 {0} {1}", orderResult.Message, JSON.Serialize(order));
                    }

                    break;
                case 1:

                    switch (order.RefundStatus)
                    {
                        case 1:
                        case 5:
                            var result = await _dxjdFundsApi.RefundQueryMainstream(order.RefundSerial);

                            if (result.Success && result.Data != null)
                            {
                                switch (result.Data.RefundStatus)
                                {
                                    case 2:
                                        order.Status = 4;
                                        var refundTime = result.Data.RefundTime.Value;

                                        if (refundTime == 0)
                                        {
                                            refundTime = result.Data.UpdateTime.Value;
                                        }

                                        order.RefundTime = refundTime.ToDateTime();
                                        var tdb = SqlSugarFactory.GetClient(nameof(Student), order.TenantId);

                                        if (order.TrainMinute == -1)
                                        {
                                            await tdb.Updateable<Entity.Student.Student>().SetColumns(o => new Entity.Student.Student
                                            {
                                                TrainLeftMinute = 0
                                            }).Where(o => o.Id == order.CreatedUserId).ExecuteCommandAsync();

                                            await tdb.Insertable(new TrainTimeLog
                                            {
                                                AddMinute = 0,
                                                StudentId = order.CreatedUserId.Value,
                                                TrainLeftMinute = 0,
                                                Remark = "退款扣除训练时长",
                                                TenantId = order.TenantId,
                                                CreatedTime = DateTime.Now,
                                                CreatedUserId = order.CreatedUserId,
                                                CreatedUserName = order.CreatedUserName,
                                                CreateOrgId = order.CreateOrgId,
                                                DeviceId = order.DeviceId
                                            }).ExecuteCommandAsync();
                                        }
                                        else
                                        {
                                            var trainLeftMinute = await tdb.Queryable<Entity.Student.Student>().Where(o => o.Id == order.CreatedUserId).Select(o => o.TrainLeftMinute).FirstAsync();

                                            if (trainLeftMinute > 0)
                                            {
                                                int subMinute;

                                                if (trainLeftMinute < order.TrainMinute)
                                                {
                                                    subMinute = trainLeftMinute;
                                                }
                                                else
                                                {
                                                    subMinute = order.TrainMinute.Value;
                                                }

                                                var student = await tdb.Updateable<Entity.Student.Student>().SetColumns(o => new Entity.Student.Student
                                                {
                                                    TrainLeftMinute = o.TrainLeftMinute - subMinute
                                                }).Where(o => o.Id == order.CreatedUserId).ExecuteReturnEntityAsync();

                                                if (student == null)
                                                {
                                                    _logger.LogWarning("不存在此学员 {0}", JSON.Serialize(order));
                                                    return;
                                                }

                                                await tdb.Insertable(new TrainTimeLog
                                                {
                                                    AddMinute = -subMinute,
                                                    StudentId = student.Id,
                                                    TrainLeftMinute = student.TrainLeftMinute,
                                                    Remark = "退款扣除训练时长",
                                                    TenantId = order.TenantId,
                                                    CreatedTime = DateTime.Now,
                                                    CreatedUserId = order.CreatedUserId,
                                                    CreatedUserName = order.CreatedUserName,
                                                    CreateOrgId = order.CreateOrgId,
                                                    DeviceId = order.DeviceId
                                                }).ExecuteCommandAsync();
                                            }
                                        }
                                        break;
                                    case 3:
                                    case 4:
                                        order.Status = 1;
                                        order.RefundMessage = result.Data.RefundMessage;
                                        break;
                                    default:
                                        return;
                                }

                                order.RefundStatus = result.Data.RefundStatus;
                                await _orderRep.UpdateAsync(order);
                            }
                            else
                            {
                                _logger.LogError("查询退款失败 {0} {1}", result.Message, JSON.Serialize(order));
                            }
                            break;
                    }

                    break;
            }
        }
    }
}