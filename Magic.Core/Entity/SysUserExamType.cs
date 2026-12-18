using SqlSugar;
using System.ComponentModel;

namespace Magic.Core.Entity
{
    [SugarTable("sys_user_examtype")]
    [Description("教练教学车型表")]
    [SugarIndex("IX_UserId", nameof(UserId), OrderByType.Asc)]
    public class SysUserExamType: PrimaryKeyEntity<long>
    {
        /// <summary>
        /// 教练员工ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 教学车型
        /// </summary>
        [SugarColumn(Length = 2)]
        public string ExamType { get; set; }
    }
}