namespace Application.Modules.LmsCourseContent.Queries
{
    public static class LmsCourseContentSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].LmsCourseContent 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].LmsCourseContent";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[LmsCourseContent]
                      (
                          CreatedBy,
                         CreatedDate,
                         ModuleCode,
                         ContentTitle,
                         SubjectId,
                         FacultyId,
                         ContentType,
                         ResourceUrl,
                         MaxScore,
                         DueDate
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @ModuleCode,
                         @ContentTitle,
                         @SubjectId,
                         @FacultyId,
                         @ContentType,
                         @ResourceUrl,
                         @MaxScore,
                         @DueDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].LmsCourseContent 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ModuleCode = @ModuleCode,
                  ContentTitle = @ContentTitle,
                  SubjectId = @SubjectId,
                  FacultyId = @FacultyId,
                  ContentType = @ContentType,
                  ResourceUrl = @ResourceUrl,
                  MaxScore = @MaxScore,
                  DueDate = @DueDate 
               WHERE ID = @ID";

        #endregion

        #region LmsCourseContentForm POST & PUT
        public static string CreateLmsCourseContentForm => 
                    @"INSERT INTO [app].[LmsCourseContent]
                      (
                          ModuleCode,
                        ContentTitle,
                        SubjectId,
                        FacultyId,
                        ContentType,
                        ResourceUrl,
                        MaxScore,
                        DueDate,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @ModuleCode,
                        @ContentTitle,
                        @SubjectId,
                        @FacultyId,
                        @ContentType,
                        @ResourceUrl,
                        @MaxScore,
                        @DueDate,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateLmsCourseContentForm => 
                      @"UPDATE [app].LmsCourseContent 
                        SET 
                           ModuleCode = @ModuleCode,
                           ContentTitle = @ContentTitle,
                           SubjectId = @SubjectId,
                           FacultyId = @FacultyId,
                           ContentType = @ContentType,
                           ResourceUrl = @ResourceUrl,
                           MaxScore = @MaxScore,
                           DueDate = @DueDate,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[LmsCourseContent]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT LmsCourseContent.*,
                         LmsCourseContent.ModuleCode,
                         LmsCourseContent.ContentTitle,
                         AcademicSubject_alias1.SubjectName AS SubjectId_AcademicSubject,
                         FacultyMember_alias2.FullName AS FacultyId_FacultyMember,
                         LmsCourseContent.ContentType,
                         LmsCourseContent.MaxScore,
                         LmsCourseContent.DueDate
                    FROM [app].[LmsCourseContent] LmsCourseContent
                    LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias1 
                        ON LmsCourseContent.SubjectId = AcademicSubject_alias1.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias2 
                        ON LmsCourseContent.FacultyId = FacultyMember_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT LmsCourseContent.ID)
                     FROM [app].[LmsCourseContent] LmsCourseContent
                     LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias1 
                        ON LmsCourseContent.SubjectId = AcademicSubject_alias1.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias2 
                        ON LmsCourseContent.FacultyId = FacultyMember_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 49
        public static string BaseQuery_LmsCourseContentListProfile => 
                  @"SELECT
                         DISTINCT LmsCourseContent.ID,
                         LmsCourseContent.ModuleCode,
                         LmsCourseContent.ContentTitle,
                         LmsCourseContent.SubjectId,
                         AcademicSubject_alias1.SubjectName AS SubjectId_AcademicSubject,
                         LmsCourseContent.FacultyId,
                         FacultyMember_alias2.FullName AS FacultyId_FacultyMember,
                         LmsCourseContent.ContentType,
                         LmsCourseContent.MaxScore,
                         LmsCourseContent.DueDate
                    FROM [app].[LmsCourseContent] LmsCourseContent
                    LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias1 
                            ON LmsCourseContent.SubjectId = AcademicSubject_alias1.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias2 
                            ON LmsCourseContent.FacultyId = FacultyMember_alias2.ID
                    ";
        public static string CountQuery_LmsCourseContentListProfile => 
                  @"SELECT COUNT(DISTINCT LmsCourseContent.ID)
                    FROM [app].[LmsCourseContent] LmsCourseContent
                    LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias1 
                            ON LmsCourseContent.SubjectId = AcademicSubject_alias1.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias2 
                            ON LmsCourseContent.FacultyId = FacultyMember_alias2.ID
                    ";
        #endregion

    }
}
