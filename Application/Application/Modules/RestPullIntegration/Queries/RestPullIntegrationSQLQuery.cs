
using Entities.Enums;

namespace Application.Modules.RestPullIntegration.Queries;

public class RestPullIntegrationSQLQuery
{

    private static string AdminSchema = DatabaseSchema.Admin.ToString();
    private static string AdminConfig = DatabaseSchema.Config.ToString();

    #region GET


public static string GetPushJsonTemplateByIntegrationId = 
           $@"SELECT
                     RequestJsonTemplate AS JsonContent,
                     JsonFileName
                     FROM [{AdminSchema}].RestPushIntegrationHeader
                     WHERE ID = @Id
                     AND RequestJsonTemplate IS NOT NULL";


public static string GetPullJsonTemplateByIntegrationId =
           $@"SELECT
                     ResponseTemplate AS JsonContent,
                     JsonFileName
                     FROM [{AdminSchema}].RestPullIntegrationHeader
                     WHERE ID = @Id
                     AND ResponseTemplate IS NOT NULL";



public static string GetAllHeaders = 
           $@"SELECT * 
                  FROM [{AdminSchema}].RestPullIntegrationHeader";

public static string GetHeaderById = 
           $@"SELECT * 
                  FROM [{AdminSchema}].RestPullIntegrationHeader
                  WHERE Id = @Id";

public static string GetHeaderEntity =
           $@"SELECT Entity 
                     FROM [{AdminSchema}].RestPullIntegrationHeader
                     WHERE ID = @HeaderID";


public static string GetDetailTables =
           $@" SELECT DetailTableId
                       FROM [{AdminSchema}].RestPullIntegrationDetail
                       WHERE HeaderID = @HeaderID";

public static string GetExistingDetailRecordId = 
           $@" SELECT TOP 1 ID
                       FROM [{AdminSchema}].RestPullIntegrationDetail
                       WHERE HeaderID = @HeaderID
                       AND DetailTableId = @DetailTableId";

public static string GetPlaceholderRecord = 
           $@"SELECT TOP 1 ID
                       FROM [{AdminSchema}].RestPullIntegrationDetail
                       WHERE HeaderID = @HeaderID
                       AND DetailTableId = @DetailTableId
                       AND ResponseField IS NULL
                       AND EntityFieldId IS NULL
                       AND DetailEntityFieldId IS NULL";

public static string GetDetailInfo = 
           $@"SELECT HeaderID, DetailTableId
                         FROM [{AdminSchema}].RestPullIntegrationDetail
                         WHERE ID = @Id";

public static string GetDetailCountByHeaderAndTable = 
           $@"SELECT COUNT(*)
                            FROM [{AdminSchema}].RestPullIntegrationDetail
                            WHERE HeaderID = @HeaderID
                            AND DetailTableId = @DetailTableId";

public static string GetRequestParametersByHeaderId =
           $@"SELECT 
                      ID,
                      HeaderID,
                      ParameterType,
                      ParameterName,
                      ParameterValue,
                      RequestParameterType,
                      DataType,
                      IsRequired,
                      SortOrder,
                      Description,
                      GraphQLQuery,
                      GraphQLVariables,
                      DateType,
                      Offset
                     FROM [{AdminSchema}].RESTIntegrationParameters
                     WHERE HeaderID = @HeaderID
                     ORDER BY SortOrder, ID";
public static string GetRestPullResponse =
           $@"SELECT RestPullResponse
                       FROM [{AdminSchema}].RestPullIntegrationHeader
                       WHERE Id = @Id";

public static string GetFieldsByTableId = 
           $@"SELECT
                       f.Name AS TableFieldName,
                       f.Name AS DetailTableFieldName,
                       f.Id AS FieldId,
                       t.ID AS TableId,
                       r.RestPullResponse
                       FROM [{AdminConfig}].FieldDefination f
                       INNER JOIN [{AdminConfig}].TableDefination t ON f.TableId = t.ID
                       LEFT JOIN [{AdminSchema}].RestPullIntegrationHeader r
                       ON r.Entity = t.ID
                       AND r.ID = (
                           SELECT TOP 1 ID
                           FROM [{AdminSchema}].RestPullIntegrationHeader
                           WHERE Entity = t.ID
                           ORDER BY ID ASC
                       )
                   WHERE t.ID = @TableId";

public static string JsonResponseAnalysis => 
           $@"SELECT 
                        RestPullResponse,
                        CASE 
                            WHEN RestPullResponse IS NULL OR LTRIM(RTRIM(RestPullResponse)) = '' THEN 'empty'
                            WHEN ISJSON(RestPullResponse) = 0 THEN 'primitive'
                            WHEN SUBSTRING(LTRIM(RestPullResponse), 1, 1) = '[' THEN 'array'
                            WHEN SUBSTRING(LTRIM(RestPullResponse), 1, 1) = '{{' THEN 'object'
                            ELSE 'unknown'
                            END AS ResponseType
                            FROM [{AdminSchema}].RestPullIntegrationHeader 
                            WHERE ID = @TableId";

public static string JsonResponseExtraction =
           $@"SELECT RestPullResponse
                            FROM [{AdminSchema}].RestPullIntegrationHeader
                            WHERE ID = @TableId";



public static string GetTableIdFromHeader = 
            $@"SELECT 
                         * 
                          FROM [{AdminSchema}].RestPullIntegrationHeader
                          WHERE Id = @Id";

public static string HasDetailRecords =
            $@" SELECT COUNT(1)
                          FROM [{AdminSchema}].RestPullIntegrationDetail
                          WHERE HeaderID = @HeaderID";

public static string GetDetailTable = 
            $@"SELECT 
                         t.Id AS DetailTableId,
                         t.Id AS Entity,
                         parent.Id AS ParentTableId,
                         t.Name AS DetailTableName,
                         parent.Name AS HeaderTableName
                         FROM [{AdminConfig}].TableDefination t
                         INNER JOIN [{AdminConfig}].TableDefination parent ON t.ParentId = parent.Id
                         WHERE parent.Id = @TableId";

