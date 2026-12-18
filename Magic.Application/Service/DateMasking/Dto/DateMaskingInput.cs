using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.DateMasking.Dto
{
    public class AddDateMaskingInput
    {
        /// <summary>
        /// 名称
        ///         /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 开始日期
        ///         /// </summary>           
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 结束日期
        ///         /// </summary>           
        public DateTime EndDate { get; set; }

        /// <summary>
        /// 状态
        ///         ///         /// </summary>           
        public int? Status { get; set; }
    }

    public class DeleteDateMaskingInput
    {
        /// <summary>
        /// 日期屏蔽记录Id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetDateMaskingInput
    {

    }

    public class DateMaskingDetailInput : DeleteDateMaskingInput
    {

    }

    public class UpdateDateMaskingInput : AddDateMaskingInput
    {
        /// <summary>
        /// 日期屏蔽记录Id
        /// </summary>
        public long Id { get; set; }
    }
}
