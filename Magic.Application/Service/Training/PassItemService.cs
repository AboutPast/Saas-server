using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity;
using Magic.Application.Entity.Student;
using Magic.Application.Enum;
using Magic.Application.Service.Exam;
using Magic.Application.Service.Student.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Student
{
    /// <summary>
    /// 通关配置
    /// </summary>
    [ApiDescriptionSettings("Application", Name = "passitem", Order = 100)]
    public class PassItemService : IPassItemService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<PassItem> _passItemRep;
        public PassItemService(SqlSugarRepository<PassItem> passItemRep)
        {
            _passItemRep = passItemRep;
        }
        /// <summary>
        /// 新增通关配置
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("passitem/add")]
        public async Task AddPassItem(AddPassItemInput input)
        {
            var passItem = input.Adapt<PassItem>();
            await _passItemRep.InsertAsync(passItem);
        }
        /// <summary>
        /// 删除通关配置
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("passitem/delete")]
        public async Task DeletePassItem(DeletePassItemInput input)
        {
            var passItem = await _passItemRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            await _passItemRep.DeleteAsync(passItem);
        }
        /// <summary>
        /// 获取记录详情
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet("/passitem/detail")]
        public async Task<dynamic> GetPassItemData([FromQuery] QueryPassItemInput input)
        {
            return await _passItemRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        }
        /// <summary>
        /// 获取通关配置列表
        /// </summary>
        /// <param name="input"></param>
        [HttpGet("/passitem/list")]
        public async Task<object> QueryPassItemPageList([FromQuery] PassItemBaseInput input)
        {
            var passItem = await _passItemRep.Context.Queryable<PassItem>()
                .OrderByDescending(u => u.Id)
                .ToPagedListAsync(input.PageNo, input.PageSize);
            return passItem.XnPagedResult();
        }
        [HttpPost("/passitem/edit")]
        public async Task UpdatePassItem(UpdatePassItemInput input)
        {
            var isExist = await _passItemRep.AnyAsync(u => u.Id == input.Id);
            if (!isExist) throw Oops.Bah(ErrorCode.A0001);


            var passItem = input.Adapt<PassItem>();
            await _passItemRep.AsUpdateable(passItem).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
        }
    }
}
