namespace Magic.Application.Entity.ShiftManagement
{
    ///<summary>
    ///班次管理表
    ///</summary>
    [SugarTable("shift_management", "班次管理表")]
    public class ShiftManagement : DEntityDataTenant<long>
    {
        /// <summary>
        /// 班次名称
        /// </summary>   
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ShiftName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }

        /// <summary>
        /// 班次类型
        /// </summary>   
        public int ShiftType { get; set; }

        /// <summary>
        /// 班次规则id
        /// </summary>   
        public long Rules_Id { get; set; }

    }
}
