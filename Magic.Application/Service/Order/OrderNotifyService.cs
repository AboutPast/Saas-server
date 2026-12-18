using Magic.Application.Entity;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.Order.Dto;
using Magic.Core.SqlSugar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace Magic.Application.Service.Order
{
    [ApiDescriptionSettings("Application", Name = "Order")]
    public class OrderNotifyService : IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<Entity.Order> _orderRep;
        private readonly SqlSugarRepository<Entity.Product> _productRep;
        private readonly ILogger<OrderService> _logger;
        private readonly IHubContext<DeviceHub> _hubContext;

        public OrderNotifyService(SqlSugarRepository<Entity.Order> orderRep,
            SqlSugarRepository<Entity.Product> productRep,
            IHubContext<DeviceHub> hubContext,
            ILogger<OrderService> logger)
        {
            _orderRep = orderRep;
            _logger = logger;
            _productRep = productRep;
            _hubContext = hubContext;
        }

        [HttpPost("/order/payNotify")]
        [AllowAnonymous]
        public async Task PayNotify(PaymentCallbackModel input)
        {
            if (input.Status == "SUCCESS" && input.Result == 1)
            {
                _logger.LogInformation("支付回调 {0}", JSON.Serialize(input));
                var order = await _orderRep.FirstOrDefaultAsync(o => o.Id == input.OrderId);

                if (order == null)
                {
                    return;
                }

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
                    if (orderResult.Data.Total == 0)
                    {
                        _logger.LogWarning("资金系统未找到订单 {0}", JSON.Serialize(order));
                    }
                    else
                    {
                        var zjOrder = orderResult.Data.Rows[0];

                        if (order.Status != zjOrder.Status)
                        {
                            order.Status = zjOrder.Status;
                            order.PayAmount = zjOrder.PayAmount;
                            order.PayChannel = zjOrder.PayChannel;
                            order.PayTime = zjOrder.PayTicks.ToDateTime();
                            order.UpdatedTime = DateTime.Now;
                            await _orderRep.UpdateAsync(order);
                        }
                    }
                }
                else
                {
                    _logger.LogError("查询订单失败 {0} {1}", orderResult.Message, JSON.Serialize(order));
                }

                await _orderRep.AsUpdateable().Where(o => o.Id == input.OrderId).SetColumns(o => new Entity.Order
                {
                    Status = 1,
                    PayTime = DateTime.Now,
                    //PayAmount = 3,
                    //PayApplySerial = ""
                }).ExecuteCommandAsync();

                var products = await _productRep.AsQueryable()
                    .InnerJoin<BaseGoodsProduct>((p, bgp) => bgp.ProductId == p.Id)
                    .Where((p, bgp) => bgp.BaseGoodsId == order.BaseGoodsId && p.Type == 1).ToListAsync();

                if (products.Count > 0)
                {
                    int trainMinute;

                    if (products.Any(o => o.UseModel == ProductTypeEnum.Permanent))
                    {
                        trainMinute = int.MaxValue;
                    }
                    else
                    {
                        trainMinute = products.Where(o => o.UseModel == ProductTypeEnum.Duration).Sum(o => o.UseValue);
                    }

                    var tdb = SqlSugarFactory.GetClient(nameof(Student), order.TenantId);
                    var student = await tdb.Updateable<Entity.Student.Student>().SetColumns(o => new Entity.Student.Student
                    {
                        TrainLeftMinute = o.TrainLeftMinute + trainMinute
                    }).Where(o => o.Id == order.CreatedUserId).ExecuteReturnEntityAsync();

                    if (student == null)
                    {
                        _logger.LogWarning("不存在此学员 {0}", JSON.Serialize(order));
                        return;
                    }
                    
                    await tdb.Insertable(new TrainTimeLog
                    {
                        AddMinute = trainMinute,
                        StudentId = student.Id,
                        TrainLeftMinute = student.TrainLeftMinute,
                        Remark = "充值训练时长",
                        TenantId = order.TenantId,
                        CreatedTime = DateTime.Now,
                        CreatedUserId = order.CreatedUserId,
                        CreatedUserName = order.CreatedUserName,
                        CreateOrgId = order.CreateOrgId
                    }).ExecuteCommandAsync();

                    await _hubContext.Clients.Group(order.DeviceId.ToString()).SendAsync("AddTrainTime", student);
                }
            }
            else
            {
                _logger.LogWarning("支付回调失败 {0}", JSON.Serialize(input));
            }
        }
    }
}
