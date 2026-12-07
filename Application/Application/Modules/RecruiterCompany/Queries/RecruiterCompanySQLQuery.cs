namespace Application.Modules.RecruiterCompany.Queries
{
    public static class RecruiterCompanySQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].RecruiterCompany 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].RecruiterCompany";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[RecruiterCompany]
                      (
                          CreatedBy,
                         CreatedDate,
                         CompanyCode,
                         CompanyName,
                         IndustrySector,
                         HrContactName,
                         HrEmail,
                         PartnerTierRating,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CompanyCode,
                         @CompanyName,
                         @IndustrySector,
                         @HrContactName,
                         @HrEmail,
                         @PartnerTierRating,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].RecruiterCompany 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CompanyCode = @CompanyCode,
                  CompanyName = @CompanyName,
                  IndustrySector = @IndustrySector,
                  HrContactName = @HrContactName,
                  HrEmail = @HrEmail,
                  PartnerTierRating = @PartnerTierRating,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region RecruiterCompanyForm POST & PUT
        public static string CreateRecruiterCompanyForm => 
                    @"INSERT INTO [app].[RecruiterCompany]
                      (
                          CompanyCode,
                        CompanyName,
                        IndustrySector,
                        HrContactName,
                        HrEmail,
                        PartnerTierRating,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CompanyCode,
                        @CompanyName,
                        @IndustrySector,
                        @HrContactName,
                        @HrEmail,
                        @PartnerTierRating,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateRecruiterCompanyForm => 
                      @"UPDATE [app].RecruiterCompany 
                        SET 
                           CompanyCode = @CompanyCode,
                           CompanyName = @CompanyName,
                           IndustrySector = @IndustrySector,
                           HrContactName = @HrContactName,
                           HrEmail = @HrEmail,
                           PartnerTierRating = @PartnerTierRating,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[RecruiterCompany]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT RecruiterCompany.*,
                         RecruiterCompany.CompanyCode,
                         RecruiterCompany.CompanyName,
                         RecruiterCompany.IndustrySector,
                         RecruiterCompany.HrContactName,
                         RecruiterCompany.HrEmail,
                         RecruiterCompany.PartnerTierRating,
                         RecruiterCompany.IsActive
                    FROM [app].[RecruiterCompany] RecruiterCompany
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT RecruiterCompany.ID)
                     FROM [app].[RecruiterCompany] RecruiterCompany
                     
                     ";
        #endregion

        #region LIST PROFILE 14
        public static string BaseQuery_RecruiterCompanyListProfile => 
                  @"SELECT
                         DISTINCT RecruiterCompany.ID,
                         RecruiterCompany.CompanyCode,
                         RecruiterCompany.CompanyName,
                         RecruiterCompany.IndustrySector,
                         RecruiterCompany.HrContactName,
                         RecruiterCompany.HrEmail,
                         RecruiterCompany.PartnerTierRating,
                         RecruiterCompany.IsActive
                    FROM [app].[RecruiterCompany] RecruiterCompany
                    
                    ";
        public static string CountQuery_RecruiterCompanyListProfile => 
                  @"SELECT COUNT(DISTINCT RecruiterCompany.ID)
                    FROM [app].[RecruiterCompany] RecruiterCompany
                    
                    ";
        #endregion

    }
}
