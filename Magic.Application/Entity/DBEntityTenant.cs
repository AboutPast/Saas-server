using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Entity
{
    public class DBEntityTenant:DEntityBase
    {
        /// <summary>
        /// 租户id
        /// </summary>
        [SugarColumn(ColumnDescription = "租户id")]
        [ExcelIgnore]
        public virtual long? TenantId { get; set; }
    }

    public class DBEntityDataTenant : DEntityBase
    {
        /// <summary>
        /// 租户id
        /// </summary>
        [SugarColumn(ColumnDescription = "租户id")]
        [ExcelIgnore]
        public virtual long? TenantId { get; set; }

        /// <summary>
        /// 软删除
        /// </summary>
        [SugarColumn(ColumnDescription = "软删除")]
        [ExcelIgnore]
        public virtual bool IsDeleted { get; set; } = false;
    }
}
