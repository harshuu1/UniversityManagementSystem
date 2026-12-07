using Entities.Enums;

namespace Application.Modules.RestPushIntegration.Queries
{
    public class RestPushIntegrationSQLQuery
    {

        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        private static string AdminConfig = DatabaseSchema.Config.ToString();

        #region GET

public static string GetIntegrationById = 
           $@"SELECT *
                      FROM [{AdminSchema}].RestPushIntegrationHeader
                      WHERE ID = @Id";

public static string GetAllDetailConfiguration = 
           $@" SELECT * 
                     FROM [{AdminSchema}].RestPushIntegrationDetail";

public static string GetTableIdFromHeader = 
            $@" select * 
                       FROM [{AdminSchema}]. RestPushIntegrationHeader
                       where Id=@Id";

public static string GetDetailTableTableId = 
            $@"SELECT
                          t.Id      AS DetailTableId,
                          t.Id      AS Entity,
                          parent.Id AS ParentTableId,
                          t.Name    AS DetailTableName,
                          parent.Name AS HeaderTableName
                          FROM [{AdminConfig}].TableDefination t
                          INNER JOIN [{AdminConfig}].TableDefination parent
                          ON t.ParentId = parent.Id
                          WHERE parent.Id = @TableId";

public static string CheckDuplicate = 
            $@"SELECT COUNT(1)
                        FROM [{AdminSchema}].RestPushIntegrationHeader
                        WHERE Name = @Name
                        AND (@Id IS NULL OR ID <> @Id);";
public static string GetJsonKeysByHeadreId = 
            $@" SELECT RequestJsonTemplate 
                         FROM [{AdminSchema}].RestPushIntegrationHeader 
                         WHERE ID = @Id";

public static string HasDetailRecordsByHeaderId = 
            $@" SELECT COUNT(*) 
                            FROM [{AdminSchema}].RestPushIntegrationDetail
                            WHERE HeaderID = @HeaderID AND (RequestParam IS NOT NULL)";

public static string GetDynamicQuery = 
            $@"SELECT DynamicQuery 
                             FROM [{AdminSchema}]. PredefinedQueries 
                             WHERE Id = @Id";

        public static string GetByQueryTypeName =
            $@"SELECT
            pq.ID,
            pq.Name,
            pq.ParentId
        FROM [{AdminSchema}].PredefinedQueries pq
        INNER JOIN [{AdminSchema}].QueryType qt
            ON pq.QueryTypeId = qt.Id
        WHERE qt.Name = 'Reports'
          AND pq.ParentId IS NULL
          AND pq.QueryRole = 1";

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
                               RawBodyType,
                               Offset
                           FROM [{AdminSchema}].RESTPushIntegrationRequestParameters
                           WHERE HeaderID = @HeaderID
                           ORDER BY SortOrder, ID";

public static string ExistingDetailIds = 
            $@" SELECT DetailEntityId 
                                 FROM [{AdminSchema}].RestPushIntegrationDetail 
                                 WHERE HeaderID = @HeaderID AND 
                                 DetailEntityId IS NOT NULL";

public static string GetFieldsByTableId = 
           $@"SELECT
                                   f.Id          AS FieldId,
                                   f.Name        AS TableFieldName,
                                   f.Name        AS DetailTableFieldName,
                                   f.DisplayName AS DisplayName,
                                   f.TypeId      AS TypeId,
                                   t.ID          AS TableId
                                   FROM [{AdminConfig}].FieldDefination f
                                   INNER JOIN [{AdminConfig}].TableDefination t
                                   ON f.TableId = t.ID
                                   WHERE t.ID = @TableId";

public static string GetFieldTypeMapByQuery = 
           $@"SELECT f.Name, 
                     f.TypeId 
                     FROM [{AdminConfig}].FieldDefination f";

public static string GetDetailInfo = 
            $@"SELECT      
                           HeaderID,
                           DetailEntityId, 
                           DetailQueryId 
                           FROM[{AdminSchema}]. RestPushIntegrationDetail 
                           WHERE ID = @Id";

public static string CountDetailRecords =
            $@" SELECT COUNT(*) 
                        FROM [{AdminSchema}].RestPushIntegrationDetail 
                        WHERE HeaderID = @HeaderID AND (DetailEntityId =@DetailEntityId OR DetailQueryId = @DetailQueryId)";

public static string GetPlaceholderRecord = 
            $@"SELECT TOP 1
                              ID
                            FROM [{AdminSchema}].RestPushIntegrationDetail
                            WHERE HeaderID = @HeaderID
                            AND (
                                  (DetailEntityId = @DetailEntityId AND @DetailEntityId IS NOT NULL)
                               OR (DetailQueryID  = @DetailQueryID  AND @DetailQueryID  IS NOT NULL)
                                )
                            AND RequestParam IS NULL
                            AND HeaderFieldID IS NULL
                            AND DetailFieldID IS NULL
                            AND QueryFieldName IS NULL";
public static string DuplicateMappingCheck = 
            $@"SELECT
                           COUNT(1)
                           FROM [{AdminSchema}].RestPushIntegrationDetail
                           WHERE HeaderID = @HeaderID
                           AND (@ID IS NULL OR ID <> @ID)
                           AND (
                               (@RequestParam IS NOT NULL AND RequestParam = @RequestParam)
                            OR (@HeaderFieldID IS NOT NULL AND HeaderFieldID = @HeaderFieldID)
                            OR (@DetailFieldID IS NOT NULL AND DetailFieldID = @DetailFieldID)
                            OR (@QueryFieldName IS NOT NULL AND QueryFieldName = @QueryFieldName)
                            OR (@DetailQueryFieldName IS NOT NULL AND DetailQueryFieldName = @DetailQueryFieldName)
                             );";

