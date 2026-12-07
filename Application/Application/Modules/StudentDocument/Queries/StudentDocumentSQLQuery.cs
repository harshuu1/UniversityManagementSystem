namespace Application.Modules.StudentDocument.Queries
{
    public static class StudentDocumentSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].StudentDocument 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].StudentDocument";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[StudentDocument]
                      (
                          CreatedBy,
                         CreatedDate,
                         DocumentRef,
                         StudentId,
                         DocumentType,
                         VersionNo,
                         VerificationStatus,
                         DocumentUrl
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @DocumentRef,
                         @StudentId,
                         @DocumentType,
                         @VersionNo,
                         @VerificationStatus,
                         @DocumentUrl
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].StudentDocument 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  DocumentRef = @DocumentRef,
                  StudentId = @StudentId,
                  DocumentType = @DocumentType,
                  VersionNo = @VersionNo,
                  VerificationStatus = @VerificationStatus,
                  DocumentUrl = @DocumentUrl 
               WHERE ID = @ID";

        #endregion

        #region StudentDocumentForm POST & PUT
        public static string CreateStudentDocumentForm => 
                    @"INSERT INTO [app].[StudentDocument]
                      (
                          DocumentRef,
                        StudentId,
                        DocumentType,
                        VersionNo,
                        VerificationStatus,
                        DocumentUrl,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @DocumentRef,
                        @StudentId,
                        @DocumentType,
                        @VersionNo,
                        @VerificationStatus,
                        @DocumentUrl,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateStudentDocumentForm => 
                      @"UPDATE [app].StudentDocument 
                        SET 
                           DocumentRef = @DocumentRef,
                           StudentId = @StudentId,
                           DocumentType = @DocumentType,
                           VersionNo = @VersionNo,
                           VerificationStatus = @VerificationStatus,
                           DocumentUrl = @DocumentUrl,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[StudentDocument]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT StudentDocument.*,
                         StudentDocument.DocumentRef,
                         StudentProfile_alias1.StudentIdCode AS StudentId_StudentProfile,
                         StudentDocument.DocumentType,
                         StudentDocument.VersionNo,
                         StudentDocument.VerificationStatus
                    FROM [app].[StudentDocument] StudentDocument
                    LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                        ON StudentDocument.StudentId = StudentProfile_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT StudentDocument.ID)
                     FROM [app].[StudentDocument] StudentDocument
                     LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                        ON StudentDocument.StudentId = StudentProfile_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 20
        public static string BaseQuery_StudentDocumentListProfile => 
                  @"SELECT
                         DISTINCT StudentDocument.ID,
                         StudentDocument.DocumentRef,
                         StudentDocument.StudentId,
                         StudentProfile_alias1.StudentIdCode AS StudentId_StudentProfile,
                         StudentDocument.DocumentType,
                         StudentDocument.VersionNo,
                         StudentDocument.VerificationStatus
                    FROM [app].[StudentDocument] StudentDocument
                    LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                            ON StudentDocument.StudentId = StudentProfile_alias1.ID
                    ";
        public static string CountQuery_StudentDocumentListProfile => 
                  @"SELECT COUNT(DISTINCT StudentDocument.ID)
                    FROM [app].[StudentDocument] StudentDocument
                    LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                            ON StudentDocument.StudentId = StudentProfile_alias1.ID
                    ";
        #endregion

    }
}
