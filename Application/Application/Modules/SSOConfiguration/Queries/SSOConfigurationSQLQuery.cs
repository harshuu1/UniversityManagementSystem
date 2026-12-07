using Entities.Enums;

namespace Application.Modules.SS
    .Queries
{
    public static class SSOConfigurationSQLQuery
    {

        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        #region GET
 public static string GetSSOSettingConfiguration => 
          $@"SELECT * 
             FROM [{AdminSchema}].SSOSettings 
             ORDER BY Id";

        public static string GetSSOConfiguration => 
              $@"SELECT * 
                      FROM [{AdminSchema}].SSOConfiguration 
                      ORDER BY Id";

public static string GetSSOConfigurationById =>
              $@"SELECT * 
                     FROM [{AdminSchema}].SSOConfiguration
                     WHERE Id = @Id";
        #endregion

        #region Filteration Query

public static string CountQuery => 
             $@"SELECT COUNT(*) 
                  FROM [{AdminSchema}].SSOConfiguration";
public static string BaseQuery => 
              $@"SELECT 
                    Id,
                    Name,
                    IDPUrl,
                    SSOServiceUrl,
                    IsEnable 
                    FROM [{AdminSchema}].SSOConfiguration";

        #endregion

        #region  POST & PUT        
public static string CreateSSOConfiguration =>
              $@"INSERT INTO [{AdminSchema}].SSOConfiguration
                          (
                              Name,
                              IDPUrl,
                              SSOServiceUrl,
                              IsEnable,
                              CertificateFileName,
                              SSOImagePath,
                              IsSignAuthRequest,
                              IsSignLogoutRequest,
                              WantAssertionSigned,
                              WantAssertionEncrypted,
                              WantLogoutResponseSigned
                          )
                          VALUES
                          (
                              @Name,
                              @IDPUrl,
                              @SSOServiceUrl,
                              @IsEnable,
                              @CertificateFileName,
                              @SSOImagePath,
                              @IsSignAuthRequest,
                              @IsSignLogoutRequest,
                              @WantAssertionSigned,
                              @WantAssertionEncrypted,
                              @WantLogoutResponseSigned
                          );
                          
                          SELECT CAST(SCOPE_IDENTITY() AS INT);
";


public static string UpdateSSOConfiguration => 
             $@"UPDATE [{AdminSchema}].SSOConfiguration
                           SET
                           Name = @Name,
                           IDPUrl = @IDPUrl,
                           SSOServiceUrl = @SSOServiceUrl,
                           IsEnable = @IsEnable,
                           CertificateFileName = @CertificateFileName,
                           SSOImagePath=@SSOImagePath,
                           IsSignAuthRequest = @IsSignAuthRequest,
                           IsSignLogoutRequest = @IsSignLogoutRequest,
                           WantAssertionSigned = @WantAssertionSigned,
                           WantAssertionEncrypted = @WantAssertionEncrypted,
                           WantLogoutResponseSigned = @WantLogoutResponseSigned
                           WHERE Id = @Id";



public static string DeleteSSOConfiguration => 
            $@"DELETE 
                         FROM [{AdminSchema}].SSOConfiguration 
                         WHERE Id = @Id";
    }
}

#endregion