namespace Application.Modules.FeeHead.Queries
{
    public static class FeeHeadSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].FeeHead 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].FeeHead";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[FeeHead]
                      (
                          CreatedBy,
                         CreatedDate,
                         FeeHeadCode,
                         FeeHeadName,
                         FeeCategory,
                         DefaultAmount,
                         IsRefundable,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @FeeHeadCode,
                         @FeeHeadName,
                         @FeeCategory,
                         @DefaultAmount,
                         @IsRefundable,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].FeeHead 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  FeeHeadCode = @FeeHeadCode,
                  FeeHeadName = @FeeHeadName,
                  FeeCategory = @FeeCategory,
                  DefaultAmount = @DefaultAmount,
                  IsRefundable = @IsRefundable,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region FeeHeadForm POST & PUT
        public static string CreateFeeHeadForm => 
                    @"INSERT INTO [app].[FeeHead]
                      (
                          FeeHeadCode,
                        FeeHeadName,
                        FeeCategory,
                        DefaultAmount,
                        IsRefundable,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @FeeHeadCode,
                        @FeeHeadName,
                        @FeeCategory,
                        @DefaultAmount,
                        @IsRefundable,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateFeeHeadForm => 
                      @"UPDATE [app].FeeHead 
                        SET 
                           FeeHeadCode = @FeeHeadCode,
                           FeeHeadName = @FeeHeadName,
                           FeeCategory = @FeeCategory,
                           DefaultAmount = @DefaultAmount,
                           IsRefundable = @IsRefundable,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[FeeHead]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT FeeHead.*,
                         FeeHead.FeeHeadCode,
                         FeeHead.FeeHeadName,
                         FeeHead.FeeCategory,
                         FeeHead.DefaultAmount,
                         FeeHead.IsRefundable,
                         FeeHead.IsActive
                    FROM [app].[FeeHead] FeeHead
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT FeeHead.ID)
                     FROM [app].[FeeHead] FeeHead
                     
                     ";
        #endregion

        #region LIST PROFILE 11
        public static string BaseQuery_FeeHeadListProfile => 
                  @"SELECT
                         DISTINCT FeeHead.ID,
                         FeeHead.FeeHeadCode,
                         FeeHead.FeeHeadName,
                         FeeHead.FeeCategory,
                         FeeHead.DefaultAmount,
                         FeeHead.IsRefundable,
                         FeeHead.IsActive
                    FROM [app].[FeeHead] FeeHead
                    
                    ";
        public static string CountQuery_FeeHeadListProfile => 
                  @"SELECT COUNT(DISTINCT FeeHead.ID)
                    FROM [app].[FeeHead] FeeHead
                    
                    ";
        #endregion

    }
}
