using MiniExcelLibs.Attributes;
using SqlSugar;

namespace Magic.Application.Entity.ShiftManagement
{
    ///<summary>
    ///班次应用街镇表
    ///</summary>
    [SugarTable("shift_management_streettown", "班次应用街镇表")]
    public partial class ShiftManagementStreetTown
    {

        /// <summary>
        /// Id
        /// </summary>           
        [SugarColumn(IsPrimaryKey = true)]
        public long Id { get; set; }

        /// <summary>
        /// 班次表id
        /// </summary>           
        public long Management_Id { get; set; }

        /// <summary>
        /// 街镇Id
        /// </summary>           
        public long StreetTown_Id { get; set; }

        /// <summary>
        /// 接送类型
        /// </summary>           
        public long ShiftType { get; set; }

        /// <summary>
        /// 软删除
        /// </summary>
        [SugarColumn(ColumnDescription = "软删除")]
        [ExcelIgnore]
        public virtual bool IsDeleted { get; set; } = false;
    }
}
