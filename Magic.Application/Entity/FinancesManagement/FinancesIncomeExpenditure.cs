using Magic.Application.Enum;
using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.FinancesManagement
{
    ///<summary>
    ///学员收支表
    ///</summary>
    [SugarTable("finances_incomeexpenditure", "学员收支表")]
    public class FinancesIncomeExpenditure  : DEntityDataTenant<long>
    {

        /// <summary>
        /// 学生id
        /// </summary>           
        public long StudentId { get; set; }

        /// <summary>
        /// 缴费状态
        /// </summary>           
        public PaymentStatusEnum PaymentStatus { get; set; }

    }
}
