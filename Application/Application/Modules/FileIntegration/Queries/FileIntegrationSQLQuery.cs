using Entities.Enums;

namespace Application.Modules.FileIntegration.Queries
{
    public static class FileIntegrationHeaderSQLQuery
    {

        private static string AdminConfig = DatabaseSchema.Config.ToString();

        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        #region GET

     
public static string GetAll => 
           $@"SELECT *
             FROM [{AdminSchema}].FileIntegrationHeader";

       
public static string GetHeaderConfigurationById => 
           $@"SELECT *
               FROM [{AdminSchema}].FileIntegrationHeader
               WHERE Id = @Id";

      
public static string GetAllDetails => 
             $@"SELECT *
                 FROM [{AdminSchema}].FileIntegrationDetail";

public static string GetDetailById =>
           $@"SELECT
                    d.ID,
                    d.HeaderConfigurationID,
                    d.FileFieldName,
                    d.FieldDefinitionID,
                    d.QueryFieldName,
                    f.Name AS FieldDefinationName
               FROM [{AdminSchema}].FileIntegrationDetail d
               LEFT JOIN [{AdminConfig}].FieldDefination f 
                    ON d.FieldDefinitionID = f.ID
               WHERE d.ID = @Id";

public static string InsertDetailConfiguration => 
           $@"INSERT INTO [{AdminSchema}].FileIntegrationDetail
           (
               HeaderConfigurationID,
               FileFieldName,
               CreatedBy,
               CreatedDate,
               FieldDefinitionID,
               QueryFieldName
           )
           VALUES
           (
               @HeaderConfigurationID,
               @FileFieldName,
               @CreatedBy,
               @CreatedDate,
               @FieldDefinitionID,
               @QueryFieldName
           );
           
           SELECT CAST(SCOPE_IDENTITY() AS INT);";
public static string GetLatestSftpCredentials =>
            $@"SELECT TOP 1
                    SFTPHostName,
                    SFTPUserName,
                    SFTPPassword
               FROM [{AdminSchema}].SFTPCredential
               ORDER BY ID DESC";
public static string GetDetailFileIntegrationUsage =>
           $@"SELECT
                    HI.Name AS HeaderIntegrationName,
                    DI.FileFieldName AS DetailIntegrationName
               FROM [{AdminSchema}].FileIntegrationHeader HI
               INNER JOIN [{AdminSchema}].FileIntegrationDetail DI
                    ON DI.HeaderConfigurationID = HI.Id
               WHERE HI.Id = @HeaderIntegrationId";

        #region Filteration Query
public static string CountQuery => 
          $@"SELECT COUNT(*)
              FROM [{AdminSchema}].FileIntegrationHeader f
              LEFT JOIN [{AdminConfig}].TableDefination t
                  ON f.Entity = t.ID
              WHERE (@DirectionType IS NULL OR f.DirectionType = @DirectionType)";

       
public static string BaseQuery => 
          $@"SELECT
            f.*,
            t.Name AS EntityName
        FROM [{AdminSchema}].FileIntegrationHeader f
        LEFT JOIN [{AdminConfig}].TableDefination t
            ON f.Entity = t.ID
        WHERE (@DirectionType IS NULL OR f.DirectionType = @DirectionType)";

public static string CountQueryDetail => 
          $@"SELECT COUNT(*)
             FROM [{AdminSchema}].FileIntegrationDetail d
             INNER JOIN [{AdminSchema}].FileIntegrationHeader h
                 ON d.HeaderConfigurationID = h.ID
             LEFT JOIN [{AdminConfig}].FieldDefination f
                 ON d.FieldDefinitionID = f.ID
                 AND f.TableId = h.Entity
             WHERE d.HeaderConfigurationID = @HeaderId";

        
public static string BaseQueryDetail => 
          $@"SELECT
            d.ID,
            d.HeaderConfigurationID,
            d.FileFieldName,
            d.FieldDefinitionID,
            d.QueryFieldName,
            d.CreatedBy,
            d.ModifiedBy,
            d.CreatedDate,
            d.ModifiedDate,
            f.Name AS FieldDefinationName
        FROM [{AdminSchema}].FileIntegrationDetail d
        INNER JOIN [{AdminSchema}].FileIntegrationHeader h
            ON d.HeaderConfigurationID = h.ID
        LEFT JOIN [{AdminConfig}].FieldDefination f
            ON d.FieldDefinitionID = f.ID
            AND f.TableId = h.Entity
        WHERE d.HeaderConfigurationID = @HeaderId";
        #endregion Filteration Query

