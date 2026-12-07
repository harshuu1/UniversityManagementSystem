
using Entities.Enums;

namespace Application.Modules.XMLIntegration.Queries
{
    public class XmlIntegrationSQLQueries
    {

        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        private static string AdminConfig = DatabaseSchema.Config.ToString();
        #region GET QUERY
       
public static string GetHeaders => 
                 $@"SELECT TOP (1000)
                      Id,
                      Name,
                      Description,
                      SftpFolder,
                      FileName,
                      TaskEnabled,
                      FtpHostName,
                      FtpUserName,
                      FtpPasswordOrKeyFile,
                      StartDate,
                      RecurrenceRule,
                      CreatedDate,
                      ModifiedDate
                      FROM [{AdminSchema}].XmlIntegrationHeader
";
public static string GetAllDetails => 
                 $@"SELECT
                         d.ID,
                         d.HeaderConfigurationID,
                         d.FileFieldName,
                         d.CreatedBy,
                         d.CreatedDate,
                         d.ModifiedBy,
                         d.ModifiedDate,
                         d.FieldDefinitionID,
                         f.Name AS EntityField
                         FROM [{AdminSchema}].XmlIntegrationDetail d
                         LEFT JOIN [{AdminSchema}].XmlIntegrationHeader h
                         ON d.HeaderConfigurationID = h.Id
                         LEFT JOIN [{AdminConfig}].FieldDefination f
                         ON d.FieldDefinitionID = f.ID
                         AND f.TableId = d.EntityId
";
        //public static string GetById => $@" SELECT d.ID,d.HeaderConfigurationID,d.FileFieldName,d.CreatedBy, d.CreatedDate,d.ModifiedBy, d.ModifiedDate, d.FieldDefinitionID, f.Name AS EntityField FROM [{AdminSchema}].XmlIntegrationDetail d LEFT JOIN [{AdminSchema}].XmlIntegrationHeader h ON d.HeaderConfigurationID = h.Id LEFT JOIN [{AdminConfig}].FieldDefination f ON d.FieldDefinitionID = f.ID AND f.TableId = d.EntityId WHERE d.ID = @Id";
public static string GetById => 
                 $@"SELECT
                              d.ID,
                              d.HeaderConfigurationID,
                              d.FileFieldName,
                              d.CreatedBy,
                              d.CreatedDate,
                              d.ModifiedBy,
                              d.ModifiedDate,
                              d.FieldDefinitionID,
                              f.Name AS EntityField
                              FROM [{AdminSchema}].XmlIntegrationDetail d
                              LEFT JOIN [{AdminSchema}].XmlIntegrationHeader h
                              ON d.HeaderConfigurationID = h.Id
                              LEFT JOIN [{AdminConfig}].FieldDefination f
                              ON d.FieldDefinitionID = f.ID
                             AND f.TableId = d.EntityId
                             WHERE d.ID = @Id
";
        
public static string GetXmlIntegrationHeaderById => 
                 $@"SELECT
                       *
                        FROM [{AdminSchema}].XmlIntegrationHeader
                        WHERE Id = @Id
";
        
public static string GetDetailUsage => 
                 $@"SELECT
                                HI.Name AS HeaderIntegrationName,
                                DI.FileFieldName AS DetailIntegrationName,
                                f.Name AS EntityField
                               FROM [{AdminSchema}].XmlIntegrationHeader HI
                               INNER JOIN [{AdminSchema}].XmlIntegrationDetail DI
                                 ON DI.HeaderConfigurationID = HI.Id
                                LEFT JOIN [{AdminConfig}].FieldDefination f
                                ON DI.FieldDefinitionID = f.ID
                               AND f.TableId = DI.EntityId
                               WHERE HI.Id = @HeaderIntegrationId
";
        
public static string GetByHeaderConfigurationID => 
                 $@"SELECT
                                   d.*,
                                   f.Name AS FieldDefinationName,
                                   TD.Name AS EntityName,
                                   TD.ID AS EntityId
                                   FROM [{AdminSchema}].XmlIntegrationDetail d
                                   LEFT JOIN [{AdminSchema}].XmlIntegrationHeader h
                                   ON d.HeaderConfigurationID = h.Id
                                    LEFT JOIN [{AdminConfig}].FieldDefination f
                                   ON d.FieldDefinitionID = f.ID
                                   LEFT JOIN [{AdminConfig}].TableDefination TD
                                   ON TD.ID = h.HeaderEntity
                                   WHERE d.HeaderConfigurationID = @HeaderConfigurationID
";
        
public static string GetAllDetailEntity => 
                 $@"SELECT
                               DetailEntity
                               FROM [{AdminSchema}].XmlIntegrationDetail
                               WHERE HeaderConfigurationID = @HeaderConfigurationID
                               AND DetailEntity IS NOT NULL
";

       
public static string GetplaceholderSql => 
                 $@"SELECT TOP (1)
                              ID
                              FROM [{AdminSchema}].XmlIntegrationDetail
                              WHERE HeaderConfigurationID = @HeaderConfigurationID
                              AND DetailEntity = @DetailEntity
                              AND FileFieldName IS NULL
                              AND FieldDefinitionID IS NULL
                              AND DetailFieldId IS NULL
";
       
public static string GetplaceholderSqlforheader => 
                $@"SELECT TOP (1)
                       ID
                       FROM [{AdminSchema}].XmlIntegrationDetail
                       WHERE HeaderConfigurationID = @HeaderConfigurationID
                       AND DetailEntity IS NULL
                       AND FileFieldName IS NULL
                       AND FieldDefinitionID IS NULL
                       AND DetailFieldId IS NULL
";
       
public static string GetduplicateSql => 
                $@"SELECT
                             COUNT(1)
                             FROM [{AdminSchema}].XmlIntegrationDetail
                             WHERE HeaderConfigurationID = @HeaderConfigurationID
                            AND (@ID IS NULL OR ID <> @ID)
                            AND (
                              (@FileFieldName IS NOT NULL AND FileFieldName = @FileFieldName)
                           OR (@FieldDefinitionID IS NOT NULL AND FieldDefinitionID = @FieldDefinitionID)
                           OR (@DetailFieldId IS NOT NULL AND DetailFieldId = @DetailFieldId)
                            )
";
       
public static string GetHeaderEntity => 
                $@"SELECT
                        HeaderEntity
                        FROM [{AdminSchema}].XmlIntegrationHeader
                        WHERE ID = @HeaderConfigurationID
";
       
public static string GetCountForHeaderDetailEntity => 
                $@"SELECT
                        COUNT(*)
                        FROM [{AdminSchema}].XmlIntegrationDetail
                        WHERE HeaderConfigurationID = @HeaderConfigurationID
                        AND DetailEntity = @DetailEntity
";
        
public static string GetHeaderConfigurationIDAndDetailEntity => 
                $@"SELECT
                             HeaderConfigurationID,
                             DetailEntity
                             FROM [{AdminSchema}].XmlIntegrationDetail
                             WHERE ID = @Id
";
      
public static string GetIdByDetailEntity => 
                $@"SELECT TOP (1)
                        ID
                       FROM [{AdminSchema}].XmlIntegrationDetail
                       WHERE HeaderConfigurationID = @HeaderConfigurationID
                        AND DetailEntity = @DetailEntity
";
        
public static string GetEntityNameAndId => 
               $@"SELECT 
                        Name AS EntityName,
                        Id AS EntityId
                        FROM 
                        [{AdminConfig}].TableDefination
                         WHERE 
                        ParentId IS NULL
";

       
public static string GetFieldsByTableId => 
               $@"SELECT 
                    Id AS FieldDefinitionID,
                    Name AS FieldDefinitionName,
                    TableId AS EntityId
                    FROM 
                    [{AdminConfig}].FieldDefination
                    WHERE 
                    TableId = @tableId
";
       
public static string GetDetailTable => 
               $@"SELECT 
                  t.Id AS DetailEntity,
                  t.Id AS Entity,
                  parent.Id AS ParentTableId,
                  t.Name AS DetailEntityName,
                  parent.Name AS EntityName
                  FROM 
                  [{AdminConfig}].TableDefination t
                  INNER JOIN 
                  [{AdminConfig}].TableDefination parent 
                      ON t.ParentId = parent.Id
                  WHERE 
                  parent.Id = @TableId
";

        
public static string GetHeaderEntityByTableId => 
               $@"SELECT 
                        t.Id AS DetailEntity,
                        t.Id AS Entity,
                        parent.Id AS ParentTableId,
                        t.Name AS DetailEntityName,
                        parent.Name AS EntityName
                        FROM 
                        [{AdminConfig}].TableDefination t
                        INNER JOIN 
                        [{AdminConfig}].TableDefination parent 
                            ON t.ParentId = parent.Id
                         WHERE 
                        parent.Id = @TableId
";
       
public static string GetHeaderEntityByHeaderId =>
               $@"SELECT 
                      HeaderEntity
                      FROM 
                     [{AdminSchema}].XmlIntegrationHeader
                      WHERE 
                      Id = @HeaderId
";
        
public static string GetDetailEntityByHeaderId => 
               $@"SELECT 
                       DetailEntity
                        FROM 
                       [{AdminSchema}].XmlIntegrationDetail
                       WHERE 
                       HeaderConfigurationID = @HeaderId
                       AND DetailEntity IS NOT NULL
";
       
public static string CheckDuplicateName => 
               $@"SELECT 
                        COUNT(1)
                        FROM 
                        [{AdminSchema}].XmlIntegrationHeader
                        WHERE 
                        Name = @Name
                        AND (@Id = 0 OR Id <> @Id)
";

        
public static string BaseQuery => 
              $@"SELECT 
                        Id,
                        Name,
                        Description,
                        SftpFolder,
                        FileName,
                        TaskEnabled,
                        FtpHostName,
                        FtpUserName,
                        FtpPasswordOrKeyFile,
                        StartDate,
                        RecurrenceRule,
                        CreatedDate,
                        ModifiedDate
                        FROM 
                        [{AdminSchema}].XmlIntegrationHeader
";
        
public static string CountQuery => 
              $@"SELECT 
                         COUNT(*)
                          FROM 
                         [{AdminSchema}].XmlIntegrationHeader
";

        
public static string BaseQueryDetail => 
              $@"SELECT 
                          d.FileFieldName,
                          d.HeaderConfigurationID,
                          d.DetailEntity,
                          t.Name AS EntityName,
                          t1.Name AS DetailEntityName,
                          f.Name AS DetailFieldName,
                          f1.Name AS FieldDefinationName,
                          d.ID AS Id
                      FROM 
                          [{AdminSchema}].XmlIntegrationDetail d
                      INNER JOIN 
                          [{AdminSchema}].XmlIntegrationHeader r 
                              ON r.ID = d.HeaderConfigurationID
                      LEFT JOIN 
                          [{AdminConfig}].TableDefination t 
                              ON r.HeaderEntity = t.ID
                      LEFT JOIN 
                          [{AdminConfig}].TableDefination t1 
                              ON d.DetailEntity = t1.ID
                      LEFT JOIN 
                          [{AdminConfig}].FieldDefination f 
                              ON f.ID = d.DetailFieldId
                      LEFT JOIN 
                          [{AdminConfig}].FieldDefination f1 
                              ON f1.ID = d.FieldDefinitionID
                      WHERE 
                          d.HeaderConfigurationID = @HeaderId
";

        
public static string CountQueryDetail => 
             $@"SELECT 
                             COUNT(*)
                         FROM 
                             [{AdminSchema}].XmlIntegrationDetail d
                         INNER JOIN 
                             [{AdminSchema}].XmlIntegrationHeader r 
                                 ON r.ID = d.HeaderConfigurationID
                         LEFT JOIN 
                             [{AdminConfig}].TableDefination t 
                                 ON r.HeaderEntity = t.ID
                         LEFT JOIN 
                             [{AdminConfig}].TableDefination t1 
                                 ON d.DetailEntity = t1.ID
                         LEFT JOIN 
                             [{AdminConfig}].FieldDefination f 
                                 ON f.ID = d.DetailFieldId
                         LEFT JOIN 
                             [{AdminConfig}].FieldDefination f1 
                                 ON f1.ID = d.FieldDefinitionID
                         WHERE 
                             d.HeaderConfigurationID = @HeaderId
";
       
public static string GetXMLIntegrationCountQuery(string whereClause) => 
            $@"SELECT 
                        COUNT(*)
                          FROM 
                            [{AdminSchema}].XmlIntegrationHeader x
                          {whereClause}
";

       
public static string GetXMLIntegrationPagedQuery(string whereClause, string orderBy) =>

             $@"SELECT 
                            Id,
                            Name,
                            Description,
                            SftpFolder,
                            FileName,
                            TaskEnabled,
                            FtpHostName,
                            FtpUserName,
                            FtpPasswordOrKeyFile,
                            StartDate,
                            RecurrenceRule,
                            CreatedDate,
                            ModifiedDate
                        FROM 
                            [{AdminSchema}].XmlIntegrationHeader x
                        {whereClause}
                        ORDER BY 
                            {orderBy}
                        OFFSET 
                            @skip ROWS 
                        FETCH NEXT 
                            @take ROWS ONLY
";

        
public static string GetDetailConfigurationsCountQuery(string whereClause) =>

             $@"SELECT 
                           COUNT(*)
                       FROM 
                           [{AdminSchema}].XmlIntegrationDetail d
                       INNER JOIN 
                           [{AdminSchema}].XmlIntegrationHeader r 
                               ON r.ID = d.HeaderConfigurationID
                       LEFT JOIN 
                           [{AdminConfig}].TableDefination t 
                               ON r.HeaderEntity = t.ID
                       LEFT JOIN 
                           [{AdminConfig}].TableDefination t1 
                               ON d.DetailEntity = t1.ID
                       LEFT JOIN 
                           [{AdminConfig}].FieldDefination f 
                               ON f.ID = d.DetailFieldId
                       LEFT JOIN 
                           [{AdminConfig}].FieldDefination f1 
                               ON f1.ID = d.FieldDefinitionID
                       {whereClause}
";

       
public static string GetDetailConfigurationsPagedQuery(string whereClause, string orderBy) =>

             $@"SELECT 
                           d.FileFieldName,
                           d.HeaderConfigurationID,
                           d.DetailEntity,
                           t.Name AS EntityName,
                           t1.Name AS DetailEntityName,
                           f.Name AS DetailFieldName,
                           f1.Name AS FieldDefinationName,
                           d.ID AS Id
                       FROM 
                           [{AdminSchema}].XmlIntegrationDetail d
                       INNER JOIN 
                           [{AdminSchema}].XmlIntegrationHeader r 
                               ON r.ID = d.HeaderConfigurationID
                       LEFT JOIN 
                           [{AdminConfig}].TableDefination t 
                               ON r.HeaderEntity = t.ID
                       LEFT JOIN 
                           [{AdminConfig}].TableDefination t1 
                               ON d.DetailEntity = t1.ID
                       LEFT JOIN 
                           [{AdminConfig}].FieldDefination f 
                               ON f.ID = d.DetailFieldId
                       LEFT JOIN 
                           [{AdminConfig}].FieldDefination f1 
                               ON f1.ID = d.FieldDefinitionID
                       {whereClause}
                       ORDER BY 
                           {orderBy}
                       OFFSET 
                           @skip ROWS 
                       FETCH NEXT 
                           @take ROWS ONLY
";
        #endregion

        #region CREATE QUERY 

public static string CreateHeader => 
             $@"INSERT INTO [{AdminSchema}].XmlIntegrationHeader
                        (
                            Name,
                            Description,
                            SftpFolder,
                            NetworkFolder,
                            FileName,
                            TaskEnabled,
                            FtpHostName,
                            FtpUserName,
                            FtpPasswordOrKeyFile,
                            HeaderEntity,
                            StartDate,
                            RecurrenceRule,
                            CreatedDate,
                            CreatedBy
                        )
                        VALUES
                        (
                            @Name,
                            @Description,
                            @SftpFolder,
                            @NetworkFolder,
                            @FileName,
                            @TaskEnabled,
                            @FtpHostName,
                            @FtpUserName,
                            @FtpPasswordOrKeyFile,
                            @HeaderEntity,
                            @StartDate,
                            @RecurrenceRule,
                            @CreatedDate,
                            @CreatedBy
                        );
                        
                        SELECT CAST(SCOPE_IDENTITY() AS INT);
";
        
public static string CreateDetail => 
             $@"INSERT INTO [{AdminSchema}].XmlIntegrationDetail
                       (
                           HeaderConfigurationID,
                           FileFieldName,
                           FieldDefinitionID,
                           DetailFieldId,
                           DetailEntity,
                           CreatedBy,
                           CreatedDate
                       )
                       VALUES
                       (
                           @HeaderConfigurationID,
                           @FileFieldName,
                           @FieldDefinitionID,
                           @DetailFieldId,
                           @DetailEntity,
                           @CreatedBy,
                           GETDATE()
                       );
";
public static string InsertDetailEntity => 
             $@"INSERT INTO [{AdminSchema}].XmlIntegrationDetail
                      (
                          HeaderConfigurationID,
                          DetailEntity,
                          CreatedBy,
                          CreatedDate
                      )
                      VALUES
                      (
                          @HeaderConfigurationID,
                          @DetailEntity,
                          @CreatedBy,
                          GETDATE()
                      );
";

