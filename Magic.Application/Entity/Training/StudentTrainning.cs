using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Entity.Student
{
    /// <summary>
    /// 学员训练总体记录
    /// </summary>
    [SugarTable("studenttrainning")]
    [Description("学员练习记录")]
    public class StudentTrainning: PrimaryKeyEntity<long>
    {
        /// <summary>
        /// 学员Id
        /// </summary>
        public long StudentId { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public int DeviceType { get; set;}
        /// <summary>
        /// 是否在线
        /// </summary>
        public bool IsOnline { get; set; }
        /// <summary>
        /// SessionId
        /// </summary>
        [SugarColumn(Length = 36, IsNullable = true)]
        public string SessionId { get; set; }
        /// <summary>
        /// 当前训练场景
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string SceneName { get; set; }
        /// <summary>
        /// 项目所属大类
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ProjectCategory { get; set; }
        /// <summary>
        /// 通关项目名称
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ProjectName { get; set; }
        /// <summary>
        /// 基础训练时长
        /// </summary>
        public TimeSpan JcxlTime { get; set; }
        /// <summary>
        /// 科目2训练时长
        /// </summary>
        public TimeSpan Km2Time { get; set; }
        /// <summary>
        /// 科目3训练时长
        /// </summary>
        public TimeSpan Km3Time{ get; set; }
        /// <summary>
        /// 基础训练次数
        /// </summary>
        public int JcxlPracticeCount { get; set; }
        /// <summary>
        /// 科目二训练次数
        /// </summary>
        public int Km2PracticeCount { get; set; }
        /// <summary>
        /// 科目三训练次数
        /// </summary>
        public int Km3PracticeCount { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public virtual DateTime? UpdatedTime { get; set; }

        /// <summary>
        /// 基础训练时长
        /// </summary>
        public int JcxlDay { get; set; }
        /// <summary>
        /// 科目2训练时长
        /// </summary>
        public int Km2Day { get; set; }
        /// <summary>
        /// 科目3训练时长
        /// </summary>
        public int Km3Day { get; set; }
    }
}