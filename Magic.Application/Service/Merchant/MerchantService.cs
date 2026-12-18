using Furion.DataEncryption.Extensions;
using Furion.LinqBuilder;
using Magic.Application.Plugins.Dxjd;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.Merchant.Dto;
using Magic.Application.Util;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

namespace Magic.Application.Service.Merchant
{
    /// <summary>
    /// 商户管理
    /// </summary>
    [ApiDescriptionSettings("Application", Name = "Merchant")]
    public class MerchantService : IMerchantService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<Entity.Merchant> _merchantRep;
        private readonly IDxjdFundsApi _dxjdFundsApi;
        private readonly ILogger<MerchantService> _logger;

        public MerchantService(SqlSugarRepository<Entity.Merchant> merchantRep,
            IDxjdFundsApi dxjdFundsApi,
            ILogger<MerchantService> logger)
        {
            _merchantRep = merchantRep;
            _dxjdFundsApi = dxjdFundsApi;
            _logger = logger;
        }

        /// <summary>
        /// 获取商户列表
        /// </summary>
        [HttpGet("/merchant/get")]
        public async Task<dynamic> GetMerchantAsync([FromQuery] Dto.GetMerchantInput input)
        {
            var merchants = await _merchantRep.Context.Queryable<Entity.Merchant>()
                .WhereIF(!string.IsNullOrEmpty(input.Name), u => u.Name.Contains(input.Name))
                .WhereIF(input.Type != null, u => u.Type == input.Type)
                .WhereIF(input.OnlySign, u => u.SignTime != null)
                .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
                .OrderByDescending(u => u.CreatedTime.Value)
                .Select<Dto.MerchantOutput>()
                .ToPagedListAsync(input.PageNo, input.PageSize);
            return merchants.XnPagedResult();
        }

        /// <summary>
        /// 添加商户
        /// </summary>
        [HttpPost("/merchant/add")]
        public async Task AddMerchantAsync(AddMerchantInput input)
        {
            var loginUser = UserManager.GetLoginUser();
            var merchant = await _merchantRep.Context.Queryable<Entity.Merchant>()
                .Where(u => u.TenantId == loginUser.TenantId)
                .FirstAsync();

            if (merchant == null)
            {
                merchant = input.Adapt<Entity.Merchant>();
            }
            else
            {
                if (merchant.SignTime != null)
                {
                    throw Oops.Bah("已签约的商户不允许修改");
                }

                if (merchant.AccountId.IsNullOrEmpty() == false)
                {
                    throw Oops.Bah("已创建收款账户不允许再提交");
                }

                merchant = input.Adapt(merchant);
            }

            var marketStoreInput = input.Adapt<AddMarketStoreInput>();

            if (input.Type == 1)
            {
                if (input.PersonalInfo == null) throw Oops.Bah("个人信息不能为空");
                merchant.Detail = JSON.Serialize(input.PersonalInfo);
                marketStoreInput.ReprName = input.PersonalInfo.LegalName;
                marketStoreInput.ReprGlobalType = "1";
                marketStoreInput.ReprGlobalId = input.PersonalInfo.LegalIdCard;
            }
            else
            {
                if (input.CompanyInfo == null) throw Oops.Bah("企业信息不能为空");


                if (input.CompanyInfo.AuthType == 1)
                {
                    if (input.CompanyInfo.BusinessLicense.IsNullOrEmpty())
                    {
                        throw Oops.Bah("营业执照号不能为空");
                    }

                    if (input.CompanyInfo.OrganizationCode.IsNullOrEmpty())
                    {
                        throw Oops.Bah("组织机构代码不能为空");
                    }

                    if (input.CompanyInfo.TaxRegister.IsNullOrEmpty())
                    {
                        throw Oops.Bah("税务登记证不能为空");
                    }
                }
                else
                {
                    if (input.CompanyInfo.UniCredit.IsNullOrEmpty())
                    {
                        throw Oops.Bah("统一社会信用不能为空");
                    }
                }

                if (input.CompanyInfo.ExpLicense.IsNullOrEmpty())
                {
                    input.CompanyInfo.ExpLicense = "9999-12-31";
                }

                marketStoreInput.Type = 3;
                marketStoreInput.CompanyGlobalId = input.CompanyInfo.CompanyGlobalId;
                marketStoreInput.CompanyName = input.CompanyInfo.CompanyName;
                marketStoreInput.RegisteAddress = input.CompanyInfo.RegisteAddress;
                marketStoreInput.RegisteDate = input.CompanyInfo.RegisteDate;
                marketStoreInput.ExpiryDate = input.CompanyInfo.ExpLicense;
                marketStoreInput.ReprName = input.CompanyInfo.LegalName;
                marketStoreInput.ReprGlobalType = input.CompanyInfo.IdentityType.ToString();
                marketStoreInput.ReprGlobalId = input.CompanyInfo.LegalIds;
                merchant.Detail = JSON.Serialize(input.CompanyInfo);
            }

            if (merchant.Id.IsNullOrEmpty())
            {
                var result = await _dxjdFundsApi.CreateMarketStore(marketStoreInput);

                if (!result.Success)
                {
                    _logger.LogError("添加商户失败 {0} {1}", result.Message, JSON.Serialize(input));
                    throw Oops.Bah("添加商户失败 {0}", result.Message);
                }

                merchant.Id = result.Data.Id;
                await _merchantRep.InsertAsync(merchant);
            }
            else if (merchant.AccountId.IsNullOrEmpty())
            {
                var updateMerchantInput = marketStoreInput.Adapt<UpdateMarketStoreInput>();
                var updateResult = await _dxjdFundsApi.UpdateMarketStore(updateMerchantInput);

                if (!updateResult.Success)
                {
                    _logger.LogError("修改商户失败 {0} {1}", updateResult.Message, JSON.Serialize(input));
                    throw Oops.Bah("修改商户失败 {0}", updateResult.Message);
                }

                await _merchantRep.UpdateAsync(merchant);
            }

            //4.1.4 修改商户审核状态
            var auditResult = await _dxjdFundsApi.AuditMerchant(new AuditMarketStoreInput
            {
                Id = merchant.Id,
                AuditState = 2,
                AuditTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            });

            if (!auditResult.Success)
            {
                _logger.LogError("商户审核失败 {0} {1}", auditResult.Message, JSON.Serialize(input));
                throw Oops.Bah("商户审核失败 {0}", auditResult.Message);
            }

            //4.2.1 创建收款账户
            var accountResult = await _dxjdFundsApi.CreateCollectionAccount(new CreateCollectionAccountInput
            {
                MarketStore = merchant.Id,
                Type = merchant.Type
            });

            if (!accountResult.Success)
            {
                _logger.LogError("创建收款账户失败 {0} {1}", accountResult.Message, JSON.Serialize(input));
                throw Oops.Bah("创建收款账户失败 {0}", accountResult.Message);
            }

            merchant.AccountId = accountResult.Data.Id;
            await _merchantRep.AsUpdateable(merchant)
                .UpdateColumns(nameof(merchant.AccountId))
                .ExecuteCommandAsync();
        }

        /// <summary>
        /// 信息认证
        /// </summary>
        /// <returns></returns>
        [HttpPost("/merchant/authInfo")]
        public async Task AuthInfo()
        {
            var merchant = await MerchantDetailAsync();

            if (merchant.Type == 1)
            {
                var setResult = await _dxjdFundsApi.SetRealName(new SetRealNameInput
                {
                    Id = merchant.AccountId
                });

                if (!setResult.Success)
                {
                    _logger.LogError("个人实名认证失败 {0} {1}", setResult.Message, JSON.Serialize(merchant));
                    throw Oops.Bah("个人实名认证失败 {0}", setResult.Message);
                }
            }
            else
            {
                var bankInfo = merchant.CompanyInfo.Adapt<SetCompanyAuthInput>();
                bankInfo.Id = merchant.AccountId;

                var setResult = await _dxjdFundsApi.SetCompanyAuth(bankInfo);

                if (!setResult.Success)
                {
                    if (setResult.Message != null && setResult.Message.ToString().Contains("企业已审核成功") == false)
                    {
                        _logger.LogError("企业信息认证失败 {0} {1}", setResult.Message, JSON.Serialize(merchant));
                        throw Oops.Bah("企业信息认证失败 {0}", setResult.Message);
                    }
                }
            }
        }

