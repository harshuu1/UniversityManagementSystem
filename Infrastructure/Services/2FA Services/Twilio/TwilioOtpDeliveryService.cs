using Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Twilio;
using Twilio.Rest.Verify.V2.Service;

namespace Services;

/// <summary>
/// OTP delivery via Twilio Verify API.
/// Twilio handles code generation, storage, expiry and verification on their side.
/// Used exclusively by <see cref="TwilioTwoFactorProvider"/>.
/// </summary>
public class TwilioOtpDeliveryService : IOtpDeliveryService
{
    private readonly string _verifySid;
    private readonly ILogger<TwilioOtpDeliveryService> _logger;

    public TwilioOtpDeliveryService(
        IConfiguration config,
        ILogger<TwilioOtpDeliveryService> logger)
    {
        _logger = logger;

        var accountSid = config["Twilio:AccountSid"]
            ?? throw new ApplicationException("Twilio:AccountSid missing in configuration.");
        var authToken = config["Twilio:AuthToken"]
            ?? throw new ApplicationException("Twilio:AuthToken missing in configuration.");
        _verifySid = config["Twilio:VerifyServiceSid"]
            ?? throw new ApplicationException("Twilio:VerifyServiceSid missing in configuration.");

        TwilioClient.Init(accountSid, authToken);
    }

    public async Task SendOtpAsync(string phone, string? channel = "sms")
    {
        if (string.IsNullOrWhiteSpace(phone))
            throw new ApplicationException("Phone number is required.");

        if (!phone.StartsWith("+"))
            throw new ApplicationException("Phone must be E.164 format: +91XXXXXXXXXX");

        channel = channel?.ToLowerInvariant();
        if (channel == "voice") channel = "call";
        if (channel != "sms" && channel != "call") channel = "sms";

        _logger.LogWarning("Sending {Channel} OTP to {Phone}", channel.ToUpper(), phone);

        try
        {
            await VerificationResource.CreateAsync(
                to: phone, channel: channel, pathServiceSid: _verifySid);
        }
        catch (Twilio.Exceptions.ApiException ex)
        {
            _logger.LogError("[2FA Twilio] Code={Code} Phone={Phone} Msg={Msg}",
                ex.Code, phone, ex.Message);

            throw ex.Code switch
            {
                60203 => new TwilioDeliveryException(
                            "SMS sending limit reached. Please wait a few minutes.", 60203, ex),
                60200 => new TwilioDeliveryException(
                            "Invalid phone number format.", 60200, ex),
                60212 => new TwilioDeliveryException(
                            "Too many SMS requests. Please try again later.", 60212, ex),
                _ => new TwilioDeliveryException(
                            "Failed to send verification code. Please try again.", ex.Code, ex)
            };
        }
        catch (Exception ex) when (ex is not TwilioDeliveryException && ex is not ApplicationException)
        {
            _logger.LogError(ex,
                "[2FA Twilio] Unexpected error during OTP delivery to {Phone}", phone);
            throw new TwilioDeliveryException(
                "Failed to send verification code. Please try again.", inner: ex);
        }
    }

    public async Task<bool> VerifyOtpAsync(string phone, string code)
    {
        if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(code))
            return false;

        code = code.Trim().Replace(" ", "");

        try
        {
            var result = await VerificationCheckResource.CreateAsync(
                to: phone, code: code, pathServiceSid: _verifySid);

            var isValid = result.Status == "approved";
            _logger.LogInformation("[2FA Twilio] OTP check for {Phone}: {Status}", phone, result.Status);
            return isValid;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[2FA Twilio] OTP verification failed for {Phone}", phone);
            return false;
        }
    }
}