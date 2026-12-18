using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.Student;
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
    [ApiDescriptionSettings("Application", Name = "student", Order = 100)]
    public class StudentCurPractiseItemService : IStudentCurPractiseItemService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<StudentCurPractiseItem> _studentCurPractiseItemRep;  // 员工表仓储 

        public StudentCurPractiseItemService(SqlSugarRepository<StudentCurPractiseItem> studentCurPractiseItemRep)
        {
            _studentCurPractiseItemRep = studentCurPractiseItemRep;
        }
        /// <summary>
        /// 新增学员练习记录
        /// </summary>
        /// <param name="input"></param>
        [HttpPost("/studentcurpractiseitem/add")]
        public async Task AddStudentCurPractise(AddStudentCurPractiseItemInput input)
        {

            var studentCurPractiseItem = input.Adapt<StudentCurPractiseItem>();
            await _studentCurPractiseItemRep.InsertAsync(studentCurPractiseItem);
        }
        /// <summary>
        /// 删除学员练习记录
        /// </summary>
        /// <param name="input"></param>
        [HttpPost("/studentcurpractiseitem/delete")]
        public async Task DeleteStudentCurPractise(DeleteStudentCurPractiseItemInput input)
        {
            var studentCurPractiseItem = await _studentCurPractiseItemRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            await _studentCurPractiseItemRep.DeleteAsync(studentCurPractiseItem);
        }
        /// <summary>
        /// 获取学员练习记录
        /// </summary>
        /// <param name="input"></param>
        [HttpGet("/studentcurpractiseitem/detail")]
        public async Task<dynamic> GetStudentCurPractise([FromQuery] QueryStudentCurPractiseItemInput input)
        {
            return await _studentCurPractiseItemRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        }
        /// <summary>
        /// 获取学员练习记录列表
        /// </summary>
        /// <param name="input"></param>
        [HttpGet("/studentcurpractiseitem/list")]
        public async Task<object> QueryStudentCurPractisePageList([FromQuery] StudentCurPractiseItemInput input)
        {
            var studentCurPractiseItem = await _studentCurPractiseItemRep.Context.Queryable<StudentCurPractiseItem>()
           .WhereIF(string.IsNullOrEmpty(input.Id.ToString()), u => u.Id == input.Id)
           .OrderBy(u => u.CreatedTime).ToPagedListAsync(input.PageNo, input.PageSize);
            return studentCurPractiseItem.XnPagedResult();
        }
        /// <summary>
        /// 更新学员练习记录
        /// </summary>
        /// <param name="input"></param>
        [HttpPost("/studentcurpractiseitem/edit")]
        public async Task UpdateStudentCurPractise(UpdateStudentCurPractiseItemInput input)
        {
            var isExist = await _studentCurPractiseItemRep.AnyAsync(u => u.Id == input.Id);
            if (!isExist) throw Oops.Bah(ErrorCode.A0001);

            var student = input.Adapt<StudentCurPractiseItem>();
            await _studentCurPractiseItemRep.AsUpdateable(student).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
        }
    }
}
