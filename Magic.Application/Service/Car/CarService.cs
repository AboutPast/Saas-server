using Furion.DataEncryption;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Furion.LinqBuilder;
using Magic.Application.Entity;
using Magic.Application.Enum;
using Magic.Application.Service.Car.Dto;
using Magic.Core;
using Magic.Core.Entity;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using MiniExcelLibs;
using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Threading.Tasks;
using Yitter.IdGenerator;

namespace Magic.Application.Service.Car
{
    /// <summary>
    /// 车辆管理
    /// </summary>
    [ApiDescriptionSettings("Application", Name = "car", Order = 100)]
    public class CarService : ICarService, IDynamicApiController
    {
        private readonly SqlSugarRepository<CarInfo> _carRep;  // 设备表仓储 
        public CarService(SqlSugarRepository<CarInfo> carRep)
        {
            _carRep = carRep;
        }
        /// <summary>
        /// 增加车辆
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("/car/add")]
        public async Task AddCar(AddCarInput input)
        {
            var car = input.Adapt<CarInfo>();
            // 排除自己并且判断与其他是否相同
            var isExist = await _carRep.AnyAsync(u => (u.CarNumber == input.CarNumber));
            if (isExist) throw Oops.Bah("该车牌号码已登记");
            await _carRep.InsertAsync(car);
        }
        /// <summary>
        /// 删除车辆
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("/car/delete")]
        public async Task DeleteCar(DeleteCarInput input)
        {
            var car = await _carRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            await _carRep.DeleteAsync(car);
        }
        /// <summary>
        /// 获取车辆信息
        /// </summary>
        /// <param name="input"></param>
        [HttpGet("/car/detail")]
        public async Task<dynamic> GetCarData([FromQuery] QueryCarInput input)
        {
            return await _carRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        }
        /// <summary>
        /// 获取车辆列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("/car/list")]
        public async Task<object> QueryCarPageList([FromQuery] CarInput input)
        {
            var device = await _carRep.Queryable
           .WhereIF(!string.IsNullOrEmpty(input.CarNumber), u => u.CarNumber.Contains(input.CarNumber))
           .WhereIF(!string.IsNullOrEmpty(input.ExamType), u => u.ExamType.Contains(input.ExamType))
           .WhereIF(!string.IsNullOrEmpty(input.State), u => u.State.Contains(input.State))
           .WhereIF(input.OrgId != 0, u => u.OrgId == input.OrgId)
           .WhereIF(!string.IsNullOrEmpty(input.UseType), u => u.UseType.Contains(input.UseType))
           .WhereIF(System.Enum.IsDefined(typeof(Subject), input.Subject), u => u.Subject == input.Subject)
           .WhereIF(!string.IsNullOrEmpty(input.CarType), u => u.CarType.Contains(input.CarType))
           .WhereIF(!string.IsNullOrEmpty(input.Owner), u => u.Owner.Contains(input.Owner))
           .OrderByDescending(u => u.Id).ToPagedListAsync(input.PageNo, input.PageSize);
            return device.XnPagedResult();
        }
        /// <summary>
        /// 更新车辆信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("/car/edit")]
        public async Task UpdateCar(UpdateCarInput input)
        {
            var isExist = await _carRep.AnyAsync(u => u.Id == input.Id);
            if (!isExist) throw Oops.Bah(ErrorCode.A0001);
            var device = input.Adapt<CarInfo>();
            await _carRep.AsUpdateable(device).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
        }
        /// <summary>
        /// 车辆信息导出
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet("/car/export")]
        public async Task<IActionResult> ExportCarInfo([FromQuery] CarExportInput input)
        {
            var cars = await _carRep.Queryable
                .LeftJoin<SysOrg>((c, o) => o.Id == c.OrgId)
                .WhereIF(!string.IsNullOrEmpty(input.CarNumber), (c, o) => c.CarNumber.Contains(input.CarNumber))
                .WhereIF(!string.IsNullOrEmpty(input.ExamType), (c, o) => c.ExamType.Contains(input.ExamType))
                .WhereIF(!string.IsNullOrEmpty(input.State), (c, o) => c.State.Contains(input.State))
                .WhereIF(input.OrgId != null && input.OrgId != 0, (c, o) => c.OrgId == input.OrgId)
                .WhereIF(!string.IsNullOrEmpty(input.UseType), (c, o) => c.UseType.Contains(input.UseType))
                .WhereIF(!string.IsNullOrEmpty(input.Subject), (c, o) => c.Subject == (Subject)System.Enum.Parse(typeof(Subject), input.Subject))
                .WhereIF(!string.IsNullOrEmpty(input.CarType), (c, o) => c.CarType.Contains(input.CarType))
                .WhereIF(!string.IsNullOrEmpty(input.Owner), (c, o) => c.Owner.Contains(input.Owner))
                .OrderByDescending((c, o) => c.CreatedTime)
                .Select((c, o) => new CarExportOutput
                {
                    CarNumber = c.CarNumber.SelectAll(),
                    Subject = c.Subject,
                    OrgName = o.Name
                }, true)
                .ToListAsync();
            if (!cars.Any())
                throw Oops.Bah("没有数据");
            var memoryStream = new MemoryStream();
            memoryStream.SaveAs(cars);
            memoryStream.Seek(0, SeekOrigin.Begin);
            return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                FileDownloadName = "车辆信息.xlsx"
            });
        }
        /// <summary>
        /// 车辆信息导入
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost("/car/import")]
        public async Task ImportCarInfo(IFormFile file)
        {
            var path = Path.Combine(Path.GetTempPath(), $"{YitIdHelper.NextId()}.xlsx");
            using (var stream = File.Create(path))
            {
                await file.CopyToAsync(stream);
            }

            var rows = MiniExcel.Query<CarImportInput>(path).ToList(); // 解析

            // 导入数据特殊处理
            for (int i = 0; i < rows.Count; i++)
            {
                if (string.IsNullOrEmpty(rows[i].CarNumber)) throw Oops.Bah($"第{i + 2}行记录错误，车辆号码为空");
                if (string.IsNullOrEmpty(rows[i].UseType)) throw Oops.Bah($"第{i + 2}行记录错误，车辆用途为空");
                if (rows[i].SeatNumber.IsNullOrZero()) throw Oops.Bah($"第{i + 2}行记录错误，车辆座位数为空");
                if (string.IsNullOrEmpty(rows[i].CarType)) throw Oops.Bah($"第{i + 2}行记录错误，车辆类型为空");
                if (string.IsNullOrEmpty(rows[i].State)) throw Oops.Bah($"第{i + 2}行记录错误，车辆状态为空");
                var org = await _carRep.Context.Queryable<SysOrg>().FirstAsync(r => r.Name == rows[i].OrgName);
                if (org == null)
                {
                    throw Oops.Bah($"第{i + 2}行记录错误，不存在门店名【{rows[i].OrgName}】");
                }
                rows[i].OrgId = org.Id;
                rows[i].Subject = string.IsNullOrEmpty(rows[i].SubjectText) ? null : (Subject)System.Enum.Parse(typeof(Subject), rows[i].SubjectText);
            }
            var cars = rows.Adapt<List<CarInfo>>();
            var x = _carRep.Context.Storageable(cars)
              .WhereColumns(it => it.CarNumber)//使用车牌号码判断更新或插入
              .ToStorage();
            x.AsInsertable.ExecuteCommand();
            //重点看这一行更新要过滤掉实体主键 
            x.AsUpdateable.IgnoreColumns(z => z.Id).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommand();
        }

    }
}
