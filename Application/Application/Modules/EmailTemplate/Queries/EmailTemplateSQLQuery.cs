
using Entities.Enums;

namespace Application.Modules.EmailTemplate.Queries
{
    public class EmailTemplateSQLQuery
    {

        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        private static string AdminConfig = DatabaseSchema.Config.ToString();

        #region GET

        
public static string GetById =>
    $@"SELECT
          Id,
          Name,
          Description,
          Subject,
          Body,
          HeaderTableId,
          HeaderQueryId,
          CreatedBy,
          CreatedDate,
          ModifiedBy,
          ModifiedDate
      FROM [{AdminSchema}].EmailTemplate
      WHERE Id = @Id;
      
              SELECT
                  DetailTableId
      FROM [{AdminSchema}].EmailTemplateDetailTables
      WHERE EmailTemplateId = @Id
        AND DetailTableId IS NOT NULL;
      
              SELECT
                  DetailQueryId
      FROM [{AdminSchema}].EmailTemplateDetailTables
      WHERE EmailTemplateId = @Id
                AND DetailQueryId IS NOT NULL;
";




        // Get all template list

        public static string GetAll => 
           $@"SELECT
                Id,
                Name
                FROM [{AdminSchema}].EmailTemplate;
";



       
public static string CheckEmailTemplateExists => 
           $@"SELECT
                COUNT(1)
                FROM [{AdminSchema}].EmailTemplate
                WHERE Name = @Name
                AND Id <> @Id;
";


        #region Filteration Query
public static string CountQuery => 
          $@"SELECT COUNT(*)
                     FROM [{AdminSchema}].EmailTemplate";

public static string BaseQuery => 
          $@"SELECT
                Id,
                Name,
                Description,
                Subject,
                Recipients
               FROM [{AdminSchema}].EmailTemplate
";



        #endregion Filteration Query

        #endregion

        #region POST & PUT

        // Creates new EmailTemplate
        
public static string Create => 
           $@"INSERT INTO [{AdminSchema}].EmailTemplate
               (
                   Name,
                   Description,
                   Body,
                   HeaderTableId,
                   HeaderQueryId,
                   CreatedBy,
                   CreatedDate
               )
               VALUES
               (
                   @Name,
                   @Description,
                   @Body,
                   @HeaderTableId,
                   @HeaderQueryId,
                   @CreatedBy,
                   @CreatedDate
               );
               
               SELECT CAST(SCOPE_IDENTITY() AS INT);
";
        // ENTITY INSERT
        
public static string InsertEntity => 
           $@"INSERT INTO [{AdminSchema}].EmailTemplateDetailTables
              (
                  EmailTemplateId,
                  DetailTableId,
                  CreatedBy,
                  CreatedDate
              )
              VALUES
              (
                  @EmailTemplateId,
                  @DetailTableId,
                  @CreatedBy,
                  @CreatedDate
              );";

        // QUERY INSERT
        
public static string InsertQuery => 
           $@"INSERT INTO [{AdminSchema}].EmailTemplateDetailTables
               (
                   EmailTemplateId,
                   DetailQueryId,
                   CreatedBy,
                   CreatedDate
               )
               VALUES
               (
                   @EmailTemplateId,
                   @DetailQueryId,
                   @CreatedBy,
                   @CreatedDate
               );";
        // Update Existing EmailTemplate By ID
        
public static string Update => 
           $@"UPDATE [{AdminSchema}].EmailTemplate
                 SET
                 Name = @Name,
                 Description = @Description,
                 Body = @Body,
                 HeaderTableId = @HeaderTableId,
                 HeaderQueryId = @HeaderQueryId,
                 ModifiedBy = @ModifiedBy,
                 ModifiedDate = @ModifiedDate
                 WHERE ID = @Id;
";
        #endregion

        #region DELETE

        // Delete by ID
       
public static string Delete => 
           $@"DELETE
              FROM [{AdminSchema}].EmailTemplate
              WHERE ID = @Id";
        
public static string DeleteByTemplateId = 
           $@"DELETE
              FROM [{AdminSchema}].EmailTemplateDetailTables
              WHERE EmailTemplateId = @EmailTemplateId;";

       
public static string GetUsage = 
           $@"SELECT COUNT(*)
               FROM [{AdminSchema}].EmailTemplateDetailTables
               WHERE EmailTemplateId = @EmailTemplateId

UNION ALL

             SELECT COUNT(*)
              FROM [{AdminSchema}].EmailTemplate
              WHERE ID = @EmailTemplateId
              AND HeaderTableId IS NOT NULL

            UNION ALL

            SELECT COUNT(*)
              FROM [{AdminSchema}].EmailTemplate
              WHERE ID = @EmailTemplateId
              AND HeaderQueryId IS NOT NULL";

        
public static string ClearMappings = 

            $@"DELETE
                FROM [{AdminSchema}].EmailTemplateDetailTables
                WHERE EmailTemplateId = @Id;

              UPDATE [{AdminSchema}].EmailTemplate
                  SET
                  HeaderTableId = NULL,
                  HeaderQueryId = NULL
                  WHERE ID = @Id;";
        #endregion
    }
}
