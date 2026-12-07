using Entities.Enums;

namespace Application.Modules.ImportProfile.Queries
{
    public class ImportProfileSQLQuery
    {
        public static string AdminSchema = DatabaseSchema.Admin.ToString();
        public static string ConfigSchema = DatabaseSchema.Config.ToString();
        #region Get
        public static string GetByTableId => 
          $@"SELECT * 
             FROM [{AdminSchema}].ImportProfile                                  
             WHERE TableId = @TableId";                                   

        public static string GetById => 
          $@"SELECT 
                    Id,
                    Name,
                    TableId                                                                                  
             FROM [{AdminSchema}].ImportProfile 
             WHERE Id = @Id";
        public static string GetFieldsByTableId => 
          $@"SELECT 
                   FD.*, 
                   FT.Name as FieldTypeName 
             FROM [{ConfigSchema}].FieldDefination FD 
             INNER JOIN [{ConfigSchema}].FieldType FT 
                  ON FD.TypeId = FT.ID  
             WHERE FT.Name NOT IN @ExcludedTypes
               AND FD.TableId = @TableId";
        public static string GetProfileFields => 
          $@"SELECT 
                   UPF.*, 
                   FD.DisplayName AS FieldName,
                   ft.Name as FieldType,
                   TBL.Name AS SourceTableName,
                   FD2.Name AS TextFieldName 
             FROM [{AdminSchema}].ImportProfileField UPF 
             INNER JOIN [{ConfigSchema}].FieldDefination FD 
                 ON FD.ID = UPF.FieldId 
             LEFT JOIN [{ConfigSchema}].FieldType ft 
                 on ft.ID = FD.TypeId 
             LEFT JOIN [{ConfigSchema}].FieldDefination FD2 
                 ON FD.TextFieldId = FD2.Id 
             LEFT JOIN [{ConfigSchema}].TableDefination AS TBL 
                 ON TBL.ID = FD.SourceTableId 
             WHERE UPF.ProfileId = @ProfileId";
        //public static string GetProfileWithTableNameByID => " SELECT UP.ID, UP.Name, UP.TableId, T.Name AS TableDefinitionName  FROM ImportProfile UP INNER JOIN TableDefination T ON T.ID = UP.TableId  WHERE UP.ID = @Id";
        public static string GetFieldName => 
          $@"SELECT Name 
             FROM [{ConfigSchema}].FieldDefination  
             WHERE ID = @FieldId 
               AND TableId = @TableId;";
        public static string GetFieldId => 
          $@"SELECT ID 
             FROM [{ConfigSchema}].FieldDefination 
             WHERE Name = @Name 
               AND TableId = @TableId;";
        public static string GetByName => 
         $@"SELECT * 
             FROM [{AdminSchema}].ImportProfile 
             WHERE Name = @ImportProfileName";
        public static string GetByProfileId =>
          $@"SELECT  
                   ip.ID,
                   ProfileId, 
                   FieldName, 
                   TabIndex,
                   ft.Name as FieldType,
                   t.Name as SourceTableName ,
                   fd1.Name as TextFieldName 
             FROM [{AdminSchema}].ImportProfileField ip 
             LEFT JOIN [{ConfigSchema}].FieldDefination fd 
                 ON fd.ID=ip.FieldId 
             LEFT JOIN [{ConfigSchema}].FieldType ft 
                 ON ft.ID=fd.TypeId 
             LEFT JOIN [{ConfigSchema}].TableDefination t 
                 ON t.ID=fd.SourceTableId 
             left JOIN [{ConfigSchema}].FieldDefination fd1 
                 ON fd1.ID=fd.TextFieldId 
             WHERE ProfileId = @profileId 
             ORDER BY TabIndex ASC";

        public static string GetRejectionormainfile => 
         $@"SELECT 
                Id,
                RejectFileContent, 
                FileContent, 
                FileName 
            FROM [{AdminSchema}].Importer 
            WHERE Id = @Id";
        public static string getTablenameByID => 
          $@"SELECT name 
             FROM [{ConfigSchema}].tableDefination 
             WHERE id = @tableID";

        #endregion


        #region Post & Put

        //public static string InsertImporter => $@"INSERT INTO [{AdminSchema}].Importer(ProfileId, StatusId, FileContent, RejectFileContent, FileName, CreatedBy, CreatedDate) VALUES(@ProfileId, @StatusId, @FileContent, @RejectFileContent, @FileName,  @CreatedBy, GETDATE())";
          public static string InsertImporter => 
            $@"INSERT INTO [{AdminSchema}].[Importer]
                (
                    ProfileId,
                    StatusId,
                    FileContent,
                    RejectFileContent,
                    FileName,
                    CreatedBy,
                    CreatedDate
                )
                VALUES
                (
                    @ProfileId,
                    @StatusId,
                    @FileContent,
                    @RejectFileContent,
                    @FileName,
                    @CreatedBy,
                    GETDATE()
                );";
        public static string Create => 
         $@"INSERT INTO [{AdminSchema}].ImportProfile 
            (
                Name, 
                TableId, 
                CreatedBy, 
                CreatedDate
            ) 
            VALUES 
            (
                @Name, 
                @TableId, 
                @CreatedBy, 
                @CreatedDate
            );  
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public static string InsertImportProfileField => 
         $@"INSERT INTO [{AdminSchema}].ImportProfileField 
            (
                ProfileId, 
                FieldId, 
                FieldName, 
                TabIndex,
                CreatedBy, 
                CreatedDate
            ) 
            VALUES  
            (
                @ProfileId, 
                @FieldId, 
                @FieldName, 
                @TabIndex, 
                @CreatedBy, 
                @CreatedDate
            );";

        public static string Update => 
         $@"UPDATE [{AdminSchema}].ImportProfile  
            SET  
                Name = @Name,  
                TableId = @TableId, 
                ModifiedBy = @ModifiedBy,    
                ModifiedDate = @ModifiedDate  
            WHERE ID = @Id;";

        #endregion


        #region Delete

        public static string DeleteImportProfileFields => 
          $@"DELETE FROM [{AdminSchema}].ImportProfileField 
             WHERE ProfileId = @ProfileId";
        public static string DeleteImportProfile
            => $@" DELETE FROM [{AdminSchema}].ImportProfileField 
                   WHERE ProfileId = @Id; 
                   DELETE FROM [{AdminSchema}].ImportProfile 
                   WHERE ID = @Id";

        #endregion

        #region DuplicateCheck

        public static string BuildDuplicateNameQuery(int? id) => 
         $@"SELECT COUNT(1) 
            FROM [{AdminSchema}].ImportProfile 
            WHERE Name = @Name" +
(id.HasValue ? " AND ID != @Id" : "");

        #endregion



    }
}
