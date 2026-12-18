using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Magic.Core.Service;

public interface ILoginService
{
    Task<string> LoginAsync([Required] LoginInput input);
    Task<dynamic> GetCaptcha();
    bool GetCaptchaOpen();
    Task<dynamic> VerificationCode(ClickWordCaptchaInput input);
}
