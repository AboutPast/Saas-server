using NPOI.SS.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Util
{
    public class DateTimeToCron
    {
        /**
     * 通过输入指定日期时间生成cron表达式
     * @param date
     * @return cron表达式
     */
        public static string GetCron(DateTime date)
        {
            string dateFormat = "ss mm HH dd MM ?";
            SimpleDateFormat sdf = new SimpleDateFormat(dateFormat);
            var formatTimeStr = sdf.Format(date);
            return formatTimeStr;
        }
    }
}