        #endregion

        #region UPDATE QUERY 

        
public static string UpdateHeader => 
            $@"UPDATE 
                          [{AdminSchema}].XmlIntegrationHeader
                          SET 
                          Name = @Name,
                          Description = @Description,
                          SftpFolder = @SftpFolder,
                          NetworkFolder = @NetworkFolder,
                          FileName = @FileName,
                          TaskEnabled = @TaskEnabled,
                          LocationType = @LocationType,
                          FtpHostName = @FtpHostName,
                          FtpUserName = @FtpUserName,
                          FtpPasswordOrKeyFile = @FtpPasswordOrKeyFile,
                          StartDate = @StartDate,
                          RecurrenceRule = @RecurrenceRule,
                          RecurrenceRuleForProcess = @RecurrenceRuleForProcess,
                          ModifiedBy = @ModifiedBy,
                          ModifiedDate = @ModifiedDate
                          WHERE 
                          Id = @Id
";
       
public static string UpdateHeaderEntity => 
            $@"UPDATE 
                     [{AdminSchema}].XmlIntegrationHeader
                      SET 
                     HeaderEntity = @EntityId
                     WHERE 
                     ID = @HeaderConfigurationID
";

       
public static string UpdateModifiedInfo => 
            $@"UPDATE 
                       [{AdminSchema}].XmlIntegrationDetail
                       SET 
                       ModifiedBy = @ModifiedBy,
                       ModifiedDate = GETDATE()
                       WHERE 
                       ID = @ID
";

       
 public static string UpdateDetail =>
             $@"UPDATE 
                      [{AdminSchema}].XmlIntegrationDetail
                      SET 
                      FileFieldName = @FileFieldName,
                      FieldDefinitionID = @FieldDefinitionID,
                      DetailFieldId = @DetailFieldId,
                      ModifiedBy = @ModifiedBy,
                      ModifiedDate = GETDATE()
                      WHERE 
                      ID = @ID
";
       
public static string UpdateDetailWithDetailFieldId => 
             $@"UPDATE 
                       [{AdminSchema}].XmlIntegrationDetail
                       SET 
                       FileFieldName = @FileFieldName,
                       FieldDefinitionID = @FieldDefinitionID,
                       DetailFieldId = @DetailFieldId,
                       ModifiedBy = @ModifiedBy,
                       ModifiedDate = GETDATE()
                       WHERE 
                       ID = @ID
";
      
public static string UpdateDetailForLastRecored =>
             $@"UPDATE 
                        [{AdminSchema}].XmlIntegrationDetail
                         SET 
                        FileFieldName = NULL,
                        FieldDefinitionID = NULL,
                        DetailFieldId = NULL,
                        ModifiedBy = NULL,
                        ModifiedDate = GETDATE()
                        WHERE 
                        ID = @Id
";

        #endregion

        #region DELETE QUERY
       
public static string DeleteDetail =>
            $@"DELETE 
                      FROM 
                      [{AdminSchema}].XmlIntegrationDetail
                      WHERE 
                      HeaderConfigurationID = @HeaderConfigurationID
                      AND DetailEntity IN @ToDelete
";
      
public static string DeleteDetailByID => 
            $@"DELETE
                        FROM 
                        [{AdminSchema}].XmlIntegrationDetail
                        WHERE 
                        HeaderConfigurationID = @Id
";
        
public static string DeleteHeader => 
            $@"DELETE
                        FROM 
                        [{AdminSchema}].XmlIntegrationHeader
                        WHERE 
                        Id = @Id
";
       
public static string DeleteDetailById =>
            $@"DELETE
                         FROM 
                         [{AdminSchema}].XmlIntegrationDetail
                         WHERE 
                         Id = @Id
";

        
public static string DeleteDetailByHeaderConfigurationID =>
           $@"DELETE
                         FROM 
                         [{AdminSchema}].XmlIntegrationDetail
                         WHERE 
                         HeaderConfigurationID = @HeaderConfigurationID
";

        #endregion
    }
}
