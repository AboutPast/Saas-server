namespace Magic.Application.Entity.Student
{
    /// <summary>
    /// 库存添加记录
    /// </summary>
    [SugarTable(TableName = "train_inventory_log")]
    public class TrainInventoryLog : DBEntityTenant<long>
    {
        /// <summary>
        /// 添加库存量
        /// </summary>
        public int TrainInventory { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 培训时长
        /// </summary>
        public int TrainMinute { get; set; }

        /// <summary>
        /// 剩余库存量
        /// </summary>
        public int LeftInventory { get; set; }
    }
}