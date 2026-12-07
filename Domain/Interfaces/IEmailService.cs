namespace Interfaces
{
    public interface IEmailService
    {
        Task SendOtpAsync(string toEmail, string userName, string otp);
    }
}
