using Microsoft.AspNetCore.DataProtection;

namespace Services;

public class TotpSecretProtector(IDataProtectionProvider provider)
{
    private readonly IDataProtector _protector = provider.CreateProtector(Purpose);
    private const string Purpose = "TwoFactor.TotpSecret.v1";

    public string Protect(string plainSecret)
        => _protector.Protect(plainSecret);

    public string Unprotect(string encryptedSecret)
        => _protector.Unprotect(encryptedSecret);

    public static bool IsEncrypted(string value)
        => !value.All(c => (c >= 'A' && c <= 'Z') || (c >= '2' && c <= '7'));
}