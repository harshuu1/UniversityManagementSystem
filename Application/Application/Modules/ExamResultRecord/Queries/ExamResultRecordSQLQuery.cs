namespace Application.Modules.ExamResultRecord.Queries
{
    public static class ExamResultRecordSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ExamResultRecord 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ExamResultRecord";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ExamResultRecord]
                      (
                          CreatedBy,
                         CreatedDate,
                         ResultRefNo,
                         ExamSessionId,
                         StudentId,
                         SemesterNumber,
                         TotalCredits,
                         SemesterSgpa,
                         CumulativeCgpa,
                         BacklogCount,
                         ResultOutcome,
                         WorkflowStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @ResultRefNo,
                         @ExamSessionId,
                         @StudentId,
                         @SemesterNumber,
                         @TotalCredits,
                         @SemesterSgpa,
                         @CumulativeCgpa,
                         @BacklogCount,
                         @ResultOutcome,
                         @WorkflowStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ExamResultRecord 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ResultRefNo = @ResultRefNo,
                  ExamSessionId = @ExamSessionId,
                  StudentId = @StudentId,
                  SemesterNumber = @SemesterNumber,
                  TotalCredits = @TotalCredits,
                  SemesterSgpa = @SemesterSgpa,
                  CumulativeCgpa = @CumulativeCgpa,
                  BacklogCount = @BacklogCount,
                  ResultOutcome = @ResultOutcome,
                  WorkflowStatus = @WorkflowStatus 
               WHERE ID = @ID";

        #endregion

        #region ExamResultRecordForm POST & PUT
        public static string CreateExamResultRecordForm => 
                    @"INSERT INTO [app].[ExamResultRecord]
                      (
                          ResultRefNo,
                        ExamSessionId,
                        StudentId,
                        SemesterNumber,
                        TotalCredits,
                        SemesterSgpa,
                        CumulativeCgpa,
                        BacklogCount,
                        ResultOutcome,
                        WorkflowStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @ResultRefNo,
                        @ExamSessionId,
                        @StudentId,
                        @SemesterNumber,
                        @TotalCredits,
                        @SemesterSgpa,
                        @CumulativeCgpa,
                        @BacklogCount,
                        @ResultOutcome,
                        @WorkflowStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateExamResultRecordForm => 
                      @"UPDATE [app].ExamResultRecord 
                        SET 
                           ResultRefNo = @ResultRefNo,
                           ExamSessionId = @ExamSessionId,
                           StudentId = @StudentId,
                           SemesterNumber = @SemesterNumber,
                           TotalCredits = @TotalCredits,
                           SemesterSgpa = @SemesterSgpa,
                           CumulativeCgpa = @CumulativeCgpa,
                           BacklogCount = @BacklogCount,
                           ResultOutcome = @ResultOutcome,
                           WorkflowStatus = @WorkflowStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ExamResultRecord]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ExamResultRecord.*,
                         ExamResultRecord.ResultRefNo,
                         ExamSession_alias1.ExamTitle AS ExamSessionId_ExamSession,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         ExamResultRecord.SemesterNumber,
                         ExamResultRecord.TotalCredits,
                         ExamResultRecord.SemesterSgpa,
                         ExamResultRecord.CumulativeCgpa,
                         ExamResultRecord.BacklogCount,
                         ExamResultRecord.ResultOutcome,
                         ExamResultRecord.WorkflowStatus
                    FROM [app].[ExamResultRecord] ExamResultRecord
                    LEFT JOIN [app].[ExamSession] ExamSession_alias1 
                        ON ExamResultRecord.ExamSessionId = ExamSession_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON ExamResultRecord.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ExamResultRecord.ID)
                     FROM [app].[ExamResultRecord] ExamResultRecord
                     LEFT JOIN [app].[ExamSession] ExamSession_alias1 
                        ON ExamResultRecord.ExamSessionId = ExamSession_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON ExamResultRecord.StudentId = StudentProfile_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 29
        public static string BaseQuery_ExamResultRecordListProfile => 
                  @"SELECT
                         DISTINCT ExamResultRecord.ID,
                         ExamResultRecord.ResultRefNo,
                         ExamResultRecord.ExamSessionId,
                         ExamSession_alias1.ExamTitle AS ExamSessionId_ExamSession,
                         ExamResultRecord.StudentId,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         ExamResultRecord.SemesterNumber,
                         ExamResultRecord.TotalCredits,
                         ExamResultRecord.SemesterSgpa,
                         ExamResultRecord.CumulativeCgpa,
                         ExamResultRecord.BacklogCount,
                         ExamResultRecord.ResultOutcome,
                         ExamResultRecord.WorkflowStatus
                    FROM [app].[ExamResultRecord] ExamResultRecord
                    LEFT JOIN [app].[ExamSession] ExamSession_alias1 
                            ON ExamResultRecord.ExamSessionId = ExamSession_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON ExamResultRecord.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery_ExamResultRecordListProfile => 
                  @"SELECT COUNT(DISTINCT ExamResultRecord.ID)
                    FROM [app].[ExamResultRecord] ExamResultRecord
                    LEFT JOIN [app].[ExamSession] ExamSession_alias1 
                            ON ExamResultRecord.ExamSessionId = ExamSession_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON ExamResultRecord.StudentId = StudentProfile_alias2.ID
                    ";
        #endregion

    }
}
