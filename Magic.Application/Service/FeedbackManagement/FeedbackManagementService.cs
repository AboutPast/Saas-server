using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.Feedback;
using Magic.Application.Enum;
using Magic.Application.Service.FeedbackManagement;
using Magic.Application.Service.FeedbackManagement.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using SqlSugar;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

/// <summary>
/// 反馈管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "FeedbackManagement")]
public class FeedbackManagementService : IFeedbackManagementService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<Feedback> _feedbackManagementRep;

    public FeedbackManagementService(SqlSugarRepository<Feedback> feedbackManagementRep)
    {
        _feedbackManagementRep = feedbackManagementRep;
    }

    /// <summary>
    /// 获取反馈列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/feedbackManagement/get")]
    public async Task<dynamic> GetFeedbackManagement([FromQuery] GetFeedbackManagementInput input)
    {
        var feedbackManagement = await _feedbackManagementRep.Context.Queryable<Feedback>()
            .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
            .WhereIF(!string.IsNullOrEmpty(input.OpinionType), u => u.OpinionType == input.OpinionType)
            .WhereIF(input.Status != null, u => u.Status == input.Status)
            .OrderByDescending(u => u.CreatedTime.Value)
            .Select<FeedbackManagementOutput>()
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return feedbackManagement.XnPagedResult();
    }

    /// <summary>
    /// 删除反馈
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/feedbackManagement/delete")]
    public async Task DeleteFeedbackManagement(DeleteFeedbackManagementInput input)
    {
        var feedbackManagement = await _feedbackManagementRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        await _feedbackManagementRep.DeleteAsync(feedbackManagement);
    }

    /// <summary>
    /// 根据id查询反馈详情
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/feedbackManagement/detail")]
    public async Task<dynamic> FeedbackManagementDetail(FeedbackManagementDetailInput input)
    {
        var feedbackManagement = await _feedbackManagementRep.Context.Queryable<Feedback>()
            .Where(u => u.Id == input.Id)
            .Select<FeedbackManagementOutput>()
            .FirstAsync();
        return feedbackManagement;
    }

    /// <summary>
    /// 修改反馈处理状态
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/feedbackManagement/update")]
    public async Task UpdateFeedbackManagement(UpdateFeedbackManagementInput input)
    {
        var feedbackManagement = input.Adapt<Feedback>();
        var num = await _feedbackManagementRep.AsUpdateable(feedbackManagement)
            .UpdateColumns(u => new { u.Status })
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();
        if (num == 0) throw Oops.Bah("更新失败");
    }


    /// <summary>
    /// 导出反馈数据
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/feedbackManagement/export")]
    public async Task<IActionResult> ExportFeedbackManagement(ExportFeedbackManagementInput input)
    {
        var feedbackManagement = await _feedbackManagementRep.Context.Queryable<Feedback>()
             .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
             .WhereIF(!string.IsNullOrEmpty(input.OpinionType), u => u.OpinionType == input.OpinionType)
             .WhereIF(input.Status != null, u => u.Status == input.Status)
             .WhereIF(input.Id !=null && input.Id.Count!=0, u => input.Id.Contains(u.Id))
             .Select(u => new Feedback
             {
                 Name = u.Name,
                 Phone = u.Phone,
                 PersonTypeText = (PersonTypeEnum)u.PersonType,
                 OpinionType = u.OpinionType,
                 Opinion = u.Opinion,
                 StatusText = (FeedbackStatusEnum)u.Status,
                 CreatedTime = u.CreatedTime
             })
             .ToListAsync();
        if (!feedbackManagement.Any())
            throw Oops.Bah("没有数据");
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(feedbackManagement);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "反馈数据.xlsx"
        });
    }
}

