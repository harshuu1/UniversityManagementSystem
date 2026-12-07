using Entities.Enums;

namespace Application.Modules.ResourceString.Queries
{
    public static class ResourceStringSQLQuery
    {

        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        #region Filteration Query
public static string CountQuery => 
             $@"SELECT COUNT(*)
                  FROM [{AdminSchema}].ResourceString rs
                  INNER JOIN [{AdminSchema}].ResourceType t
                      ON t.Id = rs.ResourceTypeId
                  INNER JOIN [{AdminSchema}].Language l
                      ON l.Id = rs.LanguageId
                  WHERE rs.LanguageId = @languageId";
       
public static string BaseQuery => 
            $@"SELECT 
                     rs.Id,
                     rs.ResourceTypeId,
                     t.ResourceTypeName,
                     rs.ResourceString,
                     rs.Translation,
                     rs.LanguageId
                 FROM [{AdminSchema}].ResourceString rs
                 INNER JOIN [{AdminSchema}].ResourceType t
                     ON t.Id = rs.ResourceTypeId
                 INNER JOIN [{AdminSchema}].Language l
                     ON l.Id = rs.LanguageId
                 WHERE rs.LanguageId = @languageId";
        #endregion Filteration Query

        #region GET
       
public static string GetById => 
             $@"SELECT *
                    FROM [{AdminSchema}].ResourceString
                    WHERE Id = @id";

       
public static string GetAllFields => 
             $@"SELECT *
                    FROM [{AdminSchema}].ResourceString
                    ORDER BY Id DESC";
        
public static string GetByTypeAndResource => 
             $@"SELECT
                  rs.Id,
                  rs.ResourceTypeId,
                  t.ResourceTypeName,
                  rs.ResourceString,
                  rs.Translation,
                  rs.LanguageId,
                  l.Name AS LanguageName
              FROM [{AdminSchema}].ResourceString rs
              INNER JOIN [{AdminSchema}].ResourceType t
                  ON t.Id = rs.ResourceTypeId
              INNER JOIN [{AdminSchema}].Language l
                  ON l.Id = rs.LanguageId
              WHERE t.ResourceTypeName = @TypeName
                AND rs.ResourceString = @ResourceString
                AND rs.LanguageId = @LanguageId";

       
public static string GetTypeIdByName => 
             $@"SELECT Id
                   FROM [{AdminSchema}].ResourceType
                   WHERE LOWER(ResourceTypeName) = LOWER(@ResourceTypeName)";

      
public static string ExistsByResourceString => 
             $@"SELECT COUNT(1)
                   FROM [{AdminSchema}].ResourceString
                   WHERE ResourceString = @ResourceString
                     AND ResourceTypeId = @ResourceTypeId
                     AND (@ExcludeId IS NULL OR Id <> @ExcludeId)";
       
public static string GetTypeDropdown => 
             $@"SELECT *
                   FROM [{AdminSchema}].ResourceType";

      
public static string GetLanguageDropdown => 
             $@"SELECT *
                  FROM [{AdminSchema}].Language";
        #endregion

        #region POST & PUT

       
public static string CreateField => 
            $@"INSERT INTO [{AdminSchema}].ResourceString
                 (
                     ResourceTypeId,
                     ResourceString,
                     Translation,
                     LanguageId,
                     CreatedBy,
                     CreatedDate
                 )
                 VALUES
                 (
                     @ResourceTypeId,
                     @ResourceString,
                     @Translation,
                     @LanguageId,
                     @CreatedBy,
                     @CreatedDate
                 );
                 
                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
       
public static string UpdateField => 
            $@"UPDATE [{AdminSchema}].ResourceString
                  SET
                  ResourceTypeId = @ResourceTypeId,
                  ResourceString = @ResourceString,
                  Translation = @Translation,
                  LanguageId = @LanguageId,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate
                  WHERE Id = @Id";

        public static string MarkLanguageAsUpdated = $@"UPDATE [{AdminSchema}].Language
                  SET LastUpdated = GETDATE()
                  WHERE Id = @languageId";

        #endregion

        #region DELETE


        public static string DeleteField => 
            $@"DELETE
                 FROM [{AdminSchema}].ResourceString
                 WHERE Id = @id";

        #endregion
    }
}
