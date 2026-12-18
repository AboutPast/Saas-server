using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Magic.Application.Entity.Feedback;
using Magic.Application.Entity.Foreigntudents;
using Magic.Application.Service.FeedbackManagement;
using Magic.Application.Service.FeedbackManagement.Dto;
using Magic.Application.Service.ForeignStudents;
using Magic.Application.Service.ForeignStudents.Dto;
using Magic.Core;
using Magic.Core.Service;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 反馈管理
/// </summary>
[ApiDescriptionSettings("MiniProgram", Name = "WechatFeedbackManagement")]
[AllowAnonymous]
public class WechatFeedbackManagementService : IWechatFeedbackManagementService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<Feedback> _feedbackManagementRep;
    private readonly ISysFileService _sysFileService;

    public WechatFeedbackManagementService(SqlSugarRepository<Feedback> feedbackManagementRep,
        ISysFileService sysFileService)
    {
        _feedbackManagementRep = feedbackManagementRep;
        _sysFileService = sysFileService;
    }

    /// <summary>
    /// 添加反馈
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("addFeedbackManagement")]
    public async Task AddFeedbackManagement(AddFeedbackManagementInput input)
    {
        var image = string.Join(",", input.Image);
        var feedbackManagement = input.Adapt<Feedback>();
        feedbackManagement.Image = image;
        await _feedbackManagementRep.InsertAsync(feedbackManagement);
    }

    ///// <summary>
    ///// 上传反馈图片
    ///// </summary>
    ///// <param name="file"></param>
    ///// <returns></returns>
    //[HttpPost("wechatUploadFeedbackImage")]
    //public async Task<long> WechatUploadFeedbackImage(IFormFile file)
    //{
    //    return await _sysFileService.UploadFeedbackImage(file);
    //}
}

