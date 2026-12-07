namespace Application.Modules.ResearchProject.Queries
{
    public static class ResearchProjectSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ResearchProject 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ResearchProject";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ResearchProject]
                      (
                          CreatedBy,
                         CreatedDate,
                         GrantCode,
                         ProjectTitle,
                         PlantId,
                         PrincipalInvestigatorId,
                         FundingAgency,
                         SanctionedGrant,
                         EthicsCleared,
                         WorkflowStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @GrantCode,
                         @ProjectTitle,
                         @PlantId,
                         @PrincipalInvestigatorId,
                         @FundingAgency,
                         @SanctionedGrant,
                         @EthicsCleared,
                         @WorkflowStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ResearchProject 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  GrantCode = @GrantCode,
                  ProjectTitle = @ProjectTitle,
                  PlantId = @PlantId,
                  PrincipalInvestigatorId = @PrincipalInvestigatorId,
                  FundingAgency = @FundingAgency,
                  SanctionedGrant = @SanctionedGrant,
                  EthicsCleared = @EthicsCleared,
                  WorkflowStatus = @WorkflowStatus 
               WHERE ID = @ID";

        #endregion

        #region ResearchProjectForm POST & PUT
        public static string CreateResearchProjectForm => 
                    @"INSERT INTO [app].[ResearchProject]
                      (
                          GrantCode,
                        ProjectTitle,
                        PlantId,
                        PrincipalInvestigatorId,
                        FundingAgency,
                        SanctionedGrant,
                        EthicsCleared,
                        WorkflowStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @GrantCode,
                        @ProjectTitle,
                        @PlantId,
                        @PrincipalInvestigatorId,
                        @FundingAgency,
                        @SanctionedGrant,
                        @EthicsCleared,
                        @WorkflowStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateResearchProjectForm => 
                      @"UPDATE [app].ResearchProject 
                        SET 
                           GrantCode = @GrantCode,
                           ProjectTitle = @ProjectTitle,
                           PlantId = @PlantId,
                           PrincipalInvestigatorId = @PrincipalInvestigatorId,
                           FundingAgency = @FundingAgency,
                           SanctionedGrant = @SanctionedGrant,
                           EthicsCleared = @EthicsCleared,
                           WorkflowStatus = @WorkflowStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ResearchProject]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ResearchProject.*,
                         ResearchProject.GrantCode,
                         ResearchProject.ProjectTitle,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         FacultyMember_alias2.FullName AS PrincipalInvestigatorId_FacultyMember,
                         ResearchProject.FundingAgency,
                         ResearchProject.SanctionedGrant,
                         ResearchProject.EthicsCleared,
                         ResearchProject.WorkflowStatus
                    FROM [app].[ResearchProject] ResearchProject
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON ResearchProject.PlantId = Campus_alias1.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias2 
                        ON ResearchProject.PrincipalInvestigatorId = FacultyMember_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ResearchProject.ID)
                     FROM [app].[ResearchProject] ResearchProject
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON ResearchProject.PlantId = Campus_alias1.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias2 
                        ON ResearchProject.PrincipalInvestigatorId = FacultyMember_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 47
        public static string BaseQuery_ResearchProjectListProfile => 
                  @"SELECT
                         DISTINCT ResearchProject.ID,
                         ResearchProject.GrantCode,
                         ResearchProject.ProjectTitle,
                         ResearchProject.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         ResearchProject.PrincipalInvestigatorId,
                         FacultyMember_alias2.FullName AS PrincipalInvestigatorId_FacultyMember,
                         ResearchProject.FundingAgency,
                         ResearchProject.SanctionedGrant,
                         ResearchProject.EthicsCleared,
                         ResearchProject.WorkflowStatus
                    FROM [app].[ResearchProject] ResearchProject
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON ResearchProject.PlantId = Campus_alias1.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias2 
                            ON ResearchProject.PrincipalInvestigatorId = FacultyMember_alias2.ID
                    ";
        public static string CountQuery_ResearchProjectListProfile => 
                  @"SELECT COUNT(DISTINCT ResearchProject.ID)
                    FROM [app].[ResearchProject] ResearchProject
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON ResearchProject.PlantId = Campus_alias1.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias2 
                            ON ResearchProject.PrincipalInvestigatorId = FacultyMember_alias2.ID
                    ";
        #endregion

    }
}
