namespace Application.Modules.University.Queries
{
    public static class UniversitySQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].University 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].University";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[University]
                      (
                          CreatedBy,
                         CreatedDate,
                         UniversityCode,
                         UniversityName,
                         UniversityType,
                         EstablishedYear,
                         BrandColor,
                         UniversityLogo,
                         ChancellorName,
                         ViceChancellorName,
                         UgcAccreditationId,
                         OfficialEmail,
                         Website,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @UniversityCode,
                         @UniversityName,
                         @UniversityType,
                         @EstablishedYear,
                         @BrandColor,
                         @UniversityLogo,
                         @ChancellorName,
                         @ViceChancellorName,
                         @UgcAccreditationId,
                         @OfficialEmail,
                         @Website,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].University 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  UniversityCode = @UniversityCode,
                  UniversityName = @UniversityName,
                  UniversityType = @UniversityType,
                  EstablishedYear = @EstablishedYear,
                  BrandColor = @BrandColor,
                  UniversityLogo = @UniversityLogo,
                  ChancellorName = @ChancellorName,
                  ViceChancellorName = @ViceChancellorName,
                  UgcAccreditationId = @UgcAccreditationId,
                  OfficialEmail = @OfficialEmail,
                  Website = @Website,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region UniversityForm POST & PUT
        public static string CreateUniversityForm => 
                    @"INSERT INTO [app].[University]
                      (
                          UniversityCode,
                        UniversityName,
                        UniversityType,
                        EstablishedYear,
                        BrandColor,
                        UniversityLogo,
                        ChancellorName,
                        ViceChancellorName,
                        UgcAccreditationId,
                        OfficialEmail,
                        Website,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @UniversityCode,
                        @UniversityName,
                        @UniversityType,
                        @EstablishedYear,
                        @BrandColor,
                        @UniversityLogo,
                        @ChancellorName,
                        @ViceChancellorName,
                        @UgcAccreditationId,
                        @OfficialEmail,
                        @Website,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateUniversityForm => 
                      @"UPDATE [app].University 
                        SET 
                           UniversityCode = @UniversityCode,
                           UniversityName = @UniversityName,
                           UniversityType = @UniversityType,
                           EstablishedYear = @EstablishedYear,
                           BrandColor = @BrandColor,
                           UniversityLogo = @UniversityLogo,
                           ChancellorName = @ChancellorName,
                           ViceChancellorName = @ViceChancellorName,
                           UgcAccreditationId = @UgcAccreditationId,
                           OfficialEmail = @OfficialEmail,
                           Website = @Website,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[University]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT University.*,
                         University.UniversityCode,
                         University.UniversityName,
                         University.UniversityType,
                         University.EstablishedYear,
                         University.ChancellorName,
                         University.ViceChancellorName,
                         University.UgcAccreditationId,
                         University.OfficialEmail,
                         University.IsActive
                    FROM [app].[University] University
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT University.ID)
                     FROM [app].[University] University
                     
                     ";
        #endregion

        #region LIST PROFILE 1
        public static string BaseQuery_UniversityListProfile => 
                  @"SELECT
                         DISTINCT University.ID,
                         University.UniversityCode,
                         University.UniversityName,
                         University.UniversityType,
                         University.EstablishedYear,
                         University.ChancellorName,
                         University.ViceChancellorName,
                         University.UgcAccreditationId,
                         University.OfficialEmail,
                         University.IsActive
                    FROM [app].[University] University
                    
                    ";
        public static string CountQuery_UniversityListProfile => 
                  @"SELECT COUNT(DISTINCT University.ID)
                    FROM [app].[University] University
                    
                    ";
        #endregion

    }
}
