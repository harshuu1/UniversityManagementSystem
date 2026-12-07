using Entities.Enums;

namespace Application.Modules.Auth.Queries;

public static class Auth2FASqlQueries
{
    private static readonly string AdminSchema = DatabaseSchema.Admin.ToString();

    // 2FA SETUP

    public static string UpdateTwoFactorSetup => $@"
        UPDATE [{AdminSchema}].AppUser
        SET TotpSecretEncrypted = @TotpSecretEncrypted,
            TwoFactorEmail      = @TwoFactorEmail,
            TwoFactorPhone      = @TwoFactorPhone,
            IsTwoFactorEnabled  = 0,
            TwoFactorVerified   = 0
        WHERE ID = @UserId;
    ";

    public static string ConfirmTwoFactor => $@"
        UPDATE [{AdminSchema}].AppUser
        SET IsTwoFactorEnabled = 1,
            TwoFactorVerified  = 1
        WHERE ID = @UserId;
    ";

    public static string DisableTwoFactor => $@"
        UPDATE [{AdminSchema}].AppUser
        SET IsTwoFactorEnabled   = 0,
            TwoFactorVerified     = 0,
            TotpSecretEncrypted   = NULL,
            TwoFactorEmail        = NULL,
            TwoFactorPhone        = NULL
        WHERE ID = @UserId;
    ";

    public static string GetTotpSecret => $@"
        SELECT TotpSecretEncrypted
        FROM [{AdminSchema}].AppUser
        WHERE ID = @UserId;
    ";

    // OTP LOCKOUT

    public static string GetOtpLockout => $@"
        SELECT FailedOtpAttempts, OtpLockedUntil
        FROM [{AdminSchema}].AppUser
        WHERE ID = @UserId;
    ";

    public static string SetOtpLockout => $@"
        UPDATE [{AdminSchema}].AppUser
        SET FailedOtpAttempts = @FailedAttempts,
            OtpLockedUntil   = @LockedUntil
        WHERE ID = @UserId;
    ";

    public static string ResetOtpLockout => $@"
        UPDATE [{AdminSchema}].AppUser
        SET FailedOtpAttempts = 0,
            OtpLockedUntil   = NULL
        WHERE ID = @UserId;
    ";

    // SETUP LOCKOUT

    public static string GetSetupLockout => $@"
        SELECT FailedSetupAttempts, SetupLockedUntil
        FROM [{AdminSchema}].AppUser
        WHERE Id = @UserId;
    ";

    public static string SetSetupLockout => $@"
        UPDATE [{AdminSchema}].AppUser
        SET FailedSetupAttempts = @FailedAttempts,
            SetupLockedUntil    = @LockedUntil
        WHERE Id = @UserId;
    ";

    public static string ResetSetupLockout => $@"
        UPDATE [{AdminSchema}].AppUser
        SET FailedSetupAttempts = 0,
            SetupLockedUntil    = NULL
        WHERE Id = @UserId;
    ";
    public static string UpdateTwoFactorContactOnly => $@"
    UPDATE [{AdminSchema}].AppUser
    SET TotpSecretEncrypted = NULL,
        TwoFactorEmail      = @TwoFactorEmail,
        TwoFactorPhone      = @TwoFactorPhone,
        IsTwoFactorEnabled  = 0,
        TwoFactorVerified   = 0
    WHERE ID = @UserId;
";
    // OTP CODES ([admin].[OtpCode])

    public static string InvalidatePreviousOtp => $@"
        UPDATE [{AdminSchema}].[OtpCode]
        SET    IsUsed = 1
        WHERE  UserId    = @UserId
          AND  IsUsed    = 0
          AND  ExpiresAt > @Now;
    ";

    public static string InsertOtp => $@"
        INSERT INTO [{AdminSchema}].[OtpCode]
            (UserId, Recipient, CodeHash, Channel, ExpiresAt, IsUsed, CreatedAt)
        VALUES
            (@UserId, @Recipient, @CodeHash, @Channel, @ExpiresAt, 0, GETUTCDATE());
    ";

    public static string GetLatestOtp => $@"
        SELECT TOP 1
            Id, UserId, Recipient, CodeHash, Channel, ExpiresAt, IsUsed
        FROM [{AdminSchema}].[OtpCode]
        WHERE  Recipient = @Recipient
          AND  IsUsed    = 0
          AND  ExpiresAt > @Now
        ORDER BY CreatedAt DESC;
    ";

    public static string MarkOtpUsed => $@"
        UPDATE [{AdminSchema}].[OtpCode]
        SET    IsUsed = 1
        WHERE  Id = @Id;
    ";

    public static string DeleteExpiredOtps => $@"
        DELETE FROM [{AdminSchema}].[OtpCode]
        WHERE  IsUsed = 1
            OR ExpiresAt <= @Before;
    ";
}