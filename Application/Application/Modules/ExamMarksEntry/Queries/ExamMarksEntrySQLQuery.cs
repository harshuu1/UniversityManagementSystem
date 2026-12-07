namespace Application.Modules.ExamMarksEntry.Queries
{
    public static class ExamMarksEntrySQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ExamMarksEntry 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ExamMarksEntry";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ExamMarksEntry]
                      (
                          CreatedBy,
                         CreatedDate,
                         EntryCode,
                         ExamSessionId,
                         StudentId,
                         SubjectId,
                         InternalMarks,
                         PracticalMarks,
                         ExternalMarks,
                         ModerationGraceMarks,
                         TotalMarks,
                         GradeAwarded,
                         IsRevaluation
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @EntryCode,
                         @ExamSessionId,
                         @StudentId,
                         @SubjectId,
                         @InternalMarks,
                         @PracticalMarks,
                         @ExternalMarks,
                         @ModerationGraceMarks,
                         @TotalMarks,
                         @GradeAwarded,
                         @IsRevaluation
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ExamMarksEntry 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  EntryCode = @EntryCode,
                  ExamSessionId = @ExamSessionId,
                  StudentId = @StudentId,
                  SubjectId = @SubjectId,
                  InternalMarks = @InternalMarks,
                  PracticalMarks = @PracticalMarks,
                  ExternalMarks = @ExternalMarks,
                  ModerationGraceMarks = @ModerationGraceMarks,
                  TotalMarks = @TotalMarks,
                  GradeAwarded = @GradeAwarded,
                  IsRevaluation = @IsRevaluation 
               WHERE ID = @ID";

        #endregion

        #region ExamMarksEntryForm POST & PUT
        public static string CreateExamMarksEntryForm => 
                    @"INSERT INTO [app].[ExamMarksEntry]
                      (
                          EntryCode,
                        ExamSessionId,
                        StudentId,
                        SubjectId,
                        InternalMarks,
                        PracticalMarks,
                        ExternalMarks,
                        ModerationGraceMarks,
                        TotalMarks,
                        GradeAwarded,
                        IsRevaluation,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @EntryCode,
                        @ExamSessionId,
                        @StudentId,
                        @SubjectId,
                        @InternalMarks,
                        @PracticalMarks,
                        @ExternalMarks,
                        @ModerationGraceMarks,
                        @TotalMarks,
                        @GradeAwarded,
                        @IsRevaluation,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateExamMarksEntryForm => 
                      @"UPDATE [app].ExamMarksEntry 
                        SET 
                           EntryCode = @EntryCode,
                           ExamSessionId = @ExamSessionId,
                           StudentId = @StudentId,
                           SubjectId = @SubjectId,
                           InternalMarks = @InternalMarks,
                           PracticalMarks = @PracticalMarks,
                           ExternalMarks = @ExternalMarks,
                           ModerationGraceMarks = @ModerationGraceMarks,
                           TotalMarks = @TotalMarks,
                           GradeAwarded = @GradeAwarded,
                           IsRevaluation = @IsRevaluation,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ExamMarksEntry]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ExamMarksEntry.*,
                         ExamMarksEntry.EntryCode,
                         ExamSession_alias1.ExamTitle AS ExamSessionId_ExamSession,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         AcademicSubject_alias3.SubjectName AS SubjectId_AcademicSubject,
                         ExamMarksEntry.InternalMarks,
                         ExamMarksEntry.PracticalMarks,
                         ExamMarksEntry.ExternalMarks,
                         ExamMarksEntry.ModerationGraceMarks,
                         ExamMarksEntry.TotalMarks,
                         ExamMarksEntry.GradeAwarded,
                         ExamMarksEntry.IsRevaluation
                    FROM [app].[ExamMarksEntry] ExamMarksEntry
                    LEFT JOIN [app].[ExamSession] ExamSession_alias1 
                        ON ExamMarksEntry.ExamSessionId = ExamSession_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON ExamMarksEntry.StudentId = StudentProfile_alias2.ID
LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias3 
                        ON ExamMarksEntry.SubjectId = AcademicSubject_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ExamMarksEntry.ID)
                     FROM [app].[ExamMarksEntry] ExamMarksEntry
                     LEFT JOIN [app].[ExamSession] ExamSession_alias1 
                        ON ExamMarksEntry.ExamSessionId = ExamSession_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON ExamMarksEntry.StudentId = StudentProfile_alias2.ID
LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias3 
                        ON ExamMarksEntry.SubjectId = AcademicSubject_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 28
        public static string BaseQuery_ExamMarksEntryListProfile => 
                  @"SELECT
                         DISTINCT ExamMarksEntry.ID,
                         ExamMarksEntry.EntryCode,
                         ExamMarksEntry.ExamSessionId,
                         ExamSession_alias1.ExamTitle AS ExamSessionId_ExamSession,
                         ExamMarksEntry.StudentId,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         ExamMarksEntry.SubjectId,
                         AcademicSubject_alias3.SubjectName AS SubjectId_AcademicSubject,
                         ExamMarksEntry.InternalMarks,
                         ExamMarksEntry.PracticalMarks,
                         ExamMarksEntry.ExternalMarks,
                         ExamMarksEntry.ModerationGraceMarks,
                         ExamMarksEntry.TotalMarks,
                         ExamMarksEntry.GradeAwarded,
                         ExamMarksEntry.IsRevaluation
                    FROM [app].[ExamMarksEntry] ExamMarksEntry
                    LEFT JOIN [app].[ExamSession] ExamSession_alias1 
                            ON ExamMarksEntry.ExamSessionId = ExamSession_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON ExamMarksEntry.StudentId = StudentProfile_alias2.ID
LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias3 
                            ON ExamMarksEntry.SubjectId = AcademicSubject_alias3.ID
                    ";
        public static string CountQuery_ExamMarksEntryListProfile => 
                  @"SELECT COUNT(DISTINCT ExamMarksEntry.ID)
                    FROM [app].[ExamMarksEntry] ExamMarksEntry
                    LEFT JOIN [app].[ExamSession] ExamSession_alias1 
                            ON ExamMarksEntry.ExamSessionId = ExamSession_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON ExamMarksEntry.StudentId = StudentProfile_alias2.ID
LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias3 
                            ON ExamMarksEntry.SubjectId = AcademicSubject_alias3.ID
                    ";
        #endregion

    }
}
