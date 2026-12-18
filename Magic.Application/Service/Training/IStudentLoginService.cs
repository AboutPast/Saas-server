namespace Magic.Core.Service;

public interface IStudentLoginService
{
    /// <summary>
    /// 学员扫码模拟器在APP已登录通知
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    Task<string> AppLoggedIn(StudentAppLoggedInInput input);

    /// <summary>
    /// 用户登录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    Task<string> Login(StudentLoginInput input);
}