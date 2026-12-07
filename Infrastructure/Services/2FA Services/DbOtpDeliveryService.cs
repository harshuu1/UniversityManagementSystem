using Interfaces;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace Services;

public class DbOtpDeliveryService(
    IAuth2FA auth2FA,
    IEmailService email,
    ILogger<DbOtpDeliveryService> logger) : IOtpDeliveryService
{
    private readonly IAuth2FA _auth2FA = auth2FA;
    private readonly IEmailService _email = email;
    private readonly ILogger<DbOtpDeliveryService> _logger = logger;

    private const int ExpiryMinutes = 5;

    private readonly ConcurrentDictionary<string, int> _recipientToUserId
        = new(StringComparer.OrdinalIgnoreCase);

    private readonly ConcurrentDictionary<int, string> _userIdToEmail = new();
    private readonly ConcurrentDictionary<int, string> _userIdToName = new();

    // Registration
    public void RegisterUserId(int userId, string recipient)
        => _recipientToUserId[recipient.Trim()] = userId;

    public void RegisterUserEmail(int userId, string email)
        => _userIdToEmail[userId] = email.Trim();

    public void RegisterUserName(int userId, string name)
        => _userIdToName[userId] = name.Trim();

    // Send
    public async Task SendOtpAsync(string phone, string channel = "sms")
    {
        if (string.IsNullOrWhiteSpace(phone))
            throw new ApplicationException("Recipient is required.");

        var recipient = phone.Trim();

        if (!_recipientToUserId.TryGetValue(recipient, out var userId) || userId <= 0)
        {
            _logger.LogError("UserId not registered for recipient {Recipient}", recipient);
            throw new ApplicationException(
                $"UserId not registered for recipient '{recipient}'. Call RegisterUserId first.");
        }

        var code = GenerateSecureCode();
        var codeHash = HashCode(code);
        var expiry = DateTime.UtcNow.AddMinutes(ExpiryMinutes);

        await _auth2FA.SaveOtpAsync(userId, recipient, codeHash, channel, expiry);

        var displayName = _userIdToName.TryGetValue(userId, out var n) ? n : recipient;
        await DeliverAsync(recipient, code, channel, displayName);
    }

    // Verify
    public async Task<bool> VerifyOtpAsync(string phone, string code)
    {
        if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(code))
            return false;

        var recipient = phone.Trim();
        code = code.Trim().Replace(" ", "");
        if (code.Length != 6 || !code.All(char.IsDigit)) return false;

        var row = await _auth2FA.GetLatestOtpAsync(recipient);

        if (row == null || row.IsUsed || row.ExpiresAt < DateTime.UtcNow)
            return false;

        var storedBytes = Convert.FromHexString(row.CodeHash);
        var inputBytes = Convert.FromHexString(HashCode(code));

        if (!CryptographicOperations.FixedTimeEquals(storedBytes, inputBytes))
            return false;

        await _auth2FA.MarkOtpUsedAsync(row.Id);
        return true;
    }

    // Helpers
    private static string GenerateSecureCode()
    {
        const uint limit = 1_000_000u;
        const uint ceiling = uint.MaxValue - (uint.MaxValue % limit);

        Span<byte> buf = stackalloc byte[4];
        uint value;
        do
        {
            RandomNumberGenerator.Fill(buf);
            value = BitConverter.ToUInt32(buf);
        }
        while (value >= ceiling);

        return (value % limit).ToString("D6");
    }

    private static string HashCode(string code)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));

    private async Task DeliverAsync(string recipient, string code, string channel, string userName = "")
    {
        var displayName = string.IsNullOrWhiteSpace(userName) ? recipient : userName;

        if (channel == "email")
        {
            await _email.SendOtpAsync(recipient, displayName, code);
        }
        else
        {
            // fallback to email if SMS not configured
            await _email.SendOtpAsync(recipient, displayName, code);
        }
    }
}