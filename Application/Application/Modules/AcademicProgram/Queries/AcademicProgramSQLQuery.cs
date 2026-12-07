namespace Application.Modules.AcademicProgram.Queries
{
    public static class AcademicProgramSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].AcademicProgram 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].AcademicProgram";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[AcademicProgram]
                      (
                          CreatedBy,
                         CreatedDate,
                         ProgramCode,
                         ProgramName,
                         DepartmentId,
                         DegreeLevel,
                         DurationSemesters,
                         TotalCreditsRequired,
                         MinAttendancePercent,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @ProgramCode,
                         @ProgramName,
                         @DepartmentId,
                         @DegreeLevel,
                         @DurationSemesters,
                         @TotalCreditsRequired,
                         @MinAttendancePercent,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].AcademicProgram 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ProgramCode = @ProgramCode,
                  ProgramName = @ProgramName,
                  DepartmentId = @DepartmentId,
                  DegreeLevel = @DegreeLevel,
                  DurationSemesters = @DurationSemesters,
                  TotalCreditsRequired = @TotalCreditsRequired,
                  MinAttendancePercent = @MinAttendancePercent,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region AcademicProgramForm POST & PUT
        public static string CreateAcademicProgramForm => 
                    @"INSERT INTO [app].[AcademicProgram]
                      (
                          ProgramCode,
                        ProgramName,
                        DepartmentId,
                        DegreeLevel,
                        DurationSemesters,
                        TotalCreditsRequired,
                        MinAttendancePercent,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @ProgramCode,
                        @ProgramName,
                        @DepartmentId,
                        @DegreeLevel,
                        @DurationSemesters,
                        @TotalCreditsRequired,
                        @MinAttendancePercent,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateAcademicProgramForm => 
                      @"UPDATE [app].AcademicProgram 
                        SET 
                           ProgramCode = @ProgramCode,
                           ProgramName = @ProgramName,
                           DepartmentId = @DepartmentId,
                           DegreeLevel = @DegreeLevel,
                           DurationSemesters = @DurationSemesters,
                           TotalCreditsRequired = @TotalCreditsRequired,
                           MinAttendancePercent = @MinAttendancePercent,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[AcademicProgram]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT AcademicProgram.*,
                         AcademicProgram.ProgramCode,
                         AcademicProgram.ProgramName,
                         Department_alias1.DepartmentName AS DepartmentId_Department,
                         AcademicProgram.DegreeLevel,
                         AcademicProgram.DurationSemesters,
                         AcademicProgram.TotalCreditsRequired,
                         AcademicProgram.MinAttendancePercent,
                         AcademicProgram.IsActive
                    FROM [app].[AcademicProgram] AcademicProgram
                    LEFT JOIN [app].[Department] Department_alias1 
                        ON AcademicProgram.DepartmentId = Department_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT AcademicProgram.ID)
                     FROM [app].[AcademicProgram] AcademicProgram
                     LEFT JOIN [app].[Department] Department_alias1 
                        ON AcademicProgram.DepartmentId = Department_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 7
        public static string BaseQuery_AcademicProgramListProfile => 
                  @"SELECT
                         DISTINCT AcademicProgram.ID,
                         AcademicProgram.ProgramCode,
                         AcademicProgram.ProgramName,
                         AcademicProgram.DepartmentId,
                         Department_alias1.DepartmentName AS DepartmentId_Department,
                         AcademicProgram.DegreeLevel,
                         AcademicProgram.DurationSemesters,
                         AcademicProgram.TotalCreditsRequired,
                         AcademicProgram.MinAttendancePercent,
                         AcademicProgram.IsActive
                    FROM [app].[AcademicProgram] AcademicProgram
                    LEFT JOIN [app].[Department] Department_alias1 
                            ON AcademicProgram.DepartmentId = Department_alias1.ID
                    ";
        public static string CountQuery_AcademicProgramListProfile => 
                  @"SELECT COUNT(DISTINCT AcademicProgram.ID)
                    FROM [app].[AcademicProgram] AcademicProgram
                    LEFT JOIN [app].[Department] Department_alias1 
                            ON AcademicProgram.DepartmentId = Department_alias1.ID
                    ";
        #endregion

    }
}
