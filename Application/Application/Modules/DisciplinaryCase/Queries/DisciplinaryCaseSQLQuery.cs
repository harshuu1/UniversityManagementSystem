namespace Application.Modules.DisciplinaryCase.Queries
{
    public static class DisciplinaryCaseSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].DisciplinaryCase 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].DisciplinaryCase";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[DisciplinaryCase]
                      (
                          CreatedBy,
                         CreatedDate,
                         CaseNumber,
                         PlantId,
                         StudentId,
                         IncidentDate,
                         ViolationSummary,
                         CommitteeDecision,
                         CaseStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CaseNumber,
                         @PlantId,
                         @StudentId,
                         @IncidentDate,
                         @ViolationSummary,
                         @CommitteeDecision,
                         @CaseStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].DisciplinaryCase 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CaseNumber = @CaseNumber,
                  PlantId = @PlantId,
                  StudentId = @StudentId,
                  IncidentDate = @IncidentDate,
                  ViolationSummary = @ViolationSummary,
                  CommitteeDecision = @CommitteeDecision,
                  CaseStatus = @CaseStatus 
               WHERE ID = @ID";

        #endregion

        #region DisciplinaryCaseForm POST & PUT
        public static string CreateDisciplinaryCaseForm => 
                    @"INSERT INTO [app].[DisciplinaryCase]
                      (
                          CaseNumber,
                        PlantId,
                        StudentId,
                        IncidentDate,
                        ViolationSummary,
                        CommitteeDecision,
                        CaseStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CaseNumber,
                        @PlantId,
                        @StudentId,
                        @IncidentDate,
                        @ViolationSummary,
                        @CommitteeDecision,
                        @CaseStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateDisciplinaryCaseForm => 
                      @"UPDATE [app].DisciplinaryCase 
                        SET 
                           CaseNumber = @CaseNumber,
                           PlantId = @PlantId,
                           StudentId = @StudentId,
                           IncidentDate = @IncidentDate,
                           ViolationSummary = @ViolationSummary,
                           CommitteeDecision = @CommitteeDecision,
                           CaseStatus = @CaseStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[DisciplinaryCase]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT DisciplinaryCase.*,
                         DisciplinaryCase.CaseNumber,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         DisciplinaryCase.IncidentDate,
                         DisciplinaryCase.CommitteeDecision,
                         DisciplinaryCase.CaseStatus
                    FROM [app].[DisciplinaryCase] DisciplinaryCase
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON DisciplinaryCase.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON DisciplinaryCase.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT DisciplinaryCase.ID)
                     FROM [app].[DisciplinaryCase] DisciplinaryCase
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON DisciplinaryCase.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON DisciplinaryCase.StudentId = StudentProfile_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 54
        public static string BaseQuery_DisciplinaryCaseListProfile => 
                  @"SELECT
                         DISTINCT DisciplinaryCase.ID,
                         DisciplinaryCase.CaseNumber,
                         DisciplinaryCase.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         DisciplinaryCase.StudentId,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         DisciplinaryCase.IncidentDate,
                         DisciplinaryCase.CommitteeDecision,
                         DisciplinaryCase.CaseStatus
                    FROM [app].[DisciplinaryCase] DisciplinaryCase
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON DisciplinaryCase.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON DisciplinaryCase.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery_DisciplinaryCaseListProfile => 
                  @"SELECT COUNT(DISTINCT DisciplinaryCase.ID)
                    FROM [app].[DisciplinaryCase] DisciplinaryCase
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON DisciplinaryCase.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON DisciplinaryCase.StudentId = StudentProfile_alias2.ID
                    ";
        #endregion

    }
}
