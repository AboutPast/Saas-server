using Mapster.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Util
{
    public sealed class PriceToCnUtil
    {
        /// <summary>
        /// 金额数字转大写（带小数点）
        /// </summary>
        public static string PriceToCn(decimal price)
        {
            string[] DX_SZ = { "零", "壹", "贰", "叁", "肆", "伍", "陆", "柒", "捌", "玖", "拾" };//大写数字  
            string[] DX_DW = { "元", "拾", "佰", "仟", "万", "拾", "佰", "仟", "亿", "拾", "佰", "仟", "万" };
            string[] DX_XSDS = { "分", "角" };//大些小数单位  
            if (price == 0) return DX_SZ[0];

            Boolean IsXS_bool = false;//是否小数  

            string priceStr;//整个数字字符串  
            string priceStr_Zs;//整数部分  
            string priceSr_Xs = "";//小数部分  
            string priceStr_R = "";//返回的字符串  


            priceStr = price.ToString();
            priceStr_Zs = priceStr;
            if (priceStr_Zs.Contains("."))
            {
                priceStr = Math.Round(price, 2).ToString();
                priceStr_Zs = priceStr.Substring(0, priceStr.IndexOf("."));
                priceSr_Xs = priceStr.Substring((priceStr.IndexOf(".") + 1), (priceStr.Length - priceStr.IndexOf(".") - 1));
                IsXS_bool = true;
            }

            int k = 0;
            Boolean IsZeor = false;//整数中间连续0的情况  
            for (int i = 0; i < priceStr_Zs.Length; i++) //整数  
            {
                int j = int.Parse(priceStr_Zs.Substring(i, 1));
                if (j != 0)
                {
                    priceStr_R += DX_SZ[j] + DX_DW[priceStr_Zs.Length - i - 1];
                    IsZeor = false; //没有连续0  
                }
                else if (j == 0)
                {
                    k++;
                    if (!IsZeor && !(priceStr_Zs.Length == i + 1)) //等于0不是最后一位，连续0取一次  
                    {
                        //有问题  
                        if (priceStr_Zs.Length - i - 1 >= 4 && priceStr_Zs.Length - i - 1 <= 6)
                            priceStr_R += DX_DW[4] + "零";
                        else
                            if (priceStr_Zs.Length - i - 1 > 7)
                            priceStr_R += DX_DW[8] + "零";
                        else
                            priceStr_R += "零";

                        IsZeor = true;
                    }

                    if (priceStr_Zs.Length == i + 1)//  等于0且是最后一位 变成 XX元整  
                        priceStr_R += DX_DW[priceStr_Zs.Length - i - 1];
                }

            }
            if (priceStr_Zs.Length > 2 && k == priceStr_Zs.Length - 1)
                priceStr_R = priceStr_R.Remove(priceStr_R.IndexOf('零'), 1); //比如1000，10000元整的情况下 去0  

            if (!IsXS_bool) return priceStr_R + "整"; //如果没有小数就返回  
            else
            {
                for (int i = 0; i < priceSr_Xs.Length; i++)
                {
                    int j = int.Parse(priceSr_Xs.Substring(i, 1));
                    priceStr_R += DX_SZ[j] + DX_XSDS[priceSr_Xs.Length - i - 1];
                }
            }

            return priceStr_R;

        }
    }
}
