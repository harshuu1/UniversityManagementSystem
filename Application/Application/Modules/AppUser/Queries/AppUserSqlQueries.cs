
using Entities.Enums;

namespace Application.Modules.AppUser.Queries;

public class AppUserSqlQueries
{

    private static string AdminSchema = DatabaseSchema.Admin.ToString();

    // SELECT QUERIES

    // Get non-admin users of a specific role
public static string GetNonAdminUsers => 
                 $@"SELECT
                               ID,
                               FirstName,
                               LastName,
                               (FirstName + ' ' + LastName) AS Name,
                               PhoneNo,
                               Email,
                               RoleId,
                               IsActive,
                               IsFirstPasswordChange,
                               CreatedBy,
                               CreatedDate,
                               ModifiedBy,
                               ModifiedDate
                              FROM [{AdminSchema}].AppUser
                              WHERE RoleId <> 1;";

    // Get non-admin users of a specific role
public static string GetNonAdminUsersByRole =>
                 $@"SELECT
                                ID,
                                FirstName,
                                LastName,
                                (FirstName + ' ' + LastName) AS Name,
                                PhoneNo,
                                Email,
                                RoleId,
                                IsActive,
                                IsFirstPasswordChange
                                FROM [{AdminSchema}].AppUser
                                WHERE RoleId = @RoleId
                                AND RoleId <> 1;";

    // Get non-admin users excluding a specific role
public static string GetNonAdminUsersExcludingRole =>
                 $@"SELECT
                                  ID,
                                  (FirstName + ' ' + LastName) AS FirstName
                                  FROM [{AdminSchema}].AppUser
                                  WHERE COALESCE(RoleId, 0) <> 1
                                  AND COALESCE(RoleId, 0) <> @RoleId;";
    // Get user by ID excluding admin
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
                                 IsActive,
                                 IsFirstPasswordChange
                                 FROM [{AdminSchema}].AppUser
                                 WHERE ID = @Id
                                 AND RoleId <> 1;";

    // Get user by email
public static string GetUserByEmail =>
                 $@"SELECT * 
                             FROM [{AdminSchema}].AppUser
                             WHERE Email = @Email;
    ";

    // Get user by email excluding current user
public static string GetUserByEmailExcludingSameUser =>
                 $@"SELECT COUNT(1) 
                            FROM [{AdminSchema}].AppUser
                            WHERE Email = @Email AND Id <> @UserId;
    ";

    #region Filteration Query


public static string BaseQuery = 
                 $@"SELECT
                                ID,
                                FirstName,
                                LastName,
                                (FirstName + ' ' + LastName) AS Name,
                                PhoneNo,
                                Email,
                                RoleId,
                                IsActive,
                                IsFirstPasswordChange,
                                CreatedBy,
                                CreatedDate,
                                ModifiedBy,
                                ModifiedDate
                               FROM [{AdminSchema}].AppUser
                               WHERE RoleId <> 1";
public static string CountQuery => 
                 $@"Select Count(*)
                               From [{AdminSchema}].AppUser 
                               WHERE RoleId <> 1 ";
    #endregion Filteration Query

    // INSERT QUERIES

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
                             IsActive,
                             IsFirstPasswordChange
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
                             @IsActive,
                             @IsFirstPasswordChange
                         );
                         
                         DECLARE @NewUserId INT = CAST(SCOPE_IDENTITY() AS INT);
                         
                         SELECT
                             u.*,
                             r.IsAdministrator
                         FROM [{AdminSchema}].AppUser u
                         INNER JOIN [{AdminSchema}].Role r
                             ON r.ID = u.RoleId
                         WHERE u.ID = @NewUserId;
";

    // UPDATE QUERIES

    public static string UpdateUser =>
             $@"UPDATE [{AdminSchema}].AppUser
                     SET 
                     RoleID = @RoleId,
                     FirstName = @FirstName,
                     LastName = @LastName,
                     PhoneNo = @PhoneNo,
                     ModifiedBy = @ModifiedBy,
                     ModifiedDate = @ModifiedDate,
                     IsActive = @IsActive,
                     IsFirstPasswordChange=@IsFirstPasswordChange
                     WHERE ID = @id;
    ";

public static string UpdateUsersRole =>
             $@"UPDATE [{AdminSchema}].AppUser
                         SET 
                         RoleID = @RoleId
                         WHERE ID IN @UserIds;
    ";

    // DELETE QUERIES

public static string DeleteUserToken =>
            $@"DELETE
                        FROM [{AdminSchema}].UserToken
                        WHERE UserId = @ID;
    ";


public static string DeleteUserSessions =>
           $@"DELETE
                        FROM [{AdminSchema}].UserSessions
                        WHERE UserId = @ID;
    ";

    // Delete user fully (history + sessions + non-admin user)
public static string DeleteUserWithHistory =>
           $@" DELETE
                       FROM [{AdminSchema}].UserPasswordHistory
                       WHERE UserId = @id;

                       DELETE FROM [{AdminSchema}].UserSessions
                       WHERE UserId = @id;
                       
                       DELETE FROM [{AdminSchema}].AppUser
                       WHERE ID = @id AND RoleId <> 1;
    ";
}