        public static string GetDetailQueryByParentID = $@" SELECT 
    pq.Id AS DetailQueryId, 
    pq.Id AS QueryId, 
    pd.HeaderQueryId AS ParentQueryId,  
    pq.Name AS DetailQueryName
    FROM [{AdminSchema}].PredefinedQueryDetails pd
    INNER JOIN [{AdminSchema}].PredefinedQueries pq 
        ON pd.DetailQueryId = pq.Id
    WHERE pd.HeaderQueryId = @queryId
    ORDER BY pd.SortOrder";

public static string ExistingDetailQueryIds =
            $@"SELECT DetailQueryID 
                             FROM [{AdminSchema}].RestPushIntegrationDetail 
                             WHERE HeaderID = @HeaderID
                             AND DetailQueryID IS NOT NULL";

public static string DeleteDetailQueries = 
            $@"DELETE 
                             FROM [{AdminSchema}].RestPushIntegrationDetail
                             WHERE HeaderID = @HeaderID
                             AND DetailQueryID IN @ToDelete";
        #region Filteration Query
public static string BaseQuery = 
            $@" SELECT 
                         id,
                         name 
                         FROM [{AdminSchema}].RestPushIntegrationHeader ";

public static string CountQuery = 
            $@" SELECT COUNT(*) 
                          FROM [{AdminSchema}].RestPushIntegrationHeader ";

public static string CountQueryDetail = 
            $@"SELECT COUNT(*)
                            FROM [{AdminSchema}].RestPushIntegrationDetail d
                            INNER JOIN [{AdminSchema}].RestPushIntegrationHeader r ON r.ID = d.HeaderID
                            LEFT JOIN [{AdminConfig}].TableDefination t ON r.Entity = t.ID
                            LEFT JOIN [{AdminConfig}].TableDefination t2 ON d.DetailEntityId = t2.ID
                            LEFT JOIN [{AdminConfig}].FieldDefination f1 ON f1.ID = d.HeaderFieldID
                            LEFT JOIN [{AdminConfig}].FieldDefination f2 ON f2.ID = d.DetailFieldID
                            LEFT JOIN [{AdminSchema}].PredefinedQueries p1 ON r.QueryID = p1.ID 
                             WHERE d.HeaderID = @HeaderID";

public static string BaseQueryDetail = 
            $@"SELECT 
                            d.ID,
                            d.HeaderID,
                            d.HeaderFieldID,
                            d.DetailFieldID,
                            d.DetailEntityId,
                            d.RequestParam,
                            d.DetailObjectName,
                            d.QueryFieldName,
                            d.DetailQueryID,
                            d.DetailQueryFieldName, 
                            r.Entity,
                            r.QueryID,
                            t.Name AS EntityName,
                            t2.Name AS DetailTableName,
                            t2.ID AS DetailTableId,
                            p1.Name AS HeaderQueryName,       
                            f1.Name AS HeaderFieldName,
                               f2.Name AS DetailFieldName
                           FROM  [{AdminSchema}].RestPushIntegrationDetail d
                           INNER JOIN [{AdminSchema}].RestPushIntegrationHeader r ON r.ID = d.HeaderID
                           LEFT JOIN [{AdminConfig}].TableDefination t ON r.Entity = t.ID
                           LEFT JOIN [{AdminConfig}].TableDefination t2 ON d.DetailEntityId = t2.ID
                           LEFT JOIN [{AdminConfig}].FieldDefination f1 ON f1.ID = d.HeaderFieldID
                           LEFT JOIN [{AdminConfig}].FieldDefination f2 ON f2.ID = d.DetailFieldID
                           LEFT JOIN [{AdminSchema}].PredefinedQueries p1 ON r.QueryID = p1.ID
                           WHERE d.HeaderID = @HeaderID";



public static string GetDetailByHeaderId => 
            $@"SELECT *
                      FROM [{AdminSchema}].RestPushIntegrationDetail
                      WHERE HeaderID = @HeaderID";

public static string GetHeaderWithDetailsByHeaderId => 
            $@"SELECT
                       d.*,
                       h.QueryId,
                       h.Entity
                       FROM [{AdminSchema}].RestPushIntegrationHeader h
                       LEFT JOIN [{AdminSchema}].RestPushIntegrationDetail d
                       ON d.HeaderID = h.Id
                       WHERE h.Id = @HeaderID";

