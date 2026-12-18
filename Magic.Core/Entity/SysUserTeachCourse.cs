using SqlSugar;
using System.ComponentModel;

namespace Magic.Core.Entity
{
    [SugarTable("sys_user_teachcourse")]
    [Description("教练教学科目表")]
    [SugarIndex("IX_UserId", nameof(UserId), OrderByType.Asc)]
    public class SysUserTeachCourse : PrimaryKeyEntity<long>
    {
        /// <summary>
        /// 教练用户Id
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 教学课程
        /// </summary>
        [SugarColumn(Length = 2)]
        public string TeachCourse { get; set; }
    }
}