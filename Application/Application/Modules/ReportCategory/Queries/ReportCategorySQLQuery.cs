using Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Modules.ReportCategory.Queries
{
    public class ReportCategorySQLQuery
    {


        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        #region POST & PUT
      
public static string Create = 
          $@"INSERT INTO [{AdminSchema}].ReportCategory
               (
                   Name,
                   Description,
                   ParentId,
                   CreatedBy,
                   CreatedDate
               )
               VALUES
               (
                   @Name,
                   @Description,
                   @ParentId,
                   @CreatedBy,
                   @CreatedDate
               );
               
               SELECT CAST(SCOPE_IDENTITY() AS INT);";

        
public static string Update = 
          $@"UPDATE [{AdminSchema}].ReportCategory
                   SET 
                   Name = @Name,
                   Description = @Description,
                   ModifiedBy = @ModifiedBy,
                   ModifiedDate = @ModifiedDate,
                   ParentId = @ParentId
                   WHERE Id = @Id;";

        #endregion

        #region GET
      
public static string CheckExistingName = 
          $@"SELECT *
                FROM [{AdminSchema}].ReportCategory
                WHERE LOWER(Name) = LOWER(@Name);";
       
public static string GetById = 
          $@"SELECT *
               FROM [{AdminSchema}].ReportCategory
               WHERE Id = @Id;";

public static string GetAll = 
          $@"SELECT * 
               FROM [{AdminSchema}].ReportCategory;";

        //public const string GetParentCategories = @"
        //SELECT Id, Name 
        //FROM ReportCategory
        //WHERE (@currentId IS NULL OR Id != @currentId);";

public static string GetParentCategories(int? currentId = null) =>
          $@"SELECT RC.Id, RC.Name 
           FROM [{AdminSchema}].ReportCategory RC
           WHERE 
           (
            (@currentId IS NULL AND RC.ParentId IS NULL AND NOT EXISTS (
                SELECT 1 
                FROM [{AdminSchema}].ReportCategory C 
                WHERE C.ParentId = RC.Id
            ))
            OR
            (@currentId IS NOT NULL AND RC.ParentId IS NULL AND NOT EXISTS (
                SELECT 1 
                FROM [{AdminSchema}].ReportCategory C  
                WHERE C.ParentId = RC.Id
            ))
            OR
            (@currentId IS NOT NULL AND RC.Id = (
                SELECT ParentId 
                FROM [{AdminSchema}].ReportCategory 
                WHERE Id = @currentId
            ))
           )
           AND (@currentId IS NULL OR RC.Id <> @currentId)
           AND NOT EXISTS (
            SELECT 1 
            FROM [{AdminSchema}].ReportCategory X 
            WHERE X.ParentId = @currentId
           )
";


        
public static string GetCategoryUsage = 
          $@"SELECT 
                 R.Name AS ReportName,
                 RC.Name AS CategoryName
                 FROM [{AdminSchema}].Report R
                 INNER JOIN [{AdminSchema}].ReportCategory RC 
                 ON R.ReportCategoryId = RC.Id
                 WHERE RC.Id = @CategoryId;";
        #region Filteration Query
public static string BaseQuery =>
          $@"SELECT
                  rc.Id,
                  rc.Name,
                  rc.Description,
                  rc.ParentId
                  FROM [{AdminSchema}].ReportCategory rc
                  LEFT JOIN [{AdminSchema}].ReportCategory p
                  ON rc.ParentId = p.Id;
";
public static string CountQuery => 
          $@"SELECT COUNT(*)
               FROM [{AdminSchema}].ReportCategory;
";

        #endregion Filteration Query

        #endregion

        #region DELETE


public static string ClearParentChildRelation = 
          $@"UPDATE [{AdminSchema}].ReportCategory
             SET 
             ParentId = NULL
             WHERE ParentId = @Id;";

        //Delete parent category
        
public static string Delete = 
          $@"DELETE
             FROM [{AdminSchema}].ReportCategory
             WHERE Id = @Id;";
        #endregion

    }
}
