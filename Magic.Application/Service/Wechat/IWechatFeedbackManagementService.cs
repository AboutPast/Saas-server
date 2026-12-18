using Magic.Application.Service.FeedbackManagement.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.FeedbackManagement
{
    public interface IWechatFeedbackManagementService
    {
        Task AddFeedbackManagement(AddFeedbackManagementInput input);
    }
}