    #region Filteration Query
public static string CountQuery => 
            $@"SELECT 
                       COUNT(*)
                          FROM [{AdminSchema}].RestPullIntegrationHeader";
   
public static string BaseQuery =>
            $@"SELECT
                          id,
                          name
                          FROM [{AdminSchema}].RestPullIntegrationHeader";
   
public static string CountQueryDetail => 
            $@"SELECT COUNT(*)
                         FROM [{AdminSchema}].RestPullIntegrationDetail d
                         INNER JOIN [{AdminSchema}].RestPullIntegrationHeader r
                             ON r.ID = d.HeaderID
                         LEFT JOIN [{AdminConfig}].TableDefination t
                             ON r.Entity = t.ID
                         LEFT JOIN [{AdminConfig}].TableDefination t1
                             ON d.DetailTableId = t1.ID
                         LEFT JOIN [{AdminConfig}].FieldDefination fEntity
                             ON fEntity.ID = d.EntityFieldId
                         LEFT JOIN [{AdminConfig}].FieldDefination fDetail
                             ON fDetail.ID = d.DetailEntityFieldId
                         WHERE d.HeaderID = @HeaderID";
public static string BaseQueryDetail =>
            $@"SELECT
                           d.ID as Id,
                           d.HeaderID,
                           d.ResponseField,
                           d.EntityFieldId,
                           d.DetailEntityFieldId,
                           d.DetailTableId,
                           d.DetailObjectName, 
                           d.HeaderTableFieldDefaultValue,
                           d.DetailTableFieldDefaultValue,
                           r.Entity,
                           t.Name AS EntityName,
                           t1.Name AS DetailTableName,
                           fEntity.Name AS TableFieldName,
                           fDetail.Name AS DetailTableFieldName
                            FROM [{AdminSchema}]. RestPullIntegrationDetail d
                            INNER JOIN [{AdminSchema}].RestPullIntegrationHeader r ON r.ID = d.HeaderID
                           LEFT JOIN [{AdminConfig}].TableDefination t ON r.Entity = t.ID
                           LEFT JOIN [{AdminConfig}].TableDefination t1 ON d.DetailTableId = t1.ID
                           LEFT JOIN [{AdminConfig}].FieldDefination fEntity ON fEntity.ID = d.EntityFieldId
                           LEFT JOIN [{AdminConfig}].FieldDefination fDetail ON fDetail.ID = d.DetailEntityFieldId
                           where d.HeaderID = @HeaderID";



