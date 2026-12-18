using Furion.DependencyInjection;
using Magic.Application.Service.QuotaManagement.Dto;
using System.Threading.Tasks;

namespace Magic.Application.Service.QuotaManagement
{
    /// <summary>
    /// 配额管理服务接口
    /// </summary>
    public interface IQuotaManagementService
    {
        /// <summary>
        /// 获取配额管理列表
        /// </summary>
        /// <param name="input">查询参数</param>
        /// <returns>配额管理列表</returns>
        Task<dynamic> GetQuotaManagementAsync(GetQuotaManagementInput input);

        /// <summary>
        /// 添加配额管理
        /// </summary>
        /// <param name="input">配额管理信息</param>
        Task AddQuotaManagementAsync(AddQuotaManagementInput input);

        /// <summary>
        /// 删除配额管理
        /// </summary>
        /// <param name="input">删除参数</param>
        Task DeleteQuotaManagementAsync(DeleteQuotaManagementInput input);

        /// <summary>
        /// 根据id查询配额管理详情
        /// </summary>
        /// <param name="input">查询参数</param>
        /// <returns>配额管理详情</returns>
        Task<dynamic> QuotaManagementDetailAsync(QuotaManagementDetailInput input);

        /// <summary>
        /// 修改配额管理
        /// </summary>
        /// <param name="input">修改参数</param>
        Task UpdateQuotaManagementAsync(UpdateQuotaManagementInput input);

        /// <summary>
        /// 导出配额管理数据
        /// </summary>
        /// <param name="input">导出参数</param>
        /// <returns>文件流</returns>
        Task<IActionResult> ExportQuotaManagementAsync(ExportQuotaManagementInput input);
    }
}
