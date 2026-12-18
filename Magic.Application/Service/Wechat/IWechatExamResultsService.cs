using Magic.Application.Service.Wechat.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat
{
    public interface IWechatExamResultsService
    {
        Task<dynamic> GetExamRecords([FromQuery] GetExamRecordsInput input);
        Task<dynamic> RecentExam([FromQuery] RecentExamInput input);
        Task UpdateExamStatus(UpdateExamStatusInput input);
    }
}