    #endregion Filteration Query

public static string GetDetailById => 
            $@"SELECT 
                       * 
                       FROM [{AdminSchema}].RestPullIntegrationDetail
                       WHERE HeaderID = @HeaderID";

    #endregion

    #region POST & PUT

public static string InsertHeader => 
             $@"INSERT INTO [{AdminSchema}].RestPullIntegrationHeader
                    (
                        Name,
                        Description,
                        Entity,
                        AuthenticationType,
                        APIURL,
                        ParameterType,
                        ParameterTypeForLoginAPI,
                        APIKeyName,
                        APIKeyValue,
                        LoginAPIURL,
                        KeyNameOfUserName,
                        KeyValueOfUserName,
                        KeyNameOfPassword,
                        KeyValueOfPassword,
                        TokenKeyNameAfterLogin,
                        TokenKeyValueAfterLogin,
                        TokenNameOAuth,
                        GrantType,
                        AccessTokenURL,
                        ClientID,
                        Scope,
                        ClientSecret,
                        ClientAuthentication,
                        OAuthTokenKey,
                        BasicAuthUsername,
                        BasicAuthPassword,
                        ApiUrlverb,
                        RestPullResponse,
                        StartDate,
                        EndDate,
                        RecurrenceRule,
                        TaskEnabled,
                        ResponseMode,
                        ResponseTemplate,
                        jsonFileName,
                        CreatedBy,
                        CreatedDate
                    )
                    VALUES
                    (
                        @Name,
                        @Description,
                        @Entity,
                        @AuthenticationType,
                        @APIURL,
                        @ParameterType,
                        @ParameterTypeForLoginAPI,
                        @APIKeyName,
                        @APIKeyValue,
                        @LoginAPIURL,
                        @KeyNameOfUserName,
                        @KeyValueOfUserName,
                        @KeyNameOfPassword,
                        @KeyValueOfPassword,
                        @TokenKeyNameAfterLogin,
                        @TokenKeyValueAfterLogin,
                        @TokenNameOAuth,
                        @GrantType,
                        @AccessTokenURL,
                        @ClientID,
                        @Scope,
                        @ClientSecret,
                        @ClientAuthentication,
                        @OAuthTokenKey,
                        @BasicAuthUsername,
                        @BasicAuthPassword,
                        @ApiUrlverb,
                        @RestPullResponse,
                        @StartDate,
                        @EndDate,
                        @RecurrenceRule,
                        @TaskEnabled,
                        @ResponseMode,
                        @ResponseTemplate,
                        @jsonFileName,
                        @CreatedBy,
                        @CreatedDate
                    );
                    
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
public static string UpdateHeader => 
             $@"UPDATE [{AdminSchema}].RestPullIntegrationHeader 
                          SET
                          Name = @Name,
                          Description = @Description,
                          Entity = @Entity,
                          AuthenticationType = @AuthenticationType,
                          APIURL = @APIURL,
                          ParameterType = @ParameterType,
                          ParameterTypeForLoginAPI = @ParameterTypeForLoginAPI,
                          APIKeyName = @APIKeyName,
                          APIKeyValue = @APIKeyValue,
                          LoginAPIURL = @LoginAPIURL,
                          KeyNameOfUserName = @KeyNameOfUserName,
                          KeyValueOfUserName = @KeyValueOfUserName,
                          KeyNameOfPassword = @KeyNameOfPassword,
                          KeyValueOfPassword = @KeyValueOfPassword,
                          TokenKeyNameAfterLogin = @TokenKeyNameAfterLogin,
                          TokenKeyValueAfterLogin = @TokenKeyValueAfterLogin,
                          TokenNameOAuth = @TokenNameOAuth,
                          GrantType = @GrantType,
                          AccessTokenURL = @AccessTokenURL,
                          ClientID = @ClientID,
                          Scope = @Scope,
                          ClientSecret = @ClientSecret,
                          ClientAuthentication = @ClientAuthentication,
                          OAuthTokenKey = @OAuthTokenKey,
                          BasicAuthUsername = @BasicAuthUsername,
                          BasicAuthPassword = @BasicAuthPassword,
                          ApiUrlverb = @ApiUrlverb,
                          RestPullResponse = @RestPullResponse,
                          StartDate = @StartDate,
                          EndDate = @EndDate,
                          RecurrenceRule = @RecurrenceRule,
                          TaskEnabled = @TaskEnabled,
                          ResponseMode = @ResponseMode,
                          ResponseTemplate = @ResponseTemplate,
                          jsonFileName = @jsonFileName,
                          ModifiedBy = @ModifiedBy,
                          ModifiedDate = @ModifiedDate
                          WHERE ID = @ID";

public static string UpdateHeaderEntity => 
             $@" UPDATE [{AdminSchema}]. RestPullIntegrationHeader 
                            SET 
                            Entity = @Entity 
                            WHERE ID = @HeaderID";

public static string UpdateDetailRecord => 
             $@" UPDATE [{AdminSchema}]. RestPullIntegrationDetail
                           SET
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = GETDATE()
                           WHERE ID = @ID";

   
public static string InsertDetailRecord =>
             $@"INSERT INTO [{AdminSchema}].RestPullIntegrationDetail
                      (
                          HeaderID,
                          DetailTableId,
                          CreatedBy,
                          CreatedDate
                      )
                      VALUES
                      (
                          @HeaderID,
                          @DetailTableId,
                          @CreatedBy,
                          GETDATE()
                      )";
public static string UpdateFieldMapping => 
             $@"UPDATE [{AdminSchema}]. RestPullIntegrationDetail
                           SET
                           ResponseField = @ResponseField,
                           EntityFieldId = @EntityFieldId,
                           DetailEntityFieldId = @DetailEntityFieldId,
                           DetailObjectName = @DetailObjectName,
                           HeaderTableFieldDefaultValue = @HeaderTableFieldDefaultValue,
                           DetailTableFieldDefaultValue = @DetailTableFieldDefaultValue,
                           ModifiedBy = @CreatedBy,
                           ModifiedDate = GETDATE()
                           WHERE ID = @ID";

    
public static string InsertFieldMapping => 
            $@"INSERT INTO [{AdminSchema}].RestPullIntegrationDetail
                         (
                             HeaderID,
                             EntityFieldId,
                             DetailTableId,
                             ResponseField,
                             DetailObjectName,
                             HeaderTableFieldDefaultValue,
                             DetailTableFieldDefaultValue,
                             DetailEntityFieldId,
                             CreatedBy,
                             CreatedDate
                         )
                         VALUES
                         (
                             @HeaderID,
                             @EntityFieldId,
                             @DetailTableId,
                             @ResponseField,
                             @DetailObjectName,
                             @HeaderTableFieldDefaultValue,
                             @DetailTableFieldDefaultValue,
                             @DetailEntityFieldId,
                             @CreatedBy,
                             GETDATE()
                         )";
    
public static string InsertParameter =>
            $@"INSERT INTO [{AdminSchema}].RESTIntegrationParameters
                        (
                            HeaderID,
                            ParameterType,
                            ParameterName,
                            ParameterValue,
                            RequestParameterType,
                            DataType,
                            IsRequired,
                            SortOrder,
                            Description,
                            GraphQLQuery,
                            GraphQLVariables,
                            DateType,
                            Offset,
                            RawBodyType,
                            CreatedBy,
                            CreatedDate
                        )
                        VALUES
                        (
                            @HeaderID,
                            @ParameterType,
                            @ParameterName,
                            @ParameterValue,
                            @RequestParameterType,
                            @DataType,
                            @IsRequired,
                            @SortOrder,
                            @Description,
                            @GraphQLQuery,
                            @GraphQLVariables,
                            @DateType,
                            @Offset,
                            @RawBodyType,
                            @CreatedBy,
                            @CreatedDate
                        );
                        
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

public static string UpdateParameter => 
            $@"UPDATE [{AdminSchema}].RESTIntegrationParameters
                       SET 
                       ParameterType = @ParameterType,
                       ParameterName = @ParameterName,
                       ParameterValue = @ParameterValue,
                       RequestParameterType = @RequestParameterType,
                       DataType = @DataType,
                       IsRequired = @IsRequired,
                       SortOrder = @SortOrder,
                       Description = @Description,
                       GraphQLQuery = @GraphQLQuery,
                       GraphQLVariables = @GraphQLVariables,
                       DateType = @DateType,
                       Offset = @Offset,
                       RawBodyType = @RawBodyType,
                       ModifiedBy = @ModifiedBy,
                       ModifiedDate = @ModifiedDate
                       WHERE ID = @ID";

public static string ClearDetailInsteadOfDelete => 
            $@"UPDATE [{AdminSchema}].RestPullIntegrationDetail
                       SET 
                       ResponseField = NULL,
                       EntityFieldId = NULL,
                       DetailEntityFieldId = NULL,
                       HeaderTableFieldDefaultValue = NULL,
                       DetailTableFieldDefaultValue = NULL,
                       ModifiedBy = NULL,
                       ModifiedDate = GETDATE()
                       WHERE ID = @Id";

