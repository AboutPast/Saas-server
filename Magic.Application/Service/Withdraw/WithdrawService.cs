using Magic.Application.Entity;
using Magic.Application.Plugins.Dxjd;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.Merchant;
using Magic.Application.Service.Merchant.Dto;
using Microsoft.Extensions.Logging;

namespace Magic.Application.Service.Withdraws
{
    /// <summary>
    /// 提现记录管理
    /// </summary>
    [ApiDescriptionSettings("Application", Name = "Withdraw")]
    public class WithdrawService : IWithdrawService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<Withdraw> _withdrawRep;
        private readonly IMerchantService _merchantService;
        private readonly IDxjdFundsApi _dxjdFundsApi;
        private readonly ILogger<WithdrawService> _logger;

        public WithdrawService(SqlSugarRepository<Withdraw> withdrawRep,
            IMerchantService merchantService,
            IDxjdFundsApi dxjdFundsApi,
            ILogger<WithdrawService> logger
            )
        {
            _withdrawRep = withdrawRep;
            _merchantService = merchantService;
            _dxjdFundsApi = dxjdFundsApi;
            _logger = logger;
        }

        /// <summary>
        /// 账户提现申请
        /// </summary>
        /// <param name="input">提现参数</param>
        /// <returns>提现结果</returns>
        [HttpPost("/merchant/withdraw/apply")]
        public async Task AccountWithdrawApply([FromBody] MerchantWithdrawApplyInput input)
        {
            var merchant = await _merchantService.MerchantDetailAsync();

            if (merchant.SignTime == null)
            {
                throw Oops.Bah("非签约账户");
            }

            var loginUser = UserManager.GetLoginUser();
            var apply = new AccountWithdrawApplyInput
            {
                Account = merchant.AccountId,
                MarketStore = merchant.Id,
                Amount = input.Amount,
                Memo = input.Memo,
                Operator = loginUser.Account,
                OperatorName = loginUser.Name + "[XWMN]"
            };
            var result = await _dxjdFundsApi.AccountWithdrawApply(apply);

            if (!result.Success)
            {
                _logger.LogError("申请提现失败 {0} {1}", result.Message, JSON.Serialize(merchant));
                throw Oops.Bah("申请提现失败 {0}", result.Message);
            }

            var withdraw = new Withdraw
            {
                Id = result.Data.CashSerial,
                AccountId = merchant.AccountId,
                Amount = input.Amount,
                MerchantId = merchant.Id,
                Memo = input.Memo,
                Status = 1
            };

            await _withdrawRep.InsertAsync(withdraw);
        }

        /// <summary>
        /// 获取提现记录列表
        /// </summary>
        [HttpGet("/withdraw/get")]
        public async Task<dynamic> GetWithdrawListAsync([FromQuery] GetWithdrawListInput input)
        {
            var withdraws = await _withdrawRep.Context.Queryable<Entity.Withdraw>()
                .WhereIF(!string.IsNullOrEmpty(input.CashSerial), u => u.Id == input.CashSerial)
                //.WhereIF(!string.IsNullOrEmpty(input.AccountId), u => u.AccountId == input.AccountId)
                //.WhereIF(!string.IsNullOrEmpty(input.MarketStore), u => u.MarketStore == input.MarketStore)
                .WhereIF(input.Status != null, u => u.Status == input.Status)
                //.WhereIF(!string.IsNullOrEmpty(input.Operator), u => u.Operator == input.Operator)
                //.WhereIF(!string.IsNullOrEmpty(input.OperatorName), u => u.OperatorName.Contains(input.OperatorName))
                .WhereIF(input.StartDate != null, u => u.CreatedTime >= input.StartDate)
                .WhereIF(input.EndDate != null, u => u.CreatedTime <= input.EndDate)
                .OrderByDescending(u => u.Id)
                //.Select<WithdrawOutput>()
                .ToPagedListAsync(input.PageNo, input.PageSize);

            var items = withdraws.Items.ToList();
            
            for (var i = 0; i < items.Count; i++)
            {
                items[i] = await CheckStatus(items[i]);
            }

            withdraws.Items = items;
            return withdraws.XnPagedResult();
        }

        /// <summary>
        /// 根据id查询提现记录详情
        /// </summary>
        [HttpGet("/withdraw/detail/{id}")]
        public async Task<Withdraw> WithdrawDetailAsync(string id)
        {
            var withdraw = await _withdrawRep.Context.Queryable<Withdraw>()
                .Where(u => u.Id == id)
                //.Select<WithdrawOutput>()
                .FirstAsync();
            withdraw = await CheckStatus(withdraw);
            return withdraw;
        }

        /// <summary>
        /// 被动更新提现进度
        /// </summary>
        /// <param name="withdraw"></param>
        /// <returns></returns>
        private async Task<Withdraw> CheckStatus(Withdraw withdraw)
        {
            if (withdraw?.Status < 3)
            {
                var result = await _dxjdFundsApi.WithdrawQuery(withdraw.Id);

                if (result.Success)
                {
                    if (result.Data.Status != withdraw.Status)
                    {
                        withdraw = result.Data.Adapt(withdraw);
                        withdraw.UpdatedTime = result.Data.UpdateTime.ToDateTime();
                        await _withdrawRep.UpdateAsync(withdraw);
                    }
                }
                else
                {
                    _logger.LogError("查询提现流水单失败 {0} {1}", result.Message, JSON.Serialize(withdraw));
                }
            }

            return withdraw;
        }

        /// <summary>
        /// 导出提现记录数据
        /// </summary>
        [HttpPost("/withdraw/export")]
        public async Task<IActionResult> ExportWithdrawAsync(ExportWithdrawInput input)
        {
            var withdraws = await _withdrawRep.Context.Queryable<Entity.Withdraw>()
                .WhereIF(!string.IsNullOrEmpty(input.CashSerial), u => u.Id == input.CashSerial)
                //.WhereIF(!string.IsNullOrEmpty(input.AccountId), u => u.AccountId == input.AccountId)
                //.WhereIF(!string.IsNullOrEmpty(input.MarketStore), u => u.MarketStore == input.MarketStore)
                .WhereIF(input.Status != null, u => u.Status == input.Status)
                //.WhereIF(!string.IsNullOrEmpty(input.Operator), u => u.Operator == input.Operator)
                //.WhereIF(!string.IsNullOrEmpty(input.OperatorName), u => u.OperatorName.Contains(input.OperatorName))
                .WhereIF(input.StartDate != null, u => u.CreatedTime >= input.StartDate)
                .WhereIF(input.EndDate != null, u => u.CreatedTime <= input.EndDate)
                .Select(u => new Entity.Withdraw
                {
                    Id = u.Id,
                    AccountId = u.AccountId,
                    MerchantId = u.MerchantId,
                    Amount = u.Amount,
                    CommissionFee = u.CommissionFee,
                    StatusText = u.StatusText,
                    Message = u.Message,
                    //Operator = u.Operator,
                    //OperatorName = u.OperatorName,
                    BankCardId = u.BankCardId,
                    //BusinessNatureId = u.BusinessNatureId,
                    //BusinessNatureName = u.BusinessNatureName,
                    Memo = u.Memo,
                    CreatedTime = u.CreatedTime,
                    UpdatedTime = u.UpdatedTime
                })
                .ToListAsync();
            if (!withdraws.Any())
                throw Oops.Bah("没有数据");
            var memoryStream = new MemoryStream();
            memoryStream.SaveAs(withdraws);
            memoryStream.Seek(0, SeekOrigin.Begin);
            return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                FileDownloadName = "提现记录数据.xlsx"
            });
        }
    }
}