        #endregion Filteration Query

        #endregion

        public static string InsertDetailQuery =>
             $@"INSERT INTO [{AdminSchema}].RestPushIntegrationDetail
                     (
                         HeaderID,
                         DetailQueryID,
                         CreatedBy,
                         CreatedDate
                     )
                     VALUES
                     (
                         @HeaderID,
                         @DetailQueryID,
                         @CreatedBy,
                         @CreatedDate
                     )";
                     
        #region POST & PUT
        
public static string CreateIntegration => 
             $@"INSERT INTO [{AdminSchema}].RestPushIntegrationHeader
                       (
                           Name,
                           Description,
                           AuthenticationType,
                           APIURL,
                           APIKeyName,
                           APIKeyValue,
                           LoginAPIURL,
                           KeyNameOfUserName,
                           KeyValueOfUserName,
                           KeyNameOfPassword,
                           KeyValueOfPassword,
                           TokenKeyNameAfterLogin,
                           TokenNameOAuth,
                           GrantType,
                           AccessTokenURL,
                           ClientID,
                           Scope,
                           ClientSecret,
                           ClientAuthentication,
                           OAuthTokenKey,
                           TaskEnabled,
                           StartDate,
                           EndDate,
                           RecurrenceRule,
                           RecurrenceRuleForProcess,
                           FilterQuery,
                           BasicAuthUsername,
                           BasicAuthPassword,
                           RequestJsonTemplate,
                           ParameterType,
                           LastRun,
                           JsonFileName,
                           ApiUrlverb,
                           CreatedBy,
                           CreatedDate
                       )
                       VALUES
                       (
                           @Name,
                           @Description,
                           @AuthenticationType,
                           @APIURL,
                           @APIKeyName,
                           @APIKeyValue,
                           @LoginAPIURL,
                           @KeyNameOfUserName,
                           @KeyValueOfUserName,
                           @KeyNameOfPassword,
                           @KeyValueOfPassword,
                           @TokenKeyNameAfterLogin,
                           @TokenNameOAuth,
                           @GrantType,
                           @AccessTokenURL,
                           @ClientID,
                           @Scope,
                           @ClientSecret,
                           @ClientAuthentication,
                           @OAuthTokenKey,
                           @TaskEnabled,
                           @StartDate,
                           @EndDate,
                           @RecurrenceRule,
                           @RecurrenceRuleForProcess,
                           @FilterQuery,
                           @BasicAuthUsername,
                           @BasicAuthPassword,
                           @RequestJsonTemplate,
                           @ParameterType,
                           @LastRun,
                           @JsonFileName,
                           @ApiUrlverb,
                           @CreatedBy,
                           @CreatedDate
                       );
                       
