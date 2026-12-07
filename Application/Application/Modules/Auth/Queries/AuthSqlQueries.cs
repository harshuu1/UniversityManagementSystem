using Entities.Enums;

namespace Application.Modules.Auth.Queries;

public static class AuthSqlQueries
{
    private static readonly string AdminSchema = DatabaseSchema.Admin.ToString();

    // USER LOGIN / AUTH

public static string GetUserByEmailWithRole => 
        $@"SELECT 
                    AppUser.*, 
                    Role.IsAdministrator,
                    CASE
                        WHEN AppUser.IsActive = 1 THEN 'OK'
                        WHEN AppUser.IsActive = 0 THEN 'ERROR: User account is inactive.'
                        ELSE 'ERROR: User not found.' 
                    END AS LoginStatus
                    FROM [{AdminSchema}].AppUser
                    INNER JOIN [{AdminSchema}].Role ON AppUser.RoleId = Role.ID
                    WHERE AppUser.Email = @Email;
    ";

public static string GetUserById => 
        $@"SELECT *
                     FROM [{AdminSchema}].AppUser
                     WHERE ID = @UserId;
    ";

public static string GetLastPasswordChangedDate => 
        $@"SELECT LastPasswordChanged, CreatedDate
                      FROM [{AdminSchema}].AppUser
                      WHERE ID = @UserId;
    ";

    // PASSWORD POLICY / HISTORY

public static string GetLatestPasswordPolicy =>
        $@"SELECT TOP 1 LastPassword
                      FROM [{AdminSchema}].PasswordPolicy
                      ORDER BY CreatedDate DESC;
    ";

public static string GetLastPasswordHistory =>
        $@"SELECT TOP (@LastPasswordsCount) OldPassword
                          FROM [{AdminSchema}].UserPasswordHistory
                          WHERE UserId = @UserId
                          ORDER BY ChangedDate DESC;
    ";

public static string InsertPasswordHistory =>
       $@"INSERT INTO [{AdminSchema}].UserPasswordHistory
                     (
                         UserId,
                         OldPassword,
                         ChangedDate
                     )
                     VALUES
                     (
                         @UserId,
                         @OldPassword,
                         GETDATE()
                     );";

public static string UpdateUserPassword => 
       $@"UPDATE [{AdminSchema}].AppUser
                   SET 
                   Password = @Password,
                   LastPasswordChanged = GETUTCDATE(),
                   IsFirstPasswordChange = CASE 
                   WHEN @ClearFirstPasswordChange = 1 THEN 0
                   ELSE IsFirstPasswordChange
                   END
                   WHERE ID = @UserId;
    ";

 public static string GetLastPasswordChanged =>
        $@"SELECT LastPasswordChanged
                        FROM [{AdminSchema}].AppUser
                        WHERE ID = @UserId;
    ";

public static string GetLatestPasswordPolicyFull =>
        $@"SELECT TOP 1 *
                        FROM [{AdminSchema}].PasswordPolicy
                        ORDER BY ID DESC;
    ";

