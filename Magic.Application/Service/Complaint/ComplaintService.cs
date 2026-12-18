using Furion.LinqBuilder;
using Magic.Application.Entity;
using Magic.Application.Service.Complaint;
using Magic.Application.Service.Complaint.Dto;
using Microsoft.AspNetCore.Identity;

/// <summary>
/// 投诉建议管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "Complaint")]
public class ComplaintService : IComplaintService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<Complaint> _complaintRep;
    private readonly ISysFileService _sysFileService;

    public ComplaintService(SqlSugarRepository<Complaint> complaintRep,
            ISysFileService sysFileService
        )
    {
        _complaintRep = complaintRep;
        _sysFileService = sysFileService;
    }

    /// <summary>
    /// 获取投诉建议列表
    /// </summary>
    [HttpGet("/complaint/get")]
    [StudentApi]
    public async Task<object> GetComplaint([FromQuery] GetComplaintInput input)
    {
        long tenantId = 0;
        var loginUser = UserManager.GetLoginUser();

        if (!loginUser.IsSuperAdmin)
        {
            tenantId = loginUser.TenantId;

            if (loginUser.IsStudent)
            {
                input.StudentId = loginUser.UserId;
            }
        }

        var complaints = await _complaintRep.Queryable
            .WhereIF(input.StudentId > 0, u => u.StudentId == input.StudentId)
            .WhereIF(!string.IsNullOrEmpty(input.ContactPhone), u => u.ContactPhone == input.ContactPhone)
            .WhereIF(tenantId > 0, u => u.TenantId == tenantId)
            .WhereIF(input.ComplaintType != null, u => u.ComplaintType == input.ComplaintType)
            .WhereIF(input.Status != null, u => u.Status == input.Status)
            .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
            .OrderByDescending(u => u.Id)
            .Select<ComplaintOutput>()
            .ToPagedListAsync(input.PageNo, input.PageSize);

        if (loginUser.IsStudent)
        {
            foreach (var item in complaints.Items)
            {
                if (!item.Images.IsNullOrEmpty())
                {
                    var imgs = await _sysFileService.GetUrls(item.Images);
                    item.Images = string.Join(",", imgs);
                }
            }
        }

        return complaints.XnPagedResult();
    }

    /// <summary>
    /// 添加投诉建议
    /// </summary>
    [HttpPost("/complaint/add")]
    [StudentApi]
    public async Task AddComplaint(AddComplaintInput input)
    {
        var complaint = input.Adapt<Complaint>();
        var loginUser = UserManager.GetLoginUser();
        complaint.StudentId = loginUser.UserId;
        complaint.ContactPhone = loginUser.Account;
        await _complaintRep.InsertAsync(complaint);
    }

    /// <summary>
    /// 删除投诉建议
    /// </summary>
    [HttpPost("/complaint/delete")]
    [StudentApi]
    public async Task DeleteComplaint(DeleteComplaintInput input)
    {
        var complaint = await _complaintRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (complaint == null) throw Oops.Bah("投诉建议记录不存在");
        var loginUser = UserManager.GetLoginUser();
        if (loginUser.IsStudent && complaint.StudentId != loginUser.UserId) throw Oops.Bah("只能删除自己的投诉建议");
        await _complaintRep.DeleteAsync(complaint);
    }

    /// <summary>
    /// 根据id查询投诉建议详情
    /// </summary>
    [HttpPost("/complaint/detail")]
    public async Task<ComplaintOutput> ComplaintDetail(ComplaintDetailInput input)
    {
        var complaint = await _complaintRep.Queryable
            .Where(u => u.Id == input.Id)
            .Select<ComplaintOutput>()
            .FirstAsync();
        var loginUser = UserManager.GetLoginUser();

        if (loginUser.IsStudent && !complaint.Images.IsNullOrEmpty())
        {
            var imgs = await _sysFileService.GetUrls(complaint.Images);
            complaint.Images = string.Join(",", imgs);
        }

        return complaint;
    }

    /// <summary>
    /// 处理投诉建议建议
    /// </summary>
    [HttpPost("/complaint/handle")]
    public async Task Handle(UpdateComplaintInput input)
    {
        var complaint = await _complaintRep.FirstOrDefaultAsync(o => o.Id == input.Id);
        if (complaint == null) throw Oops.Bah("不存在此投诉");
        List<TreatmentComplaint> treat;

        if (complaint.TreatmentRecord.IsNullOrEmpty())
        {
            treat = new List<TreatmentComplaint>();
        }
        else
        {
            treat = JSON.Deserialize<List<TreatmentComplaint>>(complaint.TreatmentRecord);
        }

        treat.Insert(0, new TreatmentComplaint
        {
            AddTime = DateTime.Now,
            Treatment = input.Treatment
        });

        complaint.TreatmentRecord = JSON.Serialize(treat);

        if (complaint.TreatmentRecord.Length > 2000)
        {
            throw Oops.Bah("处理次数已达上限");
        }

        complaint.Status = input.Status;
        var num = await _complaintRep.UpdateAsync(complaint);
        if (num == 0) throw Oops.Bah("更新失败");
    }
    
    /// <summary>
    /// 投诉处理服务评级
    /// </summary>
    [HttpPost("/complaint/serviceRating")]
    [StudentApi]
    public async Task ServiceRating(ComplaintServiceRatingInput input)
    {
        var num = await _complaintRep.AsUpdateable()
            .SetColumns(u => u.ServiceRating, input.ServiceRating)
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();
    }

    /// <summary>
    /// 导出投诉建议数据
    /// </summary>
    [HttpPost("/complaint/export")]
    public async Task<IActionResult> ExportComplaint(ExportComplaintInput input)
    {
        var complaints = await _complaintRep.Queryable
             .WhereIF(input.StudentId > 0, u => u.StudentId == input.StudentId)
             .WhereIF(!string.IsNullOrEmpty(input.ContactPhone), u => u.ContactPhone == input.ContactPhone)
             .WhereIF(input.ComplaintType != null, u => u.ComplaintType == input.ComplaintType)
             .WhereIF(input.Status != null, u => u.Status == input.Status)
             .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
             .WhereIF(input.Id != null && input.Id.Count != 0, u => input.Id.Contains(u.Id))
             .Select(u => new Complaint
             {
                 StudentId = u.StudentId,
                 ContactPhone = u.ContactPhone,
                 ComplaintType = u.ComplaintType,
                 ComplaintContent = u.ComplaintContent,
                 ServiceRating = u.ServiceRating,
                 TreatmentRecord = u.TreatmentRecord,
                 CreatedTime = u.CreatedTime
             })
             .ToListAsync();
        if (!complaints.Any())
            throw Oops.Bah("没有数据");
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(complaints);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "投诉建议数据.xlsx"
        });
    }
}