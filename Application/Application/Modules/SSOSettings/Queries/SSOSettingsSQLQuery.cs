using Entities.Enums;

namespace Application.Modules.SSOSettings.Queries
{
    public class SSOSettingsSQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        #region GET
       
public static string GetAll => 
            $@"SELECT *
                FROM [{AdminSchema}].SSOSettings
                ORDER BY Id";
       
public static string GetById => 
            $@"SELECT *
                FROM [{AdminSchema}].SSOSettings
                WHERE Id = @Id";

        #region Filteration Query

    
public static string CountQuery => 
            $@"SELECT COUNT(*)
                 FROM [{AdminSchema}].SSOSettings";


public static string BaseQuery => 
           $@"SELECT 
                Id,
                CertificateStoreLocation,
                CertificateThumbprint,
                ApplySingleSignOnForAllUsers,
                AllowCustomUrlLogin
                FROM [{AdminSchema}].SSOSettings
    ";

        #endregion Filteration Query

        #endregion

        #region POST & PUT

public static string Create => 
           $@"INSERT INTO [{AdminSchema}].SSOSettings
                    (
                        CertificateStoreLocation,
                        CertificateThumbprint,
                        ApplySingleSignOnForAllUsers,
                        AllowCustomUrlLogin,
                        Password
                    )
                    VALUES
                    (
                        @CertificateStoreLocation,
                        @CertificateThumbprint,
                        @ApplySingleSignOnForAllUsers,
                        @AllowCustomUrlLogin,
                        @Password
                    );
                    SELECT CAST(SCOPE_IDENTITY() AS INT)
    ";

public static string Update => 
           $@"UPDATE [{AdminSchema}].SSOSettings
                      SET
                     CertificateStoreLocation = @CertificateStoreLocation,
                     CertificateThumbprint = @CertificateThumbprint,
                     ApplySingleSignOnForAllUsers = @ApplySingleSignOnForAllUsers,
                     AllowCustomUrlLogin = @AllowCustomUrlLogin,
                     Password=@Password
                     
                    WHERE Id = @Id
    ";

        #endregion

    }
}
