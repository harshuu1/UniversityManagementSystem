namespace Application.Modules.GradeScaleConfig.Queries
{
    public static class GradeScaleConfigSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].GradeScaleConfig 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].GradeScaleConfig";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[GradeScaleConfig]
                      (
                          CreatedBy,
                         CreatedDate,
                         RegulationCode,
                         GradeLetter,
                         MinPercentage,
                         MaxPercentage,
                         GradePoints,
                         IsPassGrade,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @RegulationCode,
                         @GradeLetter,
                         @MinPercentage,
                         @MaxPercentage,
                         @GradePoints,
                         @IsPassGrade,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].GradeScaleConfig 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  RegulationCode = @RegulationCode,
                  GradeLetter = @GradeLetter,
                  MinPercentage = @MinPercentage,
                  MaxPercentage = @MaxPercentage,
                  GradePoints = @GradePoints,
                  IsPassGrade = @IsPassGrade,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region GradeScaleConfigForm POST & PUT
        public static string CreateGradeScaleConfigForm => 
                    @"INSERT INTO [app].[GradeScaleConfig]
                      (
                          RegulationCode,
                        GradeLetter,
                        MinPercentage,
                        MaxPercentage,
                        GradePoints,
                        IsPassGrade,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @RegulationCode,
                        @GradeLetter,
                        @MinPercentage,
                        @MaxPercentage,
                        @GradePoints,
                        @IsPassGrade,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateGradeScaleConfigForm => 
                      @"UPDATE [app].GradeScaleConfig 
                        SET 
                           RegulationCode = @RegulationCode,
                           GradeLetter = @GradeLetter,
                           MinPercentage = @MinPercentage,
                           MaxPercentage = @MaxPercentage,
                           GradePoints = @GradePoints,
                           IsPassGrade = @IsPassGrade,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[GradeScaleConfig]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT GradeScaleConfig.*,
                         GradeScaleConfig.RegulationCode,
                         GradeScaleConfig.GradeLetter,
                         GradeScaleConfig.MinPercentage,
                         GradeScaleConfig.MaxPercentage,
                         GradeScaleConfig.GradePoints,
                         GradeScaleConfig.IsPassGrade,
                         GradeScaleConfig.IsActive
                    FROM [app].[GradeScaleConfig] GradeScaleConfig
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT GradeScaleConfig.ID)
                     FROM [app].[GradeScaleConfig] GradeScaleConfig
                     
                     ";
        #endregion

        #region LIST PROFILE 9
        public static string BaseQuery_GradeScaleConfigListProfile => 
                  @"SELECT
                         DISTINCT GradeScaleConfig.ID,
                         GradeScaleConfig.RegulationCode,
                         GradeScaleConfig.GradeLetter,
                         GradeScaleConfig.MinPercentage,
                         GradeScaleConfig.MaxPercentage,
                         GradeScaleConfig.GradePoints,
                         GradeScaleConfig.IsPassGrade,
                         GradeScaleConfig.IsActive
                    FROM [app].[GradeScaleConfig] GradeScaleConfig
                    
                    ";
        public static string CountQuery_GradeScaleConfigListProfile => 
                  @"SELECT COUNT(DISTINCT GradeScaleConfig.ID)
                    FROM [app].[GradeScaleConfig] GradeScaleConfig
                    
                    ";
        #endregion

    }
}
