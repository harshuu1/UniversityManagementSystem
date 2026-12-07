namespace Application.Modules.TranscriptCertificate.Queries
{
    public static class TranscriptCertificateSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].TranscriptCertificate 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].TranscriptCertificate";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[TranscriptCertificate]
                      (
                          CreatedBy,
                         CreatedDate,
                         CertificateNo,
                         StudentId,
                         CertificateType,
                         FinalCgpa,
                         IssueDate,
                         VerificationBarcode,
                         RegistrarSignature,
                         VerificationStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CertificateNo,
                         @StudentId,
                         @CertificateType,
                         @FinalCgpa,
                         @IssueDate,
                         @VerificationBarcode,
                         @RegistrarSignature,
                         @VerificationStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].TranscriptCertificate 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CertificateNo = @CertificateNo,
                  StudentId = @StudentId,
                  CertificateType = @CertificateType,
                  FinalCgpa = @FinalCgpa,
                  IssueDate = @IssueDate,
                  VerificationBarcode = @VerificationBarcode,
                  RegistrarSignature = @RegistrarSignature,
                  VerificationStatus = @VerificationStatus 
               WHERE ID = @ID";

        #endregion

        #region TranscriptCertificateForm POST & PUT
        public static string CreateTranscriptCertificateForm => 
                    @"INSERT INTO [app].[TranscriptCertificate]
                      (
                          CertificateNo,
                        StudentId,
                        CertificateType,
                        FinalCgpa,
                        IssueDate,
                        VerificationBarcode,
                        RegistrarSignature,
                        VerificationStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CertificateNo,
                        @StudentId,
                        @CertificateType,
                        @FinalCgpa,
                        @IssueDate,
                        @VerificationBarcode,
                        @RegistrarSignature,
                        @VerificationStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateTranscriptCertificateForm => 
                      @"UPDATE [app].TranscriptCertificate 
                        SET 
                           CertificateNo = @CertificateNo,
                           StudentId = @StudentId,
                           CertificateType = @CertificateType,
                           FinalCgpa = @FinalCgpa,
                           IssueDate = @IssueDate,
                           VerificationBarcode = @VerificationBarcode,
                           RegistrarSignature = @RegistrarSignature,
                           VerificationStatus = @VerificationStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[TranscriptCertificate]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT TranscriptCertificate.*,
                         TranscriptCertificate.CertificateNo,
                         StudentProfile_alias1.FullName AS StudentId_StudentProfile,
                         TranscriptCertificate.CertificateType,
                         TranscriptCertificate.FinalCgpa,
                         TranscriptCertificate.IssueDate,
                         TranscriptCertificate.VerificationStatus
                    FROM [app].[TranscriptCertificate] TranscriptCertificate
                    LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                        ON TranscriptCertificate.StudentId = StudentProfile_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT TranscriptCertificate.ID)
                     FROM [app].[TranscriptCertificate] TranscriptCertificate
                     LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                        ON TranscriptCertificate.StudentId = StudentProfile_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 30
        public static string BaseQuery_TranscriptCertificateListProfile => 
                  @"SELECT
                         DISTINCT TranscriptCertificate.ID,
                         TranscriptCertificate.CertificateNo,
                         TranscriptCertificate.StudentId,
                         StudentProfile_alias1.FullName AS StudentId_StudentProfile,
                         TranscriptCertificate.CertificateType,
                         TranscriptCertificate.FinalCgpa,
                         TranscriptCertificate.IssueDate,
                         TranscriptCertificate.VerificationStatus
                    FROM [app].[TranscriptCertificate] TranscriptCertificate
                    LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                            ON TranscriptCertificate.StudentId = StudentProfile_alias1.ID
                    ";
        public static string CountQuery_TranscriptCertificateListProfile => 
                  @"SELECT COUNT(DISTINCT TranscriptCertificate.ID)
                    FROM [app].[TranscriptCertificate] TranscriptCertificate
                    LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                            ON TranscriptCertificate.StudentId = StudentProfile_alias1.ID
                    ";
        #endregion

    }
}
