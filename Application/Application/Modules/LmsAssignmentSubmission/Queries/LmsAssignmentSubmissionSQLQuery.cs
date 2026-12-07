namespace Application.Modules.LmsAssignmentSubmission.Queries
{
    public static class LmsAssignmentSubmissionSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].LmsAssignmentSubmission 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].LmsAssignmentSubmission";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[LmsAssignmentSubmission]
                      (
                          CreatedBy,
                         CreatedDate,
                         SubmissionRef,
                         LmsCourseContentId,
                         StudentId,
                         SubmittedAt,
                         MarksAwarded,
                         EvaluationStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @SubmissionRef,
                         @LmsCourseContentId,
                         @StudentId,
                         @SubmittedAt,
                         @MarksAwarded,
                         @EvaluationStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].LmsAssignmentSubmission 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  SubmissionRef = @SubmissionRef,
                  LmsCourseContentId = @LmsCourseContentId,
                  StudentId = @StudentId,
                  SubmittedAt = @SubmittedAt,
                  MarksAwarded = @MarksAwarded,
                  EvaluationStatus = @EvaluationStatus 
               WHERE ID = @ID";

        #endregion

        #region LmsAssignmentSubmissionForm POST & PUT
        public static string CreateLmsAssignmentSubmissionForm => 
                    @"INSERT INTO [app].[LmsAssignmentSubmission]
                      (
                          SubmissionRef,
                        LmsCourseContentId,
                        StudentId,
                        SubmittedAt,
                        MarksAwarded,
                        EvaluationStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @SubmissionRef,
                        @LmsCourseContentId,
                        @StudentId,
                        @SubmittedAt,
                        @MarksAwarded,
                        @EvaluationStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateLmsAssignmentSubmissionForm => 
                      @"UPDATE [app].LmsAssignmentSubmission 
                        SET 
                           SubmissionRef = @SubmissionRef,
                           LmsCourseContentId = @LmsCourseContentId,
                           StudentId = @StudentId,
                           SubmittedAt = @SubmittedAt,
                           MarksAwarded = @MarksAwarded,
                           EvaluationStatus = @EvaluationStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[LmsAssignmentSubmission]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT LmsAssignmentSubmission.*,
                         LmsAssignmentSubmission.SubmissionRef,
                         LmsCourseContent_alias1.ContentTitle AS LmsCourseContentId_LmsCourseContent,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         LmsAssignmentSubmission.SubmittedAt,
                         LmsAssignmentSubmission.MarksAwarded,
                         LmsAssignmentSubmission.EvaluationStatus
                    FROM [app].[LmsAssignmentSubmission] LmsAssignmentSubmission
                    LEFT JOIN [app].[LmsCourseContent] LmsCourseContent_alias1 
                        ON LmsAssignmentSubmission.LmsCourseContentId = LmsCourseContent_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON LmsAssignmentSubmission.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT LmsAssignmentSubmission.ID)
                     FROM [app].[LmsAssignmentSubmission] LmsAssignmentSubmission
                     LEFT JOIN [app].[LmsCourseContent] LmsCourseContent_alias1 
                        ON LmsAssignmentSubmission.LmsCourseContentId = LmsCourseContent_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON LmsAssignmentSubmission.StudentId = StudentProfile_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 50
        public static string BaseQuery_LmsAssignmentSubmissionListProfile => 
                  @"SELECT
                         DISTINCT LmsAssignmentSubmission.ID,
                         LmsAssignmentSubmission.SubmissionRef,
                         LmsAssignmentSubmission.LmsCourseContentId,
                         LmsCourseContent_alias1.ContentTitle AS LmsCourseContentId_LmsCourseContent,
                         LmsAssignmentSubmission.StudentId,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         LmsAssignmentSubmission.SubmittedAt,
                         LmsAssignmentSubmission.MarksAwarded,
                         LmsAssignmentSubmission.EvaluationStatus
                    FROM [app].[LmsAssignmentSubmission] LmsAssignmentSubmission
                    LEFT JOIN [app].[LmsCourseContent] LmsCourseContent_alias1 
                            ON LmsAssignmentSubmission.LmsCourseContentId = LmsCourseContent_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON LmsAssignmentSubmission.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery_LmsAssignmentSubmissionListProfile => 
                  @"SELECT COUNT(DISTINCT LmsAssignmentSubmission.ID)
                    FROM [app].[LmsAssignmentSubmission] LmsAssignmentSubmission
                    LEFT JOIN [app].[LmsCourseContent] LmsCourseContent_alias1 
                            ON LmsAssignmentSubmission.LmsCourseContentId = LmsCourseContent_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON LmsAssignmentSubmission.StudentId = StudentProfile_alias2.ID
                    ";
        #endregion

    }
}
