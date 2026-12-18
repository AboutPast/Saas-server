using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Magic.Core.Util.CommonUtil;

namespace Magic.Core.Util
{
    public class CommonUtil
    {
        /// <summary>
        /// 通过出生日期计算年龄
        /// </summary>
        /// <param name="birthDate"></param>
        /// <returns></returns>
        public static int CalculateAge(DateTime birthDate)
        {
            int age = DateTime.Today.Year - birthDate.Year;
            if (birthDate > DateTime.Today.AddYears(-age))
            {
                age--;
            }
            return age;
        }
        /// <summary>
        /// 通过身份证获取性别
        /// </summary>
        /// <param name="cardId"></param>
        /// <returns></returns>
        public static TransResult<string> GetSexByCardId(string cardId)
        {
            int genderDigit=0;
            bool isSuccess=false;
            TransResult<string> transResult = new TransResult<string>();

            if (cardId.Length == 15)
            {
                isSuccess=int.TryParse(cardId.Substring(14, 1), out genderDigit);
            }
            else if (cardId.Length == 18)
            {
                isSuccess=int.TryParse(cardId.Substring(16, 1), out genderDigit);
            }
            transResult.IsSuccess = isSuccess;
            if(isSuccess) transResult.Result=genderDigit % 2 == 0 ? "女" : "男";
            return transResult;
        }
        public static TransResult<DateTime> GetBirthByCardId(string cardId)
        {
            int year, month, day;
            bool isSuccess = false;
            TransResult<DateTime> transResult = new TransResult<DateTime>();

            if (cardId.Length == 15)
            {
                bool isYear = int.TryParse(cardId.Substring(6, 2), out year);
                bool isMonth = int.TryParse(cardId.Substring(8, 2), out month);
                bool isDay = int.TryParse(cardId.Substring(10, 2), out day);

                isSuccess = isYear && isMonth && isDay;
                if (isSuccess)
                {
                    year += 1900;
                    transResult.Result= new DateTime(year, month, day);
                }
            }
            else if (cardId.Length == 18)
            {
                bool isYear = int.TryParse(cardId.Substring(6, 4), out year);
                bool isMonth = int.TryParse(cardId.Substring(10, 2), out month);
                bool isDay = int.TryParse(cardId.Substring(12, 2), out day);
                isSuccess = isYear && isMonth && isDay;
                if (isSuccess)
                {
                    transResult.Result = new DateTime(year, month, day);
                }
            }
            transResult.IsSuccess = isSuccess;
            return transResult;
        }
        public class TransResult<T>
        { 
            public bool IsSuccess { get; set; }
            public T Result { get; set; }
            public string ErrMsg { get; set; }
        }
    }
}
