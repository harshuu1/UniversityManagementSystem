namespace Application.Modules.Curriculum.Queries
{
    public static class CurriculumSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].Curriculum 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].Curriculum";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[Curriculum]
                      (
                          CreatedBy,
                         CreatedDate,
                         CurriculumCode,
                         CurriculumTitle,
                         ProgramId,
                         ApplicableCohortFrom,
                         VersionNumber,
                         EffectiveFromDate,
                         SyllabusOverview,
                         IsApprovedByBos,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CurriculumCode,
                         @CurriculumTitle,
                         @ProgramId,
                         @ApplicableCohortFrom,
                         @VersionNumber,
                         @EffectiveFromDate,
                         @SyllabusOverview,
                         @IsApprovedByBos,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].Curriculum 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CurriculumCode = @CurriculumCode,
                  CurriculumTitle = @CurriculumTitle,
                  ProgramId = @ProgramId,
                  ApplicableCohortFrom = @ApplicableCohortFrom,
                  VersionNumber = @VersionNumber,
                  EffectiveFromDate = @EffectiveFromDate,
                  SyllabusOverview = @SyllabusOverview,
                  IsApprovedByBos = @IsApprovedByBos,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region CurriculumForm POST & PUT
        public static string CreateCurriculumForm => 
                    @"INSERT INTO [app].[Curriculum]
                      (
                          CurriculumCode,
                        CurriculumTitle,
                        ProgramId,
                        ApplicableCohortFrom,
                        VersionNumber,
                        EffectiveFromDate,
                        SyllabusOverview,
                        IsApprovedByBos,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CurriculumCode,
                        @CurriculumTitle,
                        @ProgramId,
                        @ApplicableCohortFrom,
                        @VersionNumber,
                        @EffectiveFromDate,
                        @SyllabusOverview,
                        @IsApprovedByBos,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateCurriculumForm => 
                      @"UPDATE [app].Curriculum 
                        SET 
                           CurriculumCode = @CurriculumCode,
                           CurriculumTitle = @CurriculumTitle,
                           ProgramId = @ProgramId,
                           ApplicableCohortFrom = @ApplicableCohortFrom,
                           VersionNumber = @VersionNumber,
                           EffectiveFromDate = @EffectiveFromDate,
                           SyllabusOverview = @SyllabusOverview,
                           IsApprovedByBos = @IsApprovedByBos,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[Curriculum]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT Curriculum.*,
                         Curriculum.CurriculumCode,
                         Curriculum.CurriculumTitle,
                         AcademicProgram_alias1.ProgramName AS ProgramId_AcademicProgram,
                         Curriculum.ApplicableCohortFrom,
                         Curriculum.VersionNumber,
                         Curriculum.EffectiveFromDate,
                         Curriculum.IsApprovedByBos,
                         Curriculum.IsActive
                    FROM [app].[Curriculum] Curriculum
                    LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias1 
                        ON Curriculum.ProgramId = AcademicProgram_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT Curriculum.ID)
                     FROM [app].[Curriculum] Curriculum
                     LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias1 
                        ON Curriculum.ProgramId = AcademicProgram_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 21
        public static string BaseQuery_CurriculumListProfile => 
                  @"SELECT
                         DISTINCT Curriculum.ID,
                         Curriculum.CurriculumCode,
                         Curriculum.CurriculumTitle,
                         Curriculum.ProgramId,
                         AcademicProgram_alias1.ProgramName AS ProgramId_AcademicProgram,
                         Curriculum.ApplicableCohortFrom,
                         Curriculum.VersionNumber,
                         Curriculum.EffectiveFromDate,
                         Curriculum.IsApprovedByBos,
                         Curriculum.IsActive
                    FROM [app].[Curriculum] Curriculum
                    LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias1 
                            ON Curriculum.ProgramId = AcademicProgram_alias1.ID
                    ";
        public static string CountQuery_CurriculumListProfile => 
                  @"SELECT COUNT(DISTINCT Curriculum.ID)
                    FROM [app].[Curriculum] Curriculum
                    LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias1 
                            ON Curriculum.ProgramId = AcademicProgram_alias1.ID
                    ";
        #endregion

    }
}
