namespace Application.Modules.ExamSession.Queries
{
    public static class ExamSessionSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ExamSession 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ExamSession";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ExamSession]
                      (
                          CreatedBy,
                         CreatedDate,
                         ExamSessionCode,
                         ExamTitle,
                         AcademicSessionId,
                         ExamType,
                         StartDate,
                         EndDate,
                         ExamStartTime,
                         ExamDuration,
                         ExamStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @ExamSessionCode,
                         @ExamTitle,
                         @AcademicSessionId,
                         @ExamType,
                         @StartDate,
                         @EndDate,
                         @ExamStartTime,
                         @ExamDuration,
                         @ExamStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ExamSession 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ExamSessionCode = @ExamSessionCode,
                  ExamTitle = @ExamTitle,
                  AcademicSessionId = @AcademicSessionId,
                  ExamType = @ExamType,
                  StartDate = @StartDate,
                  EndDate = @EndDate,
                  ExamStartTime = @ExamStartTime,
                  ExamDuration = @ExamDuration,
                  ExamStatus = @ExamStatus 
               WHERE ID = @ID";

        #endregion

        #region ExamSessionForm POST & PUT
        public static string CreateExamSessionForm => 
                    @"INSERT INTO [app].[ExamSession]
                      (
                          ExamSessionCode,
                        ExamTitle,
                        AcademicSessionId,
                        ExamType,
                        StartDate,
                        EndDate,
                        ExamStartTime,
                        ExamDuration,
                        ExamStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @ExamSessionCode,
                        @ExamTitle,
                        @AcademicSessionId,
                        @ExamType,
                        @StartDate,
                        @EndDate,
                        @ExamStartTime,
                        @ExamDuration,
                        @ExamStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateExamSessionForm => 
                      @"UPDATE [app].ExamSession 
                        SET 
                           ExamSessionCode = @ExamSessionCode,
                           ExamTitle = @ExamTitle,
                           AcademicSessionId = @AcademicSessionId,
                           ExamType = @ExamType,
                           StartDate = @StartDate,
                           EndDate = @EndDate,
                           ExamStartTime = @ExamStartTime,
                           ExamDuration = @ExamDuration,
                           ExamStatus = @ExamStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ExamSession]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ExamSession.*,
                         ExamSession.ExamSessionCode,
                         ExamSession.ExamTitle,
                         AcademicSession_alias1.SessionName AS AcademicSessionId_AcademicSession,
                         ExamSession.ExamType,
                         ExamSession.StartDate,
                         ExamSession.EndDate,
                         ExamSession.ExamStartTime,
                         ExamSession.ExamDuration,
                         ExamSession.ExamStatus
                    FROM [app].[ExamSession] ExamSession
                    LEFT JOIN [app].[AcademicSession] AcademicSession_alias1 
                        ON ExamSession.AcademicSessionId = AcademicSession_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ExamSession.ID)
                     FROM [app].[ExamSession] ExamSession
                     LEFT JOIN [app].[AcademicSession] AcademicSession_alias1 
                        ON ExamSession.AcademicSessionId = AcademicSession_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 26
        public static string BaseQuery_ExamSessionListProfile => 
                  @"SELECT
                         DISTINCT ExamSession.ID,
                         ExamSession.ExamSessionCode,
                         ExamSession.ExamTitle,
                         ExamSession.AcademicSessionId,
                         AcademicSession_alias1.SessionName AS AcademicSessionId_AcademicSession,
                         ExamSession.ExamType,
                         ExamSession.StartDate,
                         ExamSession.EndDate,
                         ExamSession.ExamStartTime,
                         ExamSession.ExamDuration,
                         ExamSession.ExamStatus
                    FROM [app].[ExamSession] ExamSession
                    LEFT JOIN [app].[AcademicSession] AcademicSession_alias1 
                            ON ExamSession.AcademicSessionId = AcademicSession_alias1.ID
                    ";
        public static string CountQuery_ExamSessionListProfile => 
                  @"SELECT COUNT(DISTINCT ExamSession.ID)
                    FROM [app].[ExamSession] ExamSession
                    LEFT JOIN [app].[AcademicSession] AcademicSession_alias1 
                            ON ExamSession.AcademicSessionId = AcademicSession_alias1.ID
                    ";
        #endregion

    }
}