    // USER SESSIONS

public static string DeleteUserSessionsByUserId => 
        $@"DELETE 
                        FROM [{AdminSchema}].UserSessions
                        WHERE UserId = @UserId;
    ";

public static string InsertUserSession =
        $@"INSERT INTO [{AdminSchema}].UserSessions
                           (
                               SessionId,
                               UserId,
                               JwtToken,
                               CreatedDate,
                               ExpiryDate,
                               RememberMe,
                               IpAddress,
                               UserAgent,
                               IsActive,
                               LastAccessedDate
                           )
                           VALUES
                           (
                               @SessionId,
                               @UserId,
                               @JwtToken,
                               @CreatedDate,
                               @ExpiryDate,
                               @RememberMe,
                               @IpAddress,
                               @UserAgent,
                               @IsActive,
                               @LastAccessedDate
                           );";

public static string UpdateSessionTokenAndLastAccess =>
        $@"UPDATE [{AdminSchema}].UserSessions
                  SET 
                 JwtToken = @JwtToken,
                 LastAccessedDate = @CurrentTime
                 WHERE SessionId = @SessionId AND IsActive = 1;
    ";

public static string GetActiveSession => 
        $@"SELECT *
                      FROM [{AdminSchema}].UserSessions
                      WHERE SessionId = @SessionId AND IsActive = 1;
    ";

public static string ValidateSession =>
        $@"SELECT COUNT(1)
                     FROM [{AdminSchema}].UserSessions
                     WHERE SessionId = @SessionId
                     AND IsActive = 1
                     AND ExpiryDate > @CurrentTime;
    ";

public static string DeactivateSessionById => 
        $@"UPDATE [{AdminSchema}].UserSessions
                     SET
                     IsActive = 0
                     WHERE SessionId = @SessionId;
    ";

public static string DeactivateAllSessionsByUser =>
        $@"UPDATE [{AdminSchema}].UserSessions
                        SET 
                        IsActive = 0
                        WHERE UserId = @UserId AND IsActive = 1;
    ";

public static string UpdateSessionLastAccessed =>
        $@"UPDATE [{AdminSchema}].UserSessions
                     SET 
                     LastAccessedDate = @CurrentTime
                     WHERE SessionId = @SessionId;
    ";

public static string DeleteExpiredOrInactiveSessions => 
        $@"DELETE 
                          FROM [{AdminSchema}].UserSessions
                          WHERE ExpiryDate < @CurrentTime OR IsActive = 0;
    ";

    // OTHER USER QUERIES
public static string GetUserDetailsById =>
        $@"SELECT
                     ID,
                     FirstName,
                     LastName,
                     PhoneNo,
                     Email,
                     RoleId,
                     CreatedBy,
                     CreatedDate,
                     ModifiedBy,
                     ModifiedDate
                     FROM [{AdminSchema}].AppUser
                     WHERE ID = @Id;";
public static string GetNonAdminUsersByRole =>
        $@"SELECT
                     ID,
                     FirstName,
                     LastName,
                     (FirstName + ' ' + LastName) AS Name,
                     PhoneNo,
                     Email,
                     RoleId,
                     IsActive
                     FROM [{AdminSchema}].AppUser
                     WHERE RoleId = @RoleId
                     AND RoleId <> 1;";

public static string GetNonAdminUsersExcludingRole => 
        $@"SELECT
                      ID,
                      (FirstName + ' ' + LastName) AS FirstName
                      FROM [{AdminSchema}].AppUser
                      WHERE COALESCE(RoleId, 0) <> 1
                      AND COALESCE(RoleId, 0) <> @RoleId;";
public static string GetUserByIdExcludingAdmin => 
        $@"SELECT
                         ID,
                         FirstName,
                         LastName,
                         PhoneNo,
                         Email,
                         RoleId,
                         CreatedBy,
                         CreatedDate,
                         ModifiedBy,
                         ModifiedDate,
                         IsActive
                         FROM [{AdminSchema}].AppUser
                        WHERE ID = @Id
                        AND RoleId <> 1;";

public static string InsertAppUser =>
        $@"INSERT INTO [{AdminSchema}].AppUser
                        (
                            FirstName,
                            LastName,
                            PhoneNo,
                            Email,
                            Password,
                            RoleId,
                            CreatedBy,
                            CreatedDate,
                            LastPasswordChanged,
                            IsActive
                        )
                        VALUES
                        (
                            @FirstName,
                            @LastName,
                            @PhoneNo,
                            @Email,
                            @Password,
                            @RoleId,
                            @CreatedBy,
                            @CreatedDate,
                            GETDATE(),
                            @IsActive
                        );";

public static string DeleteUserToken =>
        $@"DELETE 
                      FROM [{AdminSchema}].UserToken
                      WHERE UserId = @Id;
    ";

public static string DeleteUserWithHistory =>
        $@"DELETE 
                     FROM [{AdminSchema}].UserPasswordHistory
                     WHERE UserId = @Id;

                     DELETE FROM [{AdminSchema}].UserSessions
                     WHERE UserId = @Id;
                     
                     DELETE FROM [{AdminSchema}].AppUser
                     WHERE ID = @Id
                       AND RoleId <> 1;
";
}