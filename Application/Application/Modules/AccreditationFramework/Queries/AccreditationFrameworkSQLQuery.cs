namespace Application.Modules.AccreditationFramework.Queries
{
    public static class AccreditationFrameworkSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].AccreditationFramework 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].AccreditationFramework";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[AccreditationFramework]
                      (
                          CreatedBy,
                         CreatedDate,
                         FrameworkCode,
                         FrameworkName,
                         VersionYear,
                         MaxScoreScale,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @FrameworkCode,
                         @FrameworkName,
                         @VersionYear,
                         @MaxScoreScale,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].AccreditationFramework 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  FrameworkCode = @FrameworkCode,
                  FrameworkName = @FrameworkName,
                  VersionYear = @VersionYear,
                  MaxScoreScale = @MaxScoreScale,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region AccreditationFrameworkForm POST & PUT
        public static string CreateAccreditationFrameworkForm => 
                    @"INSERT INTO [app].[AccreditationFramework]
                      (
                          FrameworkCode,
                        FrameworkName,
                        VersionYear,
                        MaxScoreScale,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @FrameworkCode,
                        @FrameworkName,
                        @VersionYear,
                        @MaxScoreScale,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateAccreditationFrameworkForm => 
                      @"UPDATE [app].AccreditationFramework 
                        SET 
                           FrameworkCode = @FrameworkCode,
                           FrameworkName = @FrameworkName,
                           VersionYear = @VersionYear,
                           MaxScoreScale = @MaxScoreScale,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[AccreditationFramework]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT AccreditationFramework.*,
                         AccreditationFramework.FrameworkCode,
                         AccreditationFramework.FrameworkName,
                         AccreditationFramework.VersionYear,
                         AccreditationFramework.MaxScoreScale,
                         AccreditationFramework.IsActive
                    FROM [app].[AccreditationFramework] AccreditationFramework
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT AccreditationFramework.ID)
                     FROM [app].[AccreditationFramework] AccreditationFramework
                     
                     ";
        #endregion

        #region LIST PROFILE 13
        public static string BaseQuery_AccreditationFrameworkListProfile => 
                  @"SELECT
                         DISTINCT AccreditationFramework.ID,
                         AccreditationFramework.FrameworkCode,
                         AccreditationFramework.FrameworkName,
                         AccreditationFramework.VersionYear,
                         AccreditationFramework.MaxScoreScale,
                         AccreditationFramework.IsActive
                    FROM [app].[AccreditationFramework] AccreditationFramework
                    
                    ";
        public static string CountQuery_AccreditationFrameworkListProfile => 
                  @"SELECT COUNT(DISTINCT AccreditationFramework.ID)
                    FROM [app].[AccreditationFramework] AccreditationFramework
                    
                    ";
        #endregion

    }
}
