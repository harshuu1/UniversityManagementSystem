namespace Application.Modules.CurriculumSubject.Queries
{
    public static class CurriculumSubjectSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].CurriculumSubject 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].CurriculumSubject";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[CurriculumSubject]
                      (
                          CurriculumId,
                         CreatedBy,
                         CreatedDate,
                         MappingCode,
                         SubjectId,
                         SemesterNumber,
                         CreditsAssigned,
                         IsMandatoryCore,
                         PrerequisiteCode
                      )
                      VALUES
                      (
                          @CurriculumId,
                         @CreatedBy,
                         @CreatedDate,
                         @MappingCode,
                         @SubjectId,
                         @SemesterNumber,
                         @CreditsAssigned,
                         @IsMandatoryCore,
                         @PrerequisiteCode
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].CurriculumSubject 
               SET
                  CurriculumId = @CurriculumId,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  MappingCode = @MappingCode,
                  SubjectId = @SubjectId,
                  SemesterNumber = @SemesterNumber,
                  CreditsAssigned = @CreditsAssigned,
                  IsMandatoryCore = @IsMandatoryCore,
                  PrerequisiteCode = @PrerequisiteCode 
               WHERE ID = @ID";

        #endregion

        #region CurriculumSubjectForm POST & PUT
        public static string CreateCurriculumSubjectForm => 
                    @"INSERT INTO [app].[CurriculumSubject]
                      (
                          MappingCode,
                        SubjectId,
                        SemesterNumber,
                        CreditsAssigned,
                        IsMandatoryCore,
                        PrerequisiteCode,
                        CreatedBy,
                        CreatedDate,
                        CurriculumId
                      )
                      VALUES
                      (
                          @MappingCode,
                        @SubjectId,
                        @SemesterNumber,
                        @CreditsAssigned,
                        @IsMandatoryCore,
                        @PrerequisiteCode,
                        @CreatedBy,
                        @CreatedDate,
                        @CurriculumId
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateCurriculumSubjectForm => 
                      @"UPDATE [app].CurriculumSubject 
                        SET 
                           MappingCode = @MappingCode,
                           SubjectId = @SubjectId,
                           SemesterNumber = @SemesterNumber,
                           CreditsAssigned = @CreditsAssigned,
                           IsMandatoryCore = @IsMandatoryCore,
                           PrerequisiteCode = @PrerequisiteCode,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate,
                           CurriculumId = @CurriculumId 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[CurriculumSubject]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT CurriculumSubject.*,
                         CurriculumSubject.MappingCode,
                         AcademicSubject_alias1.SubjectName AS SubjectId_AcademicSubject,
                         CurriculumSubject.SemesterNumber,
                         CurriculumSubject.CreditsAssigned,
                         CurriculumSubject.IsMandatoryCore,
                         CurriculumSubject.PrerequisiteCode
                    FROM [app].[CurriculumSubject] CurriculumSubject
                    LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias1 
                        ON CurriculumSubject.SubjectId = AcademicSubject_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT CurriculumSubject.ID)
                     FROM [app].[CurriculumSubject] CurriculumSubject
                     LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias1 
                        ON CurriculumSubject.SubjectId = AcademicSubject_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 22
        public static string BaseQuery_CurriculumSubjectListProfile => 
                  @"SELECT
                         DISTINCT CurriculumSubject.ID,
                         CurriculumSubject.MappingCode,
                         CurriculumSubject.SubjectId,
                         AcademicSubject_alias1.SubjectName AS SubjectId_AcademicSubject,
                         CurriculumSubject.SemesterNumber,
                         CurriculumSubject.CreditsAssigned,
                         CurriculumSubject.IsMandatoryCore,
                         CurriculumSubject.PrerequisiteCode
                    FROM [app].[CurriculumSubject] CurriculumSubject
                    LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias1 
                            ON CurriculumSubject.SubjectId = AcademicSubject_alias1.ID
                    ";
        public static string CountQuery_CurriculumSubjectListProfile => 
                  @"SELECT COUNT(DISTINCT CurriculumSubject.ID)
                    FROM [app].[CurriculumSubject] CurriculumSubject
                    LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias1 
                            ON CurriculumSubject.SubjectId = AcademicSubject_alias1.ID
                    ";
        #endregion

    }
}