        /// <summary>
        /// 企业信息认证-在企业信息认证失败时，展示SetCompanyAuthInput信息并可编辑，然后修改后继续调此接口认证
        /// </summary>
        /// <returns></returns>
        [HttpPost("/merchant/authCompanyInfo")]
        public async Task AuthCompanyInfo(SetCompanyAuthInput authInput)
        {
            var merchant = await MerchantDetailAsync();

            if (merchant == null)
            {
                throw Oops.Bah("请先创建商户");
            }

            if (merchant.Type == 1)
            {
                throw Oops.Bah("此接口企业商户才能调用");
            }

            authInput.Adapt(merchant.CompanyInfo);
            authInput.Id = merchant.AccountId;

            var setResult = await _dxjdFundsApi.SetCompanyAuth(authInput);

            if (!setResult.Success)
            {
                if (setResult.Message != null && setResult.Message.ToString().Contains("企业已审核成功") == false)
                {
                    _logger.LogError("企业信息认证失败 {0} {1}", setResult.Message, JSON.Serialize(merchant));
                    throw Oops.Bah("企业信息认证失败 {0}", setResult.Message);
                }
            }

            var companyInfo = JSON.Serialize(merchant.CompanyInfo);
            await _merchantRep.AsUpdateable().Where(o => o.Id == merchant.Id)
                .SetColumns(o => o.Detail, companyInfo).ExecuteCommandAsync();
        }

        /// <summary>
        /// 手机号认证，发送手机验证码
        /// </summary>
        /// <returns>认证结果</returns>
        [HttpPost("/merchant/phoneAuth")]
        public async Task PhoneAuth()
        {
            var merchant = await MerchantDetailAsync();
            var result = await _dxjdFundsApi.SetPhoneAuth(new SetPhoneAuthInput
            {
                Account = merchant.AccountId,
                Phone = merchant.ContactPhone
            });

            if (!result.Success)
            {
                _logger.LogError("发送手机验证码失败 {0} {1}", result.Message, JSON.Serialize(merchant));
                throw Oops.Bah("发送手机验证码失败 {0}", result.Message);
            }
        }

        /// <summary>
        /// 手机验证码确认
        /// </summary>
        /// <param name="input">验证码确认参数</param>
        /// <returns>确认结果</returns>
        [HttpPost("/merchant/phoneSubmit")]
        public async Task PhoneSubmit([FromBody] MerchantPhoneSubmitInput input)
        {
            var merchant = await MerchantDetailAsync();
            var result = await _dxjdFundsApi.SetPhoneSubmit(new SetPhoneSubmitInput
            {
                Account = merchant.AccountId,
                Phone = merchant.ContactPhone,
                VerificationCode = input.VerificationCode
            });

            if (!result.Success)
            {
                _logger.LogError("手机验证码验证失败 {0} {1}", result.Message, JSON.Serialize(merchant));
                throw Oops.Bah("手机验证码验证失败 {0}", result.Message);
            }

            if (merchant.Type == 1)
            {
                var bindResult = await _dxjdFundsApi.BindCard(new BindCardInput
                {
                    Account = merchant.AccountId,
                    BankAcctNo = merchant.PersonalInfo.BankAcctNo,
                    LegalIdCard = merchant.PersonalInfo.LegalIdCard,
                    LegalName = merchant.PersonalInfo.LegalName,
                    Mobile = merchant.PersonalInfo.Mobile,
                    SubBank = merchant.PersonalInfo.SubBank
                });

                if (!result.Success)
                {
                    _logger.LogError("个人绑定银行卡失败 {0} {1}", bindResult.Message, JSON.Serialize(merchant));
                    throw Oops.Bah("个人绑定银行卡失败 {0}", bindResult.Message);
                }
            }
        }

        /// <summary>
        /// 电子合同签约
        /// </summary>
        /// <returns>签约页面地址</returns>
        [HttpPost("/merchant/signContract")]
        public async Task<string> SignContract()
        {
            var merchant = await MerchantDetailAsync();
            var loginUser = UserManager.GetLoginUser();
            var url = $"{CommonConst.ApiHost}/merchant/signSubmit?tenantId={loginUser.TenantId}";

            var result = await _dxjdFundsApi.SignContract(new SignContractInput
            {
                Account = merchant.AccountId,
                JumpUrl = url
            });

            if (!result.Success)
            {
                _logger.LogError("获取电子合同失败 {0} {1} {2}", result.Message, url, JSON.Serialize(merchant));
                throw Oops.Bah("获取电子合同失败 {0}", result.Message);
            }

            return result.Data.SignUrl;
        }

        /// <summary>
        /// 电子合同签约成功确认
        /// </summary>
        /// <returns>确认结果</returns>
        [HttpGet("/merchant/signSubmit")]
        [AllowAnonymous]
        public async Task SignSubmit(long tenantId)
        {
            var merchant = await _merchantRep.Context.Queryable<Entity.Merchant>()
                .Where(u => u.TenantId == tenantId)
                .FirstAsync();
            await _merchantRep.AsUpdateable()
                .Where(o => o.Id == merchant.Id)
                .SetColumns(o => o.SignTime, DateTime.Now)
                .ExecuteCommandAsync();
            var result = await _dxjdFundsApi.SignSubmit(new SignSubmitInput
            {
                Id = merchant.AccountId
            });

            if (!result.Success)
            {
                _logger.LogError("电子合同签约确认失败 {0} {1}", result.Message, JSON.Serialize(merchant));
            }
        }

        /// <summary>
        /// 查询账户余额
        /// </summary>
        /// <returns>账户余额</returns>
        [HttpPost("/merchant/balance")]
        public async Task<QueryAccountBalanceOutput> QueryAccountBalance()
        {
            var merchant = await MerchantDetailAsync();

            if (merchant.SignTime == null)
            {
                throw Oops.Bah("非签约账户");
            }

            var result = await _dxjdFundsApi.QueryAccountBalance(new QueryAccountBalanceInput
            {
                Id = merchant.AccountId
            });

            if (!result.Success)
            {
                _logger.LogError("获取余额失败 {0} {1}", result.Message, JSON.Serialize(merchant));
                throw Oops.Bah("获取余额失败 {0}", result.Message);
            }

            return result.Data;
        }

        ///// <summary>
        ///// 删除商户
        ///// </summary>
        //[HttpPost("/merchant/delete")]
        //public async Task DeleteMerchantAsync(Dto.DeleteMerchantInput input)
        //{
        //    var merchant = await _merchantRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        //    if (merchant == null) throw Oops.Bah("商户记录不存在");
        //    await _merchantRep.DeleteAsync(merchant);
        //}

        /// <summary>
        /// 根据id查询商户详情
        /// </summary>
        [HttpGet("/merchant/detail")]
        public async Task<MerchantOutput> MerchantDetailAsync()
        {
            var loginUser = UserManager.GetLoginUser();
            var merchant = await _merchantRep.Context.Queryable<Entity.Merchant>()
                .Where(u => u.TenantId == loginUser.TenantId)
                .FirstAsync();

            if (merchant == null)
            {
                throw Oops.Bah("不存在此商户");
            }

            var output = merchant.Adapt<MerchantOutput>();

            if (output.Type == 1)
            {
                output.PersonalInfo = JSON.Deserialize<AddMerchantPersonalInput>(merchant.Detail);
            }
            else
            {
                output.CompanyInfo = JSON.Deserialize<AddMerchantCompanyInput>(merchant.Detail);
            }

            return output;
        }

        ///// <summary>
        ///// 审核商户
        ///// </summary>
        //[HttpPost("/merchant/audit")]
        //public async Task AuditMerchantAsync(Dto.AuditMerchantInput input)
        //{
        //    var merchant = await _merchantRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        //    if (merchant == null) throw Oops.Bah("商户记录不存在");

