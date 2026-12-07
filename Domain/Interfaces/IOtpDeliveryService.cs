namespace Interfaces;

public interface IOtpDeliveryService
{
    //Generate and deliver a one-time code via sms / email / call.
    Task SendOtpAsync(string phone, string channel = "sms");

    //Verify a code submitted by the user.
    Task<bool> VerifyOtpAsync(string phone, string code);

}