using System;

namespace Magic.Application.Util
{
    public sealed class GenerationTicketNumber
    {
        private static volatile GenerationTicketNumber generation;
        private static readonly object _lock = new object();
        private static string lastdate;
        private static int lastno;

        private GenerationTicketNumber()
        {
        }

        public static GenerationTicketNumber Generation
        {
            get
            {
                if (generation == null)
                {
                    lock (_lock)
                    {
                        if (generation == null)
                        {
                            generation = new GenerationTicketNumber();
                        }
                    }
                }
                return generation;
            }
        }

        /// <summary>
        /// 获取下一个财务票号
        /// </summary>
        /// <param name="serialno"></param>
        /// <param name="head"></param>
        /// <returns></returns>
        public static string Next(string serialno, string head)
        {
            lock (_lock)
            {
                var today = DateTime.Today.ToString("yyyyMMdd");

                if (today == lastdate)
                    return $"{head}{today}{++lastno:0000}";


                lastdate = today;
                lastno = 0;
                if (!String.IsNullOrEmpty(serialno) && serialno.Substring(head.Length, 8) == today)
                    lastno = Convert.ToInt32(serialno.Substring(head.Length+8));

                return $"{head}{today}{++lastno:0000}";
            }
        }
    }
}
