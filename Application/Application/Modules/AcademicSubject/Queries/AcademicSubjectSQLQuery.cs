namespace Application.Modules.AcademicSubject.Queries
{
    public static class AcademicSubjectSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].AcademicSubject 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].AcademicSubject";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[AcademicSubject]
                      (
                          CreatedBy,
                         CreatedDate,
                         CourseCode,
                         SubjectName,
                         DepartmentId,
                         SubjectType,
                         Credits,
                         MaxInternalMarks,
                         MaxExternalMarks,
                         PassingMarks,
                         IsElective,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CourseCode,
                         @SubjectName,
                         @DepartmentId,
                         @SubjectType,
                         @Credits,
                         @MaxInternalMarks,
                         @MaxExternalMarks,
                         @PassingMarks,
                         @IsElective,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].AcademicSubject 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CourseCode = @CourseCode,
                  SubjectName = @SubjectName,
                  DepartmentId = @DepartmentId,
                  SubjectType = @SubjectType,
                  Credits = @Credits,
                  MaxInternalMarks = @MaxInternalMarks,
                  MaxExternalMarks = @MaxExternalMarks,
                  PassingMarks = @PassingMarks,
                  IsElective = @IsElective,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region AcademicSubjectForm POST & PUT
        public static string CreateAcademicSubjectForm => 
                    @"INSERT INTO [app].[AcademicSubject]
                      (
                          CourseCode,
                        SubjectName,
                        DepartmentId,
                        SubjectType,
                        Credits,
                        MaxInternalMarks,
                        MaxExternalMarks,
                        PassingMarks,
                        IsElective,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CourseCode,
                        @SubjectName,
                        @DepartmentId,
                        @SubjectType,
                        @Credits,
                        @MaxInternalMarks,
                        @MaxExternalMarks,
                        @PassingMarks,
                        @IsElective,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateAcademicSubjectForm => 
                      @"UPDATE [app].AcademicSubject 
                        SET 
                           CourseCode = @CourseCode,
                           SubjectName = @SubjectName,
                           DepartmentId = @DepartmentId,
                           SubjectType = @SubjectType,
                           Credits = @Credits,
                           MaxInternalMarks = @MaxInternalMarks,
                           MaxExternalMarks = @MaxExternalMarks,
                           PassingMarks = @PassingMarks,
                           IsElective = @IsElective,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[AcademicSubject]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT AcademicSubject.*,
                         AcademicSubject.CourseCode,
                         AcademicSubject.SubjectName,
                         Department_alias1.DepartmentName AS DepartmentId_Department,
                         AcademicSubject.SubjectType,
                         AcademicSubject.Credits,
                         AcademicSubject.MaxInternalMarks,
                         AcademicSubject.MaxExternalMarks,
                         AcademicSubject.PassingMarks,
                         AcademicSubject.IsElective,
                         AcademicSubject.IsActive
                    FROM [app].[AcademicSubject] AcademicSubject
                    LEFT JOIN [app].[Department] Department_alias1 
                        ON AcademicSubject.DepartmentId = Department_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT AcademicSubject.ID)
                     FROM [app].[AcademicSubject] AcademicSubject
                     LEFT JOIN [app].[Department] Department_alias1 
                        ON AcademicSubject.DepartmentId = Department_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 8
        public static string BaseQuery_AcademicSubjectListProfile => 
                  @"SELECT
                         DISTINCT AcademicSubject.ID,
                         AcademicSubject.CourseCode,
                         AcademicSubject.SubjectName,
                         AcademicSubject.DepartmentId,
                         Department_alias1.DepartmentName AS DepartmentId_Department,
                         AcademicSubject.SubjectType,
                         AcademicSubject.Credits,
                         AcademicSubject.MaxInternalMarks,
                         AcademicSubject.MaxExternalMarks,
                         AcademicSubject.PassingMarks,
                         AcademicSubject.IsElective,
                         AcademicSubject.IsActive
                    FROM [app].[AcademicSubject] AcademicSubject
                    LEFT JOIN [app].[Department] Department_alias1 
                            ON AcademicSubject.DepartmentId = Department_alias1.ID
                    ";
        public static string CountQuery_AcademicSubjectListProfile => 
                  @"SELECT COUNT(DISTINCT AcademicSubject.ID)
                    FROM [app].[AcademicSubject] AcademicSubject
                    LEFT JOIN [app].[Department] Department_alias1 
                            ON AcademicSubject.DepartmentId = Department_alias1.ID
                    ";
        #endregion

    }
}
