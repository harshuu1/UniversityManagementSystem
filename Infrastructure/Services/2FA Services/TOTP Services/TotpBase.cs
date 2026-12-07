using Interfaces;
using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace Services;

public abstract class TotpBase(
    TotpSecretProtector secretProtector,
    TotpReplayPreventer replayPreventer,
    TotpAttemptTracker attemptTracker,
    ILogger logger)
{
    private const string APP_NAME = "Tech Ahir";

    private const int TotpWindowSteps = 2;

    protected readonly TotpSecretProtector SecretProtector = secretProtector;
    protected readonly TotpReplayPreventer ReplayPreventer = replayPreventer;
    protected readonly TotpAttemptTracker AttemptTracker = attemptTracker;
    protected readonly ILogger Logger = logger;

    // Registration 

    public Task<string> RegisterUserAsync(string email, string phone, string countryCode = "91")
    {
        var plain = GenerateSecretKey();
        var encrypted = SecretProtector.Protect(plain);
        return Task.FromResult(encrypted);
    }

    //  Decrypt + normalise (single path for QR and verify) 

    public string DecryptAndNormalise(string secretOrEncrypted)
    {
        var plain = TotpSecretProtector.IsEncrypted(secretOrEncrypted)
            ? SecretProtector.Unprotect(secretOrEncrypted)
            : secretOrEncrypted;

        var normalised = NormaliseBase32(plain);

        Logger.LogDebug("[2FA] DecryptAndNormalise -> {Length} Base32 chars", normalised.Length);
        return normalised;
    }

    //  QR Code URL 

    public string GenerateQrCodeUrl(string email, string plainSecret)
    {

        var plain = NormaliseBase32(plainSecret);

        var label = $"{APP_NAME}:{email}";
        return $"otpauth://totp/{Uri.EscapeDataString(label)}" +
               $"?secret={plain}" +
               $"&issuer={Uri.EscapeDataString(APP_NAME)}" +
               $"&algorithm=SHA1&digits=6&period=30";
    }

    //  TOTP Verify (login — with lockout + replay prevention) 

    public async Task<bool> VerifyTotpAsync(
        string encryptedSecret, string token, int? userId = null)
    {
        if (string.IsNullOrWhiteSpace(encryptedSecret) ||
            string.IsNullOrWhiteSpace(token)) return false;

        token = token.Trim().Replace(" ", "");
        if (token.Length != 6 || !token.All(char.IsDigit)) return false;

        // Layer 1: Lockout check
        if (userId.HasValue && await AttemptTracker.IsLockedOutAsync(userId.Value))
        {
            var secs = await AttemptTracker.GetLockoutSecondsRemainingAsync(userId.Value);
            throw new TotpLockoutException(secs);
        }

        // Layer 2: Replay prevention (in-memory 90 s TTL)
        if (userId.HasValue && ReplayPreventer.IsAlreadyUsed(userId.Value, token))
        {
            await AttemptTracker.RecordFailureAsync(userId.Value);
            return false;
        }

        // Layer 3: Decrypt + normalise
        string plain;
        try
        {
            plain = DecryptAndNormalise(encryptedSecret);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "[2FA] Decrypt failed for user {UserId}", userId);
            if (userId.HasValue) await AttemptTracker.RecordFailureAsync(userId.Value);
            return false;
        }

        // Layer 4: RFC 6238 +/-TotpWindowSteps window
        long timeStep = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;
        for (int i = -TotpWindowSteps; i <= TotpWindowSteps; i++)
        {
            try
            {
                if (ConstantTimeEquals(GenerateTotp(plain, timeStep + i), token))
                {
                    if (userId.HasValue)
                    {
                        ReplayPreventer.MarkAsUsed(userId.Value, token);
                        await AttemptTracker.RecordSuccessAsync(userId.Value);
                    }
                    Logger.LogInformation(
                        "[2FA] TOTP verified for user {UserId} (window offset={Offset})",
                        userId, i);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "[2FA] TOTP generation error for user {UserId}", userId);
                if (userId.HasValue) await AttemptTracker.RecordFailureAsync(userId.Value);
                return false;
            }
        }

        if (userId.HasValue) await AttemptTracker.RecordFailureAsync(userId.Value);
        return false;
    }

    //  TOTP Verify

    public Task<bool> VerifyTotpForSetupAsync(string encryptedSecret, string token)
    {
        if (string.IsNullOrWhiteSpace(encryptedSecret) ||
            string.IsNullOrWhiteSpace(token)) return Task.FromResult(false);

        token = token.Trim().Replace(" ", "");
        if (token.Length != 6 || !token.All(char.IsDigit)) return Task.FromResult(false);

        string plain;
        try
        {
            plain = DecryptAndNormalise(encryptedSecret);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "[2FA Setup] Decrypt failed");
            return Task.FromResult(false);
        }

        long timeStep = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;
        for (int i = -TotpWindowSteps; i <= TotpWindowSteps; i++)
        {
            try
            {
                if (ConstantTimeEquals(GenerateTotp(plain, timeStep + i), token))
                {
                    Logger.LogInformation(
                        "[2FA Setup] TOTP verified (setup context, window offset={Offset})", i);
                    return Task.FromResult(true);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "[2FA Setup] TOTP generation error");
                return Task.FromResult(false);
            }
        }

        return Task.FromResult(false);
    }

    //  Private helpers 
    private static string GenerateSecretKey()
    {
        var buf = new byte[20];
        RandomNumberGenerator.Fill(buf);
        return Base32Encode(buf);
    }

    private static string NormaliseBase32(string value)
        => value.Trim().ToUpperInvariant().Replace(" ", "").Replace("-", "").TrimEnd('=');

    internal static string GenerateTotp(string secret, long timeStep)
    {
        byte[] secretBytes = Base32Decode(secret);
        byte[] timeBytes = BitConverter.GetBytes(timeStep);
        if (BitConverter.IsLittleEndian) Array.Reverse(timeBytes);

        using var hmac = new HMACSHA1(secretBytes);
        var hash = hmac.ComputeHash(timeBytes);
        int offset = hash[^1] & 0x0F;

        int binary = unchecked(
            ((hash[offset] & 0x7F) << 24) |
            ((hash[offset + 1] & 0xFF) << 16) |
            ((hash[offset + 2] & 0xFF) << 8) |
             (hash[offset + 3] & 0xFF));

        return (binary % 1_000_000).ToString("D6");
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private static bool ConstantTimeEquals(string a, string b)
    {
        if (a.Length != b.Length) return false;
        int r = 0;
        for (int i = 0; i < a.Length; i++) r |= a[i] ^ b[i];
        return r == 0;
    }

    internal static string Base32Encode(byte[] data)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        var sb = new StringBuilder((data.Length * 8 + 4) / 5);
        int buffer = data[0], next = 1, bitsLeft = 8;

        while (bitsLeft > 0 || next < data.Length)
        {
            if (bitsLeft < 5)
            {
                if (next < data.Length)
                {
                    buffer <<= 8;
                    buffer |= data[next++];
                    bitsLeft += 8;
                }
                else
                {
                    buffer <<= (5 - bitsLeft);
                    bitsLeft = 5;
                }
            }
            sb.Append(chars[(buffer >> (bitsLeft - 5)) & 0x1F]);
            bitsLeft -= 5;
        }
        return sb.ToString();
    }

    internal static byte[] Base32Decode(string base32)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

        base32 = base32.TrimEnd('=').ToUpperInvariant().Trim();

        if (base32.Length == 0)
            throw new FormatException("Base32 secret is empty after normalisation.");

        var bytes = new byte[base32.Length * 5 / 8];
        int bitBuffer = 0;
        int bitsInBuffer = 0;
        int idx = 0;

        foreach (char c in base32)
        {
            int value = chars.IndexOf(c);
            if (value < 0)
                throw new FormatException(
                    $"Invalid Base32 character '{c}' (0x{(int)c:X2}) in TOTP secret. " +
                    $"Verify that the secret stored in the database and the secret " +
                    $"embedded in the QR code went through the same normalisation path.");

            bitBuffer = (bitBuffer << 5) | value;
            bitsInBuffer += 5;

            if (bitsInBuffer >= 8)
            {
                bytes[idx++] = (byte)(bitBuffer >> (bitsInBuffer - 8));
                bitsInBuffer -= 8;
            }
        }

        return bytes;
    }
}