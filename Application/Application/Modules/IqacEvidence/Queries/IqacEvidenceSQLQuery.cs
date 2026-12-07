namespace Application.Modules.IqacEvidence.Queries
{
    public static class IqacEvidenceSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].IqacEvidence 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].IqacEvidence";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[IqacEvidence]
                      (
                          CreatedBy,
                         CreatedDate,
                         EvidenceCode,
                         PlantId,
                         DepartmentId,
                         CriterionId,
                         AcademicSessionId,
                         AchievedMetricValue,
                         ComplianceProgress,
                         VerificationStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @EvidenceCode,
                         @PlantId,
                         @DepartmentId,
                         @CriterionId,
                         @AcademicSessionId,
                         @AchievedMetricValue,
                         @ComplianceProgress,
                         @VerificationStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].IqacEvidence 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  EvidenceCode = @EvidenceCode,
                  PlantId = @PlantId,
                  DepartmentId = @DepartmentId,
                  CriterionId = @CriterionId,
                  AcademicSessionId = @AcademicSessionId,
                  AchievedMetricValue = @AchievedMetricValue,
                  ComplianceProgress = @ComplianceProgress,
                  VerificationStatus = @VerificationStatus 
               WHERE ID = @ID";

        #endregion

        #region IqacEvidenceForm POST & PUT
        public static string CreateIqacEvidenceForm => 
                    @"INSERT INTO [app].[IqacEvidence]
                      (
                          EvidenceCode,
                        PlantId,
                        DepartmentId,
                        CriterionId,
                        AcademicSessionId,
                        AchievedMetricValue,
                        ComplianceProgress,
                        VerificationStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @EvidenceCode,
                        @PlantId,
                        @DepartmentId,
                        @CriterionId,
                        @AcademicSessionId,
                        @AchievedMetricValue,
                        @ComplianceProgress,
                        @VerificationStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateIqacEvidenceForm => 
                      @"UPDATE [app].IqacEvidence 
                        SET 
                           EvidenceCode = @EvidenceCode,
                           PlantId = @PlantId,
                           DepartmentId = @DepartmentId,
                           CriterionId = @CriterionId,
                           AcademicSessionId = @AcademicSessionId,
                           AchievedMetricValue = @AchievedMetricValue,
                           ComplianceProgress = @ComplianceProgress,
                           VerificationStatus = @VerificationStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[IqacEvidence]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT IqacEvidence.*,
                         IqacEvidence.EvidenceCode,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         Department_alias2.DepartmentName AS DepartmentId_Department,
                         IqacCriterion_alias3.CriterionTitle AS CriterionId_IqacCriterion,
                         AcademicSession_alias4.SessionName AS AcademicSessionId_AcademicSession,
                         IqacEvidence.AchievedMetricValue,
                         IqacEvidence.ComplianceProgress,
                         IqacEvidence.VerificationStatus
                    FROM [app].[IqacEvidence] IqacEvidence
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON IqacEvidence.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                        ON IqacEvidence.DepartmentId = Department_alias2.ID
LEFT JOIN [app].[IqacCriterion] IqacCriterion_alias3 
                        ON IqacEvidence.CriterionId = IqacCriterion_alias3.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias4 
                        ON IqacEvidence.AcademicSessionId = AcademicSession_alias4.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT IqacEvidence.ID)
                     FROM [app].[IqacEvidence] IqacEvidence
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON IqacEvidence.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                        ON IqacEvidence.DepartmentId = Department_alias2.ID
LEFT JOIN [app].[IqacCriterion] IqacCriterion_alias3 
                        ON IqacEvidence.CriterionId = IqacCriterion_alias3.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias4 
                        ON IqacEvidence.AcademicSessionId = AcademicSession_alias4.ID
                     ";
        #endregion

        #region LIST PROFILE 46
        public static string BaseQuery_IqacEvidenceListProfile => 
                  @"SELECT
                         DISTINCT IqacEvidence.ID,
                         IqacEvidence.EvidenceCode,
                         IqacEvidence.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         IqacEvidence.DepartmentId,
                         Department_alias2.DepartmentName AS DepartmentId_Department,
                         IqacEvidence.CriterionId,
                         IqacCriterion_alias3.CriterionTitle AS CriterionId_IqacCriterion,
                         IqacEvidence.AcademicSessionId,
                         AcademicSession_alias4.SessionName AS AcademicSessionId_AcademicSession,
                         IqacEvidence.AchievedMetricValue,
                         IqacEvidence.ComplianceProgress,
                         IqacEvidence.VerificationStatus
                    FROM [app].[IqacEvidence] IqacEvidence
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON IqacEvidence.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                            ON IqacEvidence.DepartmentId = Department_alias2.ID
LEFT JOIN [app].[IqacCriterion] IqacCriterion_alias3 
                            ON IqacEvidence.CriterionId = IqacCriterion_alias3.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias4 
                            ON IqacEvidence.AcademicSessionId = AcademicSession_alias4.ID
                    ";
        public static string CountQuery_IqacEvidenceListProfile => 
                  @"SELECT COUNT(DISTINCT IqacEvidence.ID)
                    FROM [app].[IqacEvidence] IqacEvidence
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON IqacEvidence.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                            ON IqacEvidence.DepartmentId = Department_alias2.ID
LEFT JOIN [app].[IqacCriterion] IqacCriterion_alias3 
                            ON IqacEvidence.CriterionId = IqacCriterion_alias3.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias4 
                            ON IqacEvidence.AcademicSessionId = AcademicSession_alias4.ID
                    ";
        #endregion

        public static string DepartmentbyCampus => 
         @"SELECT *
            FROM [app].Department
            WHERE PlantId = @PlantId";
    }
}