        #endregion GET

        #region POST & PUT

public static string UpdateDetailConfiguration =>
          $@"UPDATE [{AdminSchema}].FileIntegrationDetail
               SET
                   HeaderConfigurationID = @HeaderConfigurationID,
                   FileFieldName = @FileFieldName,
                   ModifiedBy = @ModifiedBy,
                   ModifiedDate = @ModifiedDate,
                   FieldDefinitionID = @FieldDefinitionID,
                   QueryFieldName = @QueryFieldName
                WHERE ID = @ID;
                SELECT CAST(@ID AS int);";

        
public static string CreateHeader => 
         $@"INSERT INTO [{AdminSchema}].FileIntegrationHeader
     (
           Name,
           Description,
           SFTPFolder,
           FileName,
           DelimiterCharacter,
           QueryId,
           TaskEnabled,
           StartDate,
           EndDate,
           RecurrenceRule,
           IsAllDay,
           TaskTitle,
           TaskDescription,
           LastRun,
           NetworkFolder,
           SFTPHostName,
           SFTPUserName,
           SFTPPassword,
           DirectionType,
           ExportFolderLocationType,
           CreatedBy,
           CreatedDate
     )
    VALUES
     (
           @Name,
           @Description,
           @SFTPFolder,
           @FileName,
           @DelimiterCharacter,
           @QueryId,
           @TaskEnabled,
           @StartDate,
           @EndDate,
           @RecurrenceRule,
           @IsAllDay,
           @TaskTitle,
           @TaskDescription,
           @LastRun,
           @NetworkFolder,
           @SFTPHostName,
           @SFTPUserName,
           @SFTPPassword,
           @DirectionType,
           @ExportFolderLocationType,
           @CreatedBy,
           @CreatedDate
    );
  
        SELECT CAST(SCOPE_IDENTITY() AS INT);";
public static string UpdateHeader =>
         $@"UPDATE [{AdminSchema}].FileIntegrationHeader 
                SET
                  Name = @Name,
                  DirectionType = @DirectionType,
                  Description = @Description,
                  SFTPFolder = @SFTPFolder,
                  FileName = @FileName,
                  NetworkFolder = @NetworkFolder,
                  DelimiterCharacter = @DelimiterCharacter,
                  Entity = @Entity,
                  QueryId = @QueryId,
                  TaskEnabled = @TaskEnabled,
                  StartDate = @StartDate,
                  EndDate = @EndDate,
                  RecurrenceRule = @RecurrenceRule,
                  RecurrenceRuleForProcess=@RecurrenceRuleForProcess,
                  IsAllDay = @IsAllDay,
                  TaskTitle = @TaskTitle,
                  TaskDescription = @TaskDescription,
                  LastRun = @LastRun,
                  SFTPHostName = @SFTPHostName,
                  SFTPUserName = @SFTPUserName,
                  SFTPPassword = @SFTPPassword,
                  ExportFolderLocationType = @ExportFolderLocationType,
                  FileType = @FileType,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate
                WHERE ID = @ID";


        #endregion POST & PUT

        #region DELETE

        
public static string DeleteHeader => 
        $@"DELETE
          FROM [{AdminSchema}].FileIntegrationHeader
          WHERE ID = @Id;";
      
public static string DeleteDetail => 
        $@"DELETE
          FROM [{AdminSchema}].FileIntegrationDetail
          WHERE Id = @Id;";

        
public static string DeleteByHeaderId => 
         $@"DELETE
           FROM [{AdminSchema}].FileIntegrationDetail
           WHERE HeaderConfigurationID = @HeaderId;";

        #endregion DELETE

        #region VALIDATION

public static string DuplicateMappingCheck =>
         $@"SELECT COUNT(1)
            FROM [{AdminSchema}].FileIntegrationDetail
            WHERE HeaderConfigurationID = @HeaderConfigurationID
              AND (
                   FileFieldName = @FileFieldName
                   OR FieldDefinitionID = @FieldDefinitionID
                   OR QueryFieldName = @QueryFieldName
                  )
              AND (@ID IS NULL OR ID <> @ID);"
;

        
public static string DuplicateNameCheck => 
         $@"SELECT COUNT(1)
             FROM [{AdminSchema}].FileIntegrationHeader
             WHERE Name = @Name
             AND (@ID = 0 OR ID != @ID);";
        #endregion VALIDATION
    }
}