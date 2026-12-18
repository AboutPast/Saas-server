using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Core.Service.Print.Dto;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Core.Service.Print
{
    /// <summary>
    /// 打印模板配置
    /// </summary>
    [ApiDescriptionSettings(Name = "Print", Order = 143)]
    public class SysPrintService : IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<SysPrint> _sysPrintRep;

        public SysPrintService(SqlSugarRepository<SysPrint> sysPrintRep)
        {
            _sysPrintRep = sysPrintRep;
        }

        /// <summary>
        /// 获取打印模板列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet("/print/list")]
        [DisplayName("获取打印模板列表")]
        public async Task<dynamic> Page([FromQuery] PagePrintInput input)
        {
            var print = await _sysPrintRep.Context.Queryable<SysPrint>()
                .WhereIF(!string.IsNullOrWhiteSpace(input.Name), u => u.Name.Contains(input.Name))
                .WhereIF(!string.IsNullOrEmpty(input.Code), u => u.Code == input.Code)
                .OrderBy(u => u.OrderNo)
                .ToPagedListAsync(input.PageNo, input.PageSize);
            return print.XnPagedResult();

        }
        /// <summary>
        /// 获取记录详情
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet("/print/detail")]
        public async Task<dynamic> GetPassItemData([FromQuery] QueryPrintInput input)
        {
            return await _sysPrintRep.Context.Queryable<SysPrint>()
                .WhereIF(!input.Id.IsNullOrZero(), u => u.Id == input.Id)
                .WhereIF(!string.IsNullOrEmpty(input.Code), u => u.Code == input.Code)
                .FirstAsync();
        }

        /// <summary>
        /// 增加打印模板
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("/print/add")]
        [DisplayName("增加打印模板")]
        public async Task AddPrint(AddPrintInput input)
        {
            var isExist = await _sysPrintRep.AnyAsync(u => u.Name == input.Name || u.Code == input.Code);
            if (isExist)
                throw Oops.Bah(ErrorCode.D1600);

            await _sysPrintRep.InsertAsync(input.Adapt<SysPrint>());
        }

        /// <summary>
        /// 更新打印模板
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("/print/update")]
        [DisplayName("更新打印模板")]
        public async Task UpdatePrint(UpdatePrintInput input)
        {
            var isExist = await _sysPrintRep.AnyAsync(u => u.Name == input.Name && u.Id != input.Id);
            if (isExist)
                throw Oops.Bah(ErrorCode.D1600);
            var isExistCode = await _sysPrintRep.AnyAsync(u => u.Code == input.Code && u.Id != input.Id);
            if (isExistCode)
                throw Oops.Bah(ErrorCode.D1601);

            await _sysPrintRep.AsUpdateable(input.Adapt<SysPrint>()).IgnoreColumns(true).ExecuteCommandAsync();
        }

        /// <summary>
        /// 删除打印模板
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [DisplayName("删除打印模板")]
        [HttpPost("/print/delete")]
        public async Task DeletePrint(DeletePrintInput input)
        {
            await _sysPrintRep.DeleteAsync(u => u.Id == input.Id);
        }
    }
}
