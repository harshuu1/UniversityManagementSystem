using Entities.Enums;

namespace Application.Modules.Document.Queries
{
    public class DocumentSQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        #region GET

       
public static string GetById => 
         $@"SELECT
           Id,
           Name,
           Description,
           FileName,
           CreatedBy,
           CreatedDate,
           ModifiedBy,
           ModifiedDate,
           NULL AS FilePath,
           FormId
           FROM [{AdminSchema}].Documents
           WHERE Id = @Id;
";




public static string GetAll => 
         $@"SELECT
           Id,
           Name,
           Description,
           FileName,
           CreatedBy,
           CreatedDate,
           ModifiedBy,
           ModifiedDate,
           NULL AS FilePath,
           FormId
           FROM [{AdminSchema}].Documents
           WHERE FormId IS NULL;
";


public static string GetFileNameById => 
          $@"SELECT
            FileName,
            NULL AS FilePath
            FROM [{AdminSchema}].Documents
            WHERE Id = @Id;
";
        #region Filteration Query
       
public static string CountQuery => 
          $@"SELECT
            COUNT(*)
            FROM [{AdminSchema}].Documents
            WHERE FormId IS NULL;
";
        
public static string BaseQuery => 
           $@"SELECT
              Id,
              Name,
              FileName
              FROM [{AdminSchema}].Documents
              WHERE FormId IS NULL
";
        #endregion Filteration Query

       
public static string CheckDocumentExists => 
           $@"SELECT
                 COUNT(1)
               FROM [{AdminSchema}].Documents
               WHERE Name = @Name
               AND Id <> @Id;
";

        #endregion GET

        #region POST & PUT

       

public static string Create => 
          $@"INSERT INTO [{AdminSchema}].Documents
             (
                 Name,
                 Description,
                 FileName,
                 CreatedBy,
                 CreatedDate
             )
             VALUES
             (
                 @Name,
                 @Description,
                 @FileName,
                 @CreatedBy,
                 @CreatedDate
             );
             
             SELECT CAST(SCOPE_IDENTITY() AS INT);
";


        
public static string Update => 
          $@"UPDATE [{AdminSchema}].Documents
               SET
               Name         = @Name,
               Description  = @Description,
               FileName     = @FileName,
               ModifiedBy   = @ModifiedBy,
               ModifiedDate = @ModifiedDate
               WHERE Id = @Id;
";
        #endregion POST & PUT

        #region DELETE


public static string Delete => 
          $@"DELETE
                FROM [{AdminSchema}].Documents
                WHERE Id = @Id;
";

        #endregion DELETE
    }
}
