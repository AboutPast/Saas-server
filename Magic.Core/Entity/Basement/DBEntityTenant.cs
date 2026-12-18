using MiniExcelLibs.Attributes;
using SqlSugar;

namespace Magic.Core.Entity;

/// <summary>
/// 自定义租户基类实体
/// </summary>
public abstract class DBEntityTenant<T> : DEntityBase<T>
{
    /// <summary>
    /// 租户id
    /// </summary>
    [SugarColumn(ColumnDescription = "租户id", IsOnlyIgnoreUpdate = true, IsNullable = true)]
    [ExcelIgnore]
    public virtual long? TenantId { get; set; }

    //public override void Create() {
    //    var userId = App.User.FindFirst(ClaimConst.CLAINM_USERID)?.Value;
    //    var userName = App.User.FindFirst(ClaimConst.CLAINM_ACCOUNT)?.Value;
    //    var tenantId = App.User.FindFirst(ClaimConst.TENANT_ID)?.Value;
    //    this.Id = YitIdHelper.NextId();
    //    this.CreatedTime = DateTime.Now;
        
    //    if (!string.IsNullOrEmpty(userId))
    //    {
    //        this.CreatedUserId = long.Parse(userId);
    //        this.CreatedUserName = userName;
    //    }
    //    if (!string.IsNullOrWhiteSpace(tenantId)) {
    //        this.TenantId = long.Parse(tenantId);
    //    }
    //}

    //public void CreateNotFillTenantInfo() {
    //    base.Create();
    //}
}

/// <summary>
/// 业务基础类
/// </summary>
public abstract class DEntityDataTenant<T> : DBEntityTenant<T>
{
    /// <summary>
    /// 创建者部门id
    /// </summary>
    [SugarColumn(ColumnDescription = "创建者部门Id", IsOnlyIgnoreUpdate = true, IsNullable = true)]
    [ExcelIgnore]
    public long? CreateOrgId { get; set; }
}
