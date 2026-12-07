namespace Application.Modules.ScholarshipScheme.Queries
{
    public static class ScholarshipSchemeSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ScholarshipScheme 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ScholarshipScheme";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ScholarshipScheme]
                      (
                          CreatedBy,
                         CreatedDate,
                         SchemeCode,
                         SchemeName,
                         EligibilityType,
                         MinCgpaRequired,
                         MaxWaiverPercent,
                         WaiverRangeMin,
                         WaiverRangeMax,
                         AnnualCapAmount,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @SchemeCode,
                         @SchemeName,
                         @EligibilityType,
                         @MinCgpaRequired,
                         @MaxWaiverPercent,
                         @WaiverRangeMin,
                         @WaiverRangeMax,
                         @AnnualCapAmount,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ScholarshipScheme 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  SchemeCode = @SchemeCode,
                  SchemeName = @SchemeName,
                  EligibilityType = @EligibilityType,
                  MinCgpaRequired = @MinCgpaRequired,
                  MaxWaiverPercent = @MaxWaiverPercent,
                  WaiverRangeMin = @WaiverRangeMin,
                  WaiverRangeMax = @WaiverRangeMax,
                  AnnualCapAmount = @AnnualCapAmount,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region ScholarshipSchemeForm POST & PUT
        public static string CreateScholarshipSchemeForm => 
                    @"INSERT INTO [app].[ScholarshipScheme]
                      (
                          SchemeCode,
                        SchemeName,
                        EligibilityType,
                        MinCgpaRequired,
                        MaxWaiverPercent,
                        WaiverRangeMin,
                        WaiverRangeMax,
                        AnnualCapAmount,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @SchemeCode,
                        @SchemeName,
                        @EligibilityType,
                        @MinCgpaRequired,
                        @MaxWaiverPercent,
                        @WaiverRangeMin,
                        @WaiverRangeMax,
                        @AnnualCapAmount,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateScholarshipSchemeForm => 
                      @"UPDATE [app].ScholarshipScheme 
                        SET 
                           SchemeCode = @SchemeCode,
                           SchemeName = @SchemeName,
                           EligibilityType = @EligibilityType,
                           MinCgpaRequired = @MinCgpaRequired,
                           MaxWaiverPercent = @MaxWaiverPercent,
                           WaiverRangeMin = @WaiverRangeMin,
                           WaiverRangeMax = @WaiverRangeMax,
                           AnnualCapAmount = @AnnualCapAmount,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ScholarshipScheme]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ScholarshipScheme.*,
                         ScholarshipScheme.SchemeCode,
                         ScholarshipScheme.SchemeName,
                         ScholarshipScheme.EligibilityType,
                         ScholarshipScheme.MinCgpaRequired,
                         ScholarshipScheme.MaxWaiverPercent,
                         ScholarshipScheme.AnnualCapAmount,
                         ScholarshipScheme.IsActive
                    FROM [app].[ScholarshipScheme] ScholarshipScheme
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ScholarshipScheme.ID)
                     FROM [app].[ScholarshipScheme] ScholarshipScheme
                     
                     ";
        #endregion

        #region LIST PROFILE 12
        public static string BaseQuery_ScholarshipSchemeListProfile => 
                  @"SELECT
                         DISTINCT ScholarshipScheme.ID,
                         ScholarshipScheme.SchemeCode,
                         ScholarshipScheme.SchemeName,
                         ScholarshipScheme.EligibilityType,
                         ScholarshipScheme.MinCgpaRequired,
                         ScholarshipScheme.MaxWaiverPercent,
                         ScholarshipScheme.AnnualCapAmount,
                         ScholarshipScheme.IsActive
                    FROM [app].[ScholarshipScheme] ScholarshipScheme
                    
                    ";
        public static string CountQuery_ScholarshipSchemeListProfile => 
                  @"SELECT COUNT(DISTINCT ScholarshipScheme.ID)
                    FROM [app].[ScholarshipScheme] ScholarshipScheme
                    
                    ";
        #endregion

    }
}
