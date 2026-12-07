namespace Application.Modules.ResearchPublication.Queries
{
    public static class ResearchPublicationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ResearchPublication 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ResearchPublication";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ResearchPublication]
                      (
                          CreatedBy,
                         CreatedDate,
                         PublicationCode,
                         PaperTitle,
                         FacultyId,
                         ResearchProjectId,
                         PublicationType,
                         ImpactFactor,
                         DoiLink,
                         PublishedDate
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @PublicationCode,
                         @PaperTitle,
                         @FacultyId,
                         @ResearchProjectId,
                         @PublicationType,
                         @ImpactFactor,
                         @DoiLink,
                         @PublishedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ResearchPublication 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  PublicationCode = @PublicationCode,
                  PaperTitle = @PaperTitle,
                  FacultyId = @FacultyId,
                  ResearchProjectId = @ResearchProjectId,
                  PublicationType = @PublicationType,
                  ImpactFactor = @ImpactFactor,
                  DoiLink = @DoiLink,
                  PublishedDate = @PublishedDate 
               WHERE ID = @ID";

        #endregion

        #region ResearchPublicationForm POST & PUT
        public static string CreateResearchPublicationForm => 
                    @"INSERT INTO [app].[ResearchPublication]
                      (
                          PublicationCode,
                        PaperTitle,
                        FacultyId,
                        ResearchProjectId,
                        PublicationType,
                        ImpactFactor,
                        DoiLink,
                        PublishedDate,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @PublicationCode,
                        @PaperTitle,
                        @FacultyId,
                        @ResearchProjectId,
                        @PublicationType,
                        @ImpactFactor,
                        @DoiLink,
                        @PublishedDate,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateResearchPublicationForm => 
                      @"UPDATE [app].ResearchPublication 
                        SET 
                           PublicationCode = @PublicationCode,
                           PaperTitle = @PaperTitle,
                           FacultyId = @FacultyId,
                           ResearchProjectId = @ResearchProjectId,
                           PublicationType = @PublicationType,
                           ImpactFactor = @ImpactFactor,
                           DoiLink = @DoiLink,
                           PublishedDate = @PublishedDate,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ResearchPublication]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ResearchPublication.*,
                         ResearchPublication.PublicationCode,
                         ResearchPublication.PaperTitle,
                         FacultyMember_alias1.FullName AS FacultyId_FacultyMember,
                         ResearchProject_alias2.ProjectTitle AS ResearchProjectId_ResearchProject,
                         ResearchPublication.PublicationType,
                         ResearchPublication.ImpactFactor,
                         ResearchPublication.PublishedDate
                    FROM [app].[ResearchPublication] ResearchPublication
                    LEFT JOIN [app].[FacultyMember] FacultyMember_alias1 
                        ON ResearchPublication.FacultyId = FacultyMember_alias1.ID
LEFT JOIN [app].[ResearchProject] ResearchProject_alias2 
                        ON ResearchPublication.ResearchProjectId = ResearchProject_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ResearchPublication.ID)
                     FROM [app].[ResearchPublication] ResearchPublication
                     LEFT JOIN [app].[FacultyMember] FacultyMember_alias1 
                        ON ResearchPublication.FacultyId = FacultyMember_alias1.ID
LEFT JOIN [app].[ResearchProject] ResearchProject_alias2 
                        ON ResearchPublication.ResearchProjectId = ResearchProject_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 48
        public static string BaseQuery_ResearchPublicationListProfile => 
                  @"SELECT
                         DISTINCT ResearchPublication.ID,
                         ResearchPublication.PublicationCode,
                         ResearchPublication.PaperTitle,
                         ResearchPublication.FacultyId,
                         FacultyMember_alias1.FullName AS FacultyId_FacultyMember,
                         ResearchPublication.ResearchProjectId,
                         ResearchProject_alias2.ProjectTitle AS ResearchProjectId_ResearchProject,
                         ResearchPublication.PublicationType,
                         ResearchPublication.ImpactFactor,
                         ResearchPublication.PublishedDate
                    FROM [app].[ResearchPublication] ResearchPublication
                    LEFT JOIN [app].[FacultyMember] FacultyMember_alias1 
                            ON ResearchPublication.FacultyId = FacultyMember_alias1.ID
LEFT JOIN [app].[ResearchProject] ResearchProject_alias2 
                            ON ResearchPublication.ResearchProjectId = ResearchProject_alias2.ID
                    ";
        public static string CountQuery_ResearchPublicationListProfile => 
                  @"SELECT COUNT(DISTINCT ResearchPublication.ID)
                    FROM [app].[ResearchPublication] ResearchPublication
                    LEFT JOIN [app].[FacultyMember] FacultyMember_alias1 
                            ON ResearchPublication.FacultyId = FacultyMember_alias1.ID
LEFT JOIN [app].[ResearchProject] ResearchProject_alias2 
                            ON ResearchPublication.ResearchProjectId = ResearchProject_alias2.ID
                    ";
        #endregion

    }
}
