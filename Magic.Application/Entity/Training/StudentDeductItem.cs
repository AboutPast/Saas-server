using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Magic.Application.Entity.Student
{
    /// <summary>
    /// 学员训练扣分明细
    /// </summary>
    [SugarTable("StudentDeductItem")]
    [Description("学员练习项目扣分明细")]
    public class StudentDeductItem: PrimaryKeyEntity<long>
    {
        /// <summary>
        /// 学员Id
        /// </summary>
        public long StudentId { get; set; }
        /// <summary>
        /// 通关记录Id
        /// </summary>
        public long PassItemId { get; set; }
        /// <summary>
        /// 扣分点
        /// </summary>
        public int DeductPoint { get; set; }
        /// <summary>
        /// 扣分项
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string DeductItem { get; set; }
        /// <summary>
        /// 项目所属大类
        /// </summary>
        [SugarColumn(Length = 20, IsNullable = true)]
        public string ProjectCategory { get; set; }
        /// <summary>
        /// 项目名
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ProjectName { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedTime { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public int DeviceType { get; set; }
    }
}