    #endregion

    #region DELETE

public static string DeleteHeader => 
            $@"DELETE
                     FROM [{AdminSchema}].RestPullIntegrationHeader 
                     WHERE Id = @Id";

public static string DeleteDetailTables => 
            $@"DELETE 
                     FROM [{AdminSchema}].RestPullIntegrationDetail 
                     WHERE HeaderID = @HeaderID 
                     AND DetailTableId IN @ToDelete";

public static string DeleteDetail => 
            $@"DELETE
                      FROM [{AdminSchema}]. RestPullIntegrationDetail 
                      WHERE ID = @Id";

public static string DeleteDetailsByHeaderId => 
            $@"DELETE 
                      FROM [{AdminSchema}].RestPullIntegrationDetail 
                      WHERE HeaderID = @HeaderID";

public static string DeleteRequestParametersByHeaderId => 
            $@"DELETE
                       FROM [{AdminSchema}].RESTIntegrationParameters 
                       WHERE ID = @ID";

    #endregion

    #region  VALIDATION 

public static string DuplicateMappingCheck => 
            $@"SELECT COUNT(1)
                    FROM [{AdminSchema}].RestPullIntegrationDetail
                    WHERE HeaderID = @HeaderID
                    AND (@ID IS NULL OR ID <> @ID)
                     AND (
                        (@ResponseField IS NOT NULL AND ResponseField = @ResponseField)
                     OR (@EntityFieldId IS NOT NULL AND EntityFieldId = @EntityFieldId)
                     OR (@DetailEntityFieldId IS NOT NULL AND DetailEntityFieldId = @DetailEntityFieldId)
                  )";

    #endregion
}
