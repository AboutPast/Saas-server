using Furion.DynamicApiController;
using Magic.Application.Service.Training.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Magic.Application.Service.Training
{
    public interface ITrainTimeLogService : IDynamicApiController
    {
        /// <summary>
        /// 获取训练时长记录列表
        /// </summary>
        System.Threading.Tasks.Task<dynamic> GetTrainTimeLog([FromQuery] GetTrainTimeLogInput input);
        
        /// <summary>
        /// 删除训练时长记录
        /// </summary>
        System.Threading.Tasks.Task DeleteTrainTimeLog(DeleteTrainTimeLogInput input);
        
        /// <summary>
        /// 根据id查询训练时长记录详情
        /// </summary>
        System.Threading.Tasks.Task<object> TrainTimeLogDetail(TrainTimeLogDetailInput input);
        
        /// <summary>
        /// 修改训练时长记录
        /// </summary>
        System.Threading.Tasks.Task UpdateTrainTimeLog(UpdateTrainTimeLogInput input);
    }
}
