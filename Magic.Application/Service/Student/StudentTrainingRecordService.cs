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
using System.Xml.Linq;

namespace Magic.Application.Service.Student
{
    [ApiDescriptionSettings("Application", Name = "student", Order = 100)]
    public class StudentTrainingRecordService : IStudentTrainingRecordService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<StudentTrainingRecord> _studentTrainingRecordRep;  // 员工表仓储 

        public StudentTrainingRecordService(SqlSugarRepository<StudentTrainingRecord> studentTrainingRecordRep)
        {
            _studentTrainingRecordRep = studentTrainingRecordRep;
        }
        /// <summary>
        /// 新增学员培训记录
        /// </summary>
        /// <param name="input"></param>
        [HttpPost("/studenttrainingrecord/add")]
        public async Task AddStudentTrainingRecord(AddStudentTrainingRecordInput input)
        {
            var studentTrainingRecord = input.Adapt<StudentTrainingRecord>();
            await _studentTrainingRecordRep.InsertAsync(studentTrainingRecord);
        }
        /// <summary>
        /// 删除学员培训记录
        /// </summary>
        /// <param name="input"></param>
        [HttpPost("/studenttrainingrecord/delete")]
        public async Task DeleteStudentTrainingRecord(DeleteStudentTrainingRecordInput input)
        {
            var studentTrainingRecord = await _studentTrainingRecordRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            await _studentTrainingRecordRep.DeleteAsync(studentTrainingRecord);
        }
        /// <summary>
        /// 通过ID获取学员培训记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet("/studenttrainingrecord/detail")]
        public async Task<dynamic> GetStudentTrainingRecord([FromQuery] QueryStudentTrainingRecordInput input)
        {
            return await _studentTrainingRecordRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        }
        /// <summary>
        /// 获取学生培训列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet("/studenttrainingrecord/list")]
        public async Task<object> QueryStudentTrainingRecordPageList([FromQuery] StudentTrainingRecordInput input)
        {
            var studentTrainingRecord = await _studentTrainingRecordRep.Context.Queryable<StudentTrainingRecord>()
           .WhereIF(string.IsNullOrEmpty(input.Id.ToString()), u => u.Id == input.Id)
           .OrderBy(u => u.CreatedTime).ToPagedListAsync(input.PageNo, input.PageSize);
            return studentTrainingRecord.XnPagedResult();
        }
        /// <summary>
        /// 更新学生培训记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("/studenttrainingrecord/edit")]
        public async Task UpdateStudentTrainingRecord(UpdateStudentTrainingRecordInput input)
        {
            var isExist = await _studentTrainingRecordRep.AnyAsync(u => u.Id == input.Id);
            if (!isExist) throw Oops.Bah(ErrorCode.A0001);

            var studentTrainingRecord = input.Adapt<StudentTrainingRecord>();
            await _studentTrainingRecordRep.AsUpdateable(studentTrainingRecord).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
        }
        /// <summary>
        /// 保存学生培训记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("/studenttrainingrecord/save")]
        public async Task SaveStudentTrainingRecord(AddStudentTrainingRecordInput input)
        {
            var isExist = await _studentTrainingRecordRep.AnyAsync(u => u.Id == input.Id);
            var studentTrainingRecord = input.Adapt<StudentTrainingRecord>();
            if (!isExist)
            {
                await _studentTrainingRecordRep.InsertAsync(studentTrainingRecord);
            }
            else
            {
                await _studentTrainingRecordRep.AsUpdateable(studentTrainingRecord).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
            }
            
        }
    }
}
