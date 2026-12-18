using System.ComponentModel.DataAnnotations;

namespace Magic.Core.Attributes
{
    public class PhoneNumberAttribute : ValidationAttribute
    {
        public PhoneNumberAttribute()
        {
            ErrorMessage = "请输入正确的手机号";
        }

        public override bool IsValid(object value)
        {
            string phoneNumber = value as string;

            if (string.IsNullOrEmpty(phoneNumber))
            {
                return true; // 允许为空
            }

            return phoneNumber.IsPhone();
        }
    }
}
