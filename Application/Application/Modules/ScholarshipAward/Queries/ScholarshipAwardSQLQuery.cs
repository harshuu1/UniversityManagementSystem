namespace Application.Modules.ScholarshipAward.Queries
{
    public static class ScholarshipAwardSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ScholarshipAward 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ScholarshipAward";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ScholarshipAward]
                      (
                          CreatedBy,
                         CreatedDate,
                         AwardCode,
                         StudentId,
                         SchemeId,
                         AcademicSessionId,
                         AwardAmount,
                         ApprovalStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @AwardCode,
                         @StudentId,
                         @SchemeId,
                         @AcademicSessionId,
                         @AwardAmount,
                         @ApprovalStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ScholarshipAward 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  AwardCode = @AwardCode,
                  StudentId = @StudentId,
                  SchemeId = @SchemeId,
                  AcademicSessionId = @AcademicSessionId,
                  AwardAmount = @AwardAmount,
                  ApprovalStatus = @ApprovalStatus 
               WHERE ID = @ID";

        #endregion

        #region ScholarshipAwardForm POST & PUT
        public static string CreateScholarshipAwardForm => 
                    @"INSERT INTO [app].[ScholarshipAward]
                      (
                          AwardCode,
                        StudentId,
                        SchemeId,
                        AcademicSessionId,
                        AwardAmount,
                        ApprovalStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @AwardCode,
                        @StudentId,
                        @SchemeId,
                        @AcademicSessionId,
                        @AwardAmount,
                        @ApprovalStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateScholarshipAwardForm => 
                      @"UPDATE [app].ScholarshipAward 
                        SET 
                           AwardCode = @AwardCode,
                           StudentId = @StudentId,
                           SchemeId = @SchemeId,
                           AcademicSessionId = @AcademicSessionId,
                           AwardAmount = @AwardAmount,
                           ApprovalStatus = @ApprovalStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ScholarshipAward]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ScholarshipAward.*,
                         ScholarshipAward.AwardCode,
                         StudentProfile_alias1.FullName AS StudentId_StudentProfile,
                         ScholarshipScheme_alias2.SchemeName AS SchemeId_ScholarshipScheme,
                         AcademicSession_alias3.SessionName AS AcademicSessionId_AcademicSession,
                         ScholarshipAward.AwardAmount,
                         ScholarshipAward.ApprovalStatus
                    FROM [app].[ScholarshipAward] ScholarshipAward
                    LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                        ON ScholarshipAward.StudentId = StudentProfile_alias1.ID
LEFT JOIN [app].[ScholarshipScheme] ScholarshipScheme_alias2 
                        ON ScholarshipAward.SchemeId = ScholarshipScheme_alias2.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias3 
                        ON ScholarshipAward.AcademicSessionId = AcademicSession_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ScholarshipAward.ID)
                     FROM [app].[ScholarshipAward] ScholarshipAward
                     LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                        ON ScholarshipAward.StudentId = StudentProfile_alias1.ID
LEFT JOIN [app].[ScholarshipScheme] ScholarshipScheme_alias2 
                        ON ScholarshipAward.SchemeId = ScholarshipScheme_alias2.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias3 
                        ON ScholarshipAward.AcademicSessionId = AcademicSession_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 35
        public static string BaseQuery_ScholarshipAwardListProfile => 
                  @"SELECT
                         DISTINCT ScholarshipAward.ID,
                         ScholarshipAward.AwardCode,
                         ScholarshipAward.StudentId,
                         StudentProfile_alias1.FullName AS StudentId_StudentProfile,
                         ScholarshipAward.SchemeId,
                         ScholarshipScheme_alias2.SchemeName AS SchemeId_ScholarshipScheme,
                         ScholarshipAward.AcademicSessionId,
                         AcademicSession_alias3.SessionName AS AcademicSessionId_AcademicSession,
                         ScholarshipAward.AwardAmount,
                         ScholarshipAward.ApprovalStatus
                    FROM [app].[ScholarshipAward] ScholarshipAward
                    LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                            ON ScholarshipAward.StudentId = StudentProfile_alias1.ID
LEFT JOIN [app].[ScholarshipScheme] ScholarshipScheme_alias2 
                            ON ScholarshipAward.SchemeId = ScholarshipScheme_alias2.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias3 
                            ON ScholarshipAward.AcademicSessionId = AcademicSession_alias3.ID
                    ";
        public static string CountQuery_ScholarshipAwardListProfile => 
                  @"SELECT COUNT(DISTINCT ScholarshipAward.ID)
                    FROM [app].[ScholarshipAward] ScholarshipAward
                    LEFT JOIN [app].[StudentProfile] StudentProfile_alias1 
                            ON ScholarshipAward.StudentId = StudentProfile_alias1.ID
LEFT JOIN [app].[ScholarshipScheme] ScholarshipScheme_alias2 
                            ON ScholarshipAward.SchemeId = ScholarshipScheme_alias2.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias3 
                            ON ScholarshipAward.AcademicSessionId = AcademicSession_alias3.ID
                    ";
        #endregion

    }
}