        //    merchant.AuditState = input.AuditState;
        //    merchant.AuditPerson = "admin"; // TODO: 获取当前登录用户
        //    merchant.AuditTime = DateTime.Now.ToString(CommonConst.DateTimeFormat);
        //    merchant.AuditReason = input.AuditReason;

        //    await _merchantRep.UpdateAsync(merchant);
        //}

        ///// <summary>
        ///// 同步商户到第三方系统
        ///// </summary>
        //[HttpPost("/merchant/sync")]
        //public async Task<dynamic> SyncMerchantAsync(Dto.SyncMerchantInput input)
        //{
        //    var merchant = await _merchantRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        //    if (merchant == null) throw Oops.Bah("商户记录不存在");

        //    // 调用第三方接口同步
        //    var addInput = new Plugins.Dxjd.Dto.AddMerchantInput
        //    {
        //        AreaPrincipal = merchant.AreaPrincipal,
        //        Name = merchant.Name,
        //        Type = merchant.Type,
        //        ReprName = merchant.ReprName,
        //        ReprGlobalType = merchant.ReprGlobalType,
        //        ReprGlobalId = merchant.ReprGlobalId,
        //        CompanyGlobalId = merchant.CompanyGlobalId,
        //        CompanyName = merchant.CompanyName,
        //        RegisteAddress = merchant.RegisteAddress,
        //        RegisteDate = merchant.RegisteDate,
        //        ExpiryDate = merchant.ExpiryDate,
        //        Contact = merchant.Contact,
        //        ContactPhone = merchant.ContactPhone,
        //        ContactAddress = merchant.ContactAddress,
        //        ContactMail = merchant.ContactMail,
        //        Remark = merchant.Remark
        //    };

        //    var result = await _dxjdHttpClient.PostAsync<dynamic>("/Merchant/Add", addInput);

        //    // 如果同步成功，更新外部商户ID
        //    if (result != null)
        //    {
        //        // 根据第三方返回结果解析ExternalId并更新
        //        // merchant.ExternalId = ...
        //        // await _merchantRep.UpdateAsync(merchant);
        //    }

        //    return result;
        //}

        /// <summary>
        /// 导出商户数据
        /// </summary>
        [HttpPost("/merchant/export")]
        public async Task<IActionResult> ExportMerchantAsync(Dto.ExportMerchantInput input)
        {
            var merchants = await _merchantRep.Context.Queryable<Entity.Merchant>()
                .WhereIF(!string.IsNullOrEmpty(input.Name), u => u.Name.Contains(input.Name))
                .WhereIF(input.Type != null, u => u.Type == input.Type)
                //.WhereIF(input.AuditState != null, u => u.AuditState == input.AuditState)
                .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
                .WhereIF(input.Ids != null && input.Ids.Count != 0, u => input.Ids.Contains(u.Id))
                .Select(u => new Entity.Merchant
                {
                    //AreaPrincipal = u.AreaPrincipal,
                    Name = u.Name,
                    //TypeText = u.TypeText,
                    //ReprName = u.ReprName,
                    //ReprGlobalType = u.ReprGlobalType,
                    //ReprGlobalId = u.ReprGlobalId,
                    //CompanyGlobalId = u.CompanyGlobalId,
                    //CompanyName = u.CompanyName,
                    //RegisteAddress = u.RegisteAddress,
                    //RegisteDate = u.RegisteDate,
                    //ExpiryDate = u.ExpiryDate,
                    Contact = u.Contact,
                    ContactPhone = u.ContactPhone,
                    ContactAddress = u.ContactAddress,
                    ContactMail = u.ContactMail,
                    //AuditStateText = u.AuditStateText,
                    Remark = u.Remark,
                    CreatedTime = u.CreatedTime,
                    UpdatedTime = u.UpdatedTime
                })
                .ToListAsync();
            if (!merchants.Any())
                throw Oops.Bah("没有数据");
            var memoryStream = new MemoryStream();
            memoryStream.SaveAs(merchants);
            memoryStream.Seek(0, SeekOrigin.Begin);
            return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                FileDownloadName = "商户数据.xlsx"
            });
        }
    }
}