                       SELECT CAST(SCOPE_IDENTITY() AS INT);";

public static string CreateRequestParameter = 
             $@"INSERT INTO [{AdminSchema}].RESTPushIntegrationRequestParameters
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

public static string InsertDetailRecord =
             $@"INSERT INTO [{AdminSchema}].RestPushIntegrationDetail
                             (
                                 HeaderID,
                                 DetailEntityId,
                                 CreatedBy,
                                 CreatedDate
                             )
                             VALUES
                             (
                                 @HeaderID,
                                 @DetailEntityId,
                                 @CreatedBy,
                                 @CreatedDate
                             )";
public static string InsertControlMapping = 
             $@"INSERT INTO [{AdminSchema}].RestPushIntegrationDetail
                           (
                               HeaderID,
                               HeaderFieldID,
                               DetailEntityId,
                               RequestParam,
                               DetailFieldID,
                               DetailObjectName,
                               QueryFieldName,
                               DetailQueryID,
                               DetailQueryFieldName,
                               CreatedBy,
                               CreatedDate
                           )
                           VALUES
                           (
                               @HeaderID,
                               @HeaderFieldID,
                               @DetailEntityId,
                               @RequestParam,
                               @DetailFieldID,       
                               @DetailObjectName,  
                               @QueryFieldName,
                               @DetailQueryID,
                               @DetailQueryFieldName,
                               @CreatedBy,
                               @CreatedDate
                           )";


public static string UpdateIntegration =
             $@"UPDATE [{AdminSchema}]. RestPushIntegrationHeader
                            SET
                            Name = @Name,
                            Description = @Description,
                            AuthenticationType = @AuthenticationType,
                            APIURL = @APIURL,
                            APIKeyName = @APIKeyName,
                            APIKeyValue = @APIKeyValue,
                            LoginAPIURL = @LoginAPIURL,
                            KeyNameOfUserName = @KeyNameOfUserName,
                            KeyValueOfUserName = @KeyValueOfUserName,
                            KeyNameOfPassword = @KeyNameOfPassword,
                            KeyValueOfPassword = @KeyValueOfPassword,
                            TokenKeyNameAfterLogin = @TokenKeyNameAfterLogin,
                            TokenNameOAuth = @TokenNameOAuth,
                            GrantType = @GrantType,
                            AccessTokenURL = @AccessTokenURL,
                            ClientID = @ClientID,
                            Scope = @Scope,
                            ClientSecret = @ClientSecret,
                            ClientAuthentication = @ClientAuthentication,
                            OAuthTokenKey = @OAuthTokenKey,
                            TaskEnabled = @TaskEnabled,
                            StartDate = @StartDate,
                            RecurrenceRule = @RecurrenceRule,
                            RecurrenceRuleForProcess = @RecurrenceRuleForProcess,
                            FilterQuery = @FilterQuery,
                            BasicAuthUsername = @BasicAuthUsername,
                            BasicAuthPassword = @BasicAuthPassword,
                            RequestJsonTemplate = @RequestJsonTemplate,
                            ParameterType = @ParameterType,
                            LastRun = @LastRun,
                            ApiUrlverb = @ApiUrlverb,
                            ModifiedBy = @ModifiedBy,
                            jsonFileName = @jsonFileName,
                            ModifiedDate = @ModifiedDate,
                            EndDate = @EndDate
                            WHERE ID = @ID;
        ";
public static string ClearDetailConfiguration =
             $@"UPDATE [{AdminSchema}].RestPushIntegrationDetail
                               SET 
                               RequestParam = NULL,
                               HeaderFieldID = NULL,
                               DetailFieldID = NULL,
                               DetailQueryFieldName = NULL,
                               QueryFieldName = NULL,
                               ModifiedBy = NULL,
                               ModifiedDate = GETDATE()
                               WHERE ID = @Id";


        
public static string UpdateHeader = 
             $@"UPDATE [{AdminSchema}].RestPushIntegrationHeader
                           SET
                           Entity = @Entity,
                           QueryID = @QueryID,
                           FilterQuery = @FilterQuery
                           WHERE ID = @HeaderID";
       
public static string UpdateDetailRecord = 
            $@"UPDATE [{AdminSchema}].RestPushIntegrationDetail
                         SET
                         ModifiedBy = @ModifiedBy,
                         ModifiedDate = @ModifiedDate
                         WHERE
                         HeaderID = @HeaderID
                         AND DetailEntityId IN @DetailEntityCollection";
public static string UpdateRequestParameter = 
            $@" UPDATE [{AdminSchema}]. RESTPushIntegrationRequestParameters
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
public static string UpdateControlMapping = 
            $@"UPDATE [{AdminSchema}].RestPushIntegrationDetail
                    SET
                    RequestParam = @RequestParam,
                    HeaderFieldID = @HeaderFieldID,
                    DetailFieldID = @DetailFieldID,
                    QueryFieldName = @QueryFieldName,
                    DetailObjectName = @DetailObjectName,
                    DetailQueryID = @DetailQueryID,
                    DetailQueryFieldName = @DetailQueryFieldName,
                    ModifiedBy = @ModifiedBy,
                    ModifiedDate = @ModifiedDate
                    WHERE ID = @ID";

