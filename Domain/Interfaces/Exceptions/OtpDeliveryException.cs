public abstract class OtpDeliveryException(string message, int? code = null, Exception? inner = null) : Exception(message, inner)
{
    public int? ProviderErrorCode { get; } = code;
}

public sealed class TwilioDeliveryException(string message, int? code = null, Exception? inner = null) : OtpDeliveryException(message, code, inner);

public sealed class MicrosoftDeliveryException(string message, int? code = null, Exception? inner = null) : OtpDeliveryException(message, code, inner);
