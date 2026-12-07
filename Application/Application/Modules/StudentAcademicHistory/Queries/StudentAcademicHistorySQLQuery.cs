namespace Application.Modules.StudentAcademicHistory.Queries
{
    public static class StudentAcademicHistorySQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].StudentAcademicHistory 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].StudentAcademicHistory";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[StudentAcademicHistory]
                      (
                          CreatedBy,
                         CreatedDate,
                         HistoryCode,
                         StudentId,
                         AcademicSessionId,
                         SemesterNumber,
                         CreditsRegistered,
                         CreditsEarned,
                         SemesterSgpa,
                         CumulativeCgpa,
                         PromotionStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @HistoryCode,
                         @StudentId,
                         @AcademicSessionId,
                         @SemesterNumber,
                         @CreditsRegistered,
                         @CreditsEarned,
                         @SemesterSgpa,
                         @CumulativeCgpa,
                         @PromotionStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].StudentAcademicHistory 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  HistoryCode = @HistoryCode,
                  StudentId = @StudentId,
                  AcademicSessionId = @AcademicSessionId,
                  SemesterNumber = @SemesterNumber,
                  CreditsRegistered = @CreditsRegistered,
                  CreditsEarned = @CreditsEarned,
                  SemesterSgpa = @SemesterSgpa,
                  CumulativeCgpa = @CumulativeCgpa,
                  PromotionStatus = @PromotionStatus 
               WHERE ID = @ID";

        #endregion

        #region StudentAcademicHistoryForm POST & PUT
        public static string CreateStudentAcademicHistoryForm => 
                    @"INSERT INTO [app].[StudentAcademicHistory]
                      (
                          HistoryCode,
                        StudentId,
                        AcademicSessionId,
                        SemesterNumber,
                        CreditsRegistered,
                        CreditsEarned,
                        SemesterSgpa,
                        CumulativeCgpa,
                        PromotionStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @HistoryCode,
                        @StudentId,
                        @AcademicSessionId,
                        @SemesterNumber,
                        @CreditsRegistered,
                        @CreditsEarned,
                        @SemesterSgpa,
                        @CumulativeCgpa,
                        @PromotionStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateStudentAcademicHistoryForm => 
                      @"UPDATE [app].StudentAcademicHistory 
                        SET 
                           HistoryCode = @HistoryCode,
                           StudentId = @StudentId,
                           AcademicSessionId = @AcademicSessionId,
                           SemesterNumber = @SemesterNumber,
                           CreditsRegistered = @CreditsRegistered,
                           CreditsEarned = @CreditsEarned,
                           SemesterSgpa = @SemesterSgpa,
                           CumulativeCgpa = @CumulativeCgpa,
                           PromotionStatus = @PromotionStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[StudentAcademicHistory]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT StudentAcademicHistory.*,
                         StudentAcademicHistory.HistoryCode,
                         StudentProfile_alias1.StudentIdCode AS StudentId_StudentProfile,
                         AcademicSession_alias2.SessionName AS AcademicSessionId_AcademicSession,
                         StudentAcademicHistory.SemesterNumber,
                         StudentAcademicHistory.CreditsRegistered,
                         StudentAcademicHistory.CreditsEarned,
                         StudentAcademicHistory.SemesterSgpa,
                         StudentAcademicHistory.CumulativeCgpa,
                         StudentAcademicHistory.PromotionStatus
                    FROM [app].[StudentAcademicHistory] StudentAcademicHistory
                    LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                        ON StudentAcademicHistory.StudentId = StudentProfile_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                        ON StudentAcademicHistory.AcademicSessionId = AcademicSession_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT StudentAcademicHistory.ID)
                     FROM [app].[StudentAcademicHistory] StudentAcademicHistory
                     LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                        ON StudentAcademicHistory.StudentId = StudentProfile_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                        ON StudentAcademicHistory.AcademicSessionId = AcademicSession_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 19
        public static string BaseQuery_StudentAcademicHistoryListProfile => 
                  @"SELECT
                         DISTINCT StudentAcademicHistory.ID,
                         StudentAcademicHistory.HistoryCode,
                         StudentAcademicHistory.StudentId,
                         StudentProfile_alias1.StudentIdCode AS StudentId_StudentProfile,
                         StudentAcademicHistory.AcademicSessionId,
                         AcademicSession_alias2.SessionName AS AcademicSessionId_AcademicSession,
                         StudentAcademicHistory.SemesterNumber,
                         StudentAcademicHistory.CreditsRegistered,
                         StudentAcademicHistory.CreditsEarned,
                         StudentAcademicHistory.SemesterSgpa,
                         StudentAcademicHistory.CumulativeCgpa,
                         StudentAcademicHistory.PromotionStatus
                    FROM [app].[StudentAcademicHistory] StudentAcademicHistory
                    LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                            ON StudentAcademicHistory.StudentId = StudentProfile_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                            ON StudentAcademicHistory.AcademicSessionId = AcademicSession_alias2.ID
                    ";
        public static string CountQuery_StudentAcademicHistoryListProfile => 
                  @"SELECT COUNT(DISTINCT StudentAcademicHistory.ID)
                    FROM [app].[StudentAcademicHistory] StudentAcademicHistory
                    LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                            ON StudentAcademicHistory.StudentId = StudentProfile_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                            ON StudentAcademicHistory.AcademicSessionId = AcademicSession_alias2.ID
                    ";
        #endregion

    }
}