        #endregion

        #region DELETE

       
public static string DeleteDetailEntities =
            $@"DELETE
                       FROM [{AdminSchema}].RestPushIntegrationDetail
                       WHERE
                       HeaderID = @HeaderID
                       AND DetailEntityId IN @ToDelete";
        
public static string DeleteIntegration => 
            $@"DELETE
                      FROM [{AdminSchema}].RestPushIntegrationHeader
                      WHERE ID = @Id";

       
public static string DeleteRequestParameter => 
            $@"DELETE
                     FROM [{AdminSchema}].RESTPushIntegrationRequestParameters
                     WHERE ID = @ID";

public static string DeleteDetailConfigurationByHeaderId => 
            $@"DELETE
                     FROM [{AdminSchema}].RestPushIntegrationDetail
                     WHERE HeaderID = @HeaderID";

        
public static string DeleteHeaderDetailConfigurationByHeaderId => 
            $@"BEGIN TRANSACTION;

                    DELETE
                    FROM [{AdminSchema}].RestPushIntegrationDetail
                    WHERE HeaderID = @HeaderID;

                    UPDATE [{AdminSchema}].RestPushIntegrationHeader
                    SET
                        QueryId = NULL,
                        Entity = NULL
                    WHERE Id = @HeaderID;
                    
                    COMMIT TRANSACTION;";
        
public static string DeleteDetailConfiguration = 
            $@"DELETE
                    FROM [{AdminSchema}].RestPushIntegrationDetail
                    WHERE ID = @Id";
        #endregion


        #region Task Status
public static string TaskStatusBaseQuery = 
            $@"SELECT 
                       ITS.ID,
                       ITS.IntegrationID,
                       ITS.Integration_Runtime,
                       ITS.Integration_Last_Runtime,
                       ITS.Integration_Last_Run_Status,
                       ITS.Executed,
                       ITS.IntegrationType,
                       CASE 
                           WHEN ITS.Integration_Last_Run_Status = 4 
                           THEN IIL.LogMessage 
                           ELSE NULL 
                       END AS LogMessage,
                      S.Name AS StatusName
                   FROM [{AdminSchema}].[IntegrationTaskStatus] ITS
                   LEFT JOIN [{AdminSchema}].[IntegrationImportLog] IIL
                       ON CAST(ITS.IntegrationID AS INT) = CAST(IIL.IntegrationHeaderID AS INT)
                       AND CAST(ITS.ID AS INT) = CAST(IIL.IntegrationStatusId AS INT)
                   LEFT JOIN [{AdminSchema}].[Status] S  
                       ON ITS.Integration_Last_Run_Status = S.Id
                   WHERE ITS.IntegrationType = @IntegrationType
                     AND ITS.IntegrationID = @IntegrationId ";

public static string TaskStatusCountQuery = 
            $@"SELECT COUNT(1)
                          FROM [{AdminSchema}].IntegrationTaskStatus
                          WHERE IntegrationID = @IntegrationId
                            AND IntegrationType = @IntegrationType
            ";

        //public static string TaskStatusByIntegration = $@" SELECT
        //        ID,
        //        IntegrationID,
        //        Integration_Runtime,
        //        Integration_Last_Runtime,
        //        Integration_Last_Run_Status,
        //        Executed,
        //        IntegrationType
        //    FROM [{AdminSchema}].IntegrationTaskStatus
        //    WHERE IntegrationID = @IntegrationId
        //      AND IntegrationType = @IntegrationType";
        #endregion
    }
}

