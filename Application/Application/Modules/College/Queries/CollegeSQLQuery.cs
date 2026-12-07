namespace Application.Modules.College.Queries
{
    public static class CollegeSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].College 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].College";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[College]
                      (
                          CreatedBy,
                         CreatedDate,
                         CollegeCode,
                         CollegeName,
                         UniversityId,
                         PlantId,
                         PrincipalName,
                         CollegeType,
                         AicteOrNmcCode,
                         IsAutonomous,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CollegeCode,
                         @CollegeName,
                         @UniversityId,
                         @PlantId,
                         @PrincipalName,
                         @CollegeType,
                         @AicteOrNmcCode,
                         @IsAutonomous,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].College 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CollegeCode = @CollegeCode,
                  CollegeName = @CollegeName,
                  UniversityId = @UniversityId,
                  PlantId = @PlantId,
                  PrincipalName = @PrincipalName,
                  CollegeType = @CollegeType,
                  AicteOrNmcCode = @AicteOrNmcCode,
                  IsAutonomous = @IsAutonomous,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region CollegeForm POST & PUT
        public static string CreateCollegeForm => 
                    @"INSERT INTO [app].[College]
                      (
                          CollegeCode,
                        CollegeName,
                        UniversityId,
                        PlantId,
                        PrincipalName,
                        CollegeType,
                        AicteOrNmcCode,
                        IsAutonomous,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CollegeCode,
                        @CollegeName,
                        @UniversityId,
                        @PlantId,
                        @PrincipalName,
                        @CollegeType,
                        @AicteOrNmcCode,
                        @IsAutonomous,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateCollegeForm => 
                      @"UPDATE [app].College 
                        SET 
                           CollegeCode = @CollegeCode,
                           CollegeName = @CollegeName,
                           UniversityId = @UniversityId,
                           PlantId = @PlantId,
                           PrincipalName = @PrincipalName,
                           CollegeType = @CollegeType,
                           AicteOrNmcCode = @AicteOrNmcCode,
                           IsAutonomous = @IsAutonomous,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[College]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT College.*,
                         College.CollegeCode,
                         College.CollegeName,
                         University_alias1.UniversityName AS UniversityId_University,
                         Campus_alias2.CampusName AS PlantId_Campus,
                         College.PrincipalName,
                         College.CollegeType,
                         College.AicteOrNmcCode,
                         College.IsAutonomous,
                         College.IsActive
                    FROM [app].[College] College
                    LEFT JOIN [app].[University] University_alias1 
                        ON College.UniversityId = University_alias1.ID
LEFT JOIN [app].[Campus] Campus_alias2 
                        ON College.PlantId = Campus_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT College.ID)
                     FROM [app].[College] College
                     LEFT JOIN [app].[University] University_alias1 
                        ON College.UniversityId = University_alias1.ID
LEFT JOIN [app].[Campus] Campus_alias2 
                        ON College.PlantId = Campus_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 3
        public static string BaseQuery_CollegeListProfile => 
                  @"SELECT
                         DISTINCT College.ID,
                         College.CollegeCode,
                         College.CollegeName,
                         College.UniversityId,
                         University_alias1.UniversityName AS UniversityId_University,
                         College.PlantId,
                         Campus_alias2.CampusName AS PlantId_Campus,
                         College.PrincipalName,
                         College.CollegeType,
                         College.AicteOrNmcCode,
                         College.IsAutonomous,
                         College.IsActive
                    FROM [app].[College] College
                    LEFT JOIN [app].[University] University_alias1 
                            ON College.UniversityId = University_alias1.ID
LEFT JOIN [app].[Campus] Campus_alias2 
                            ON College.PlantId = Campus_alias2.ID
                    ";
        public static string CountQuery_CollegeListProfile => 
                  @"SELECT COUNT(DISTINCT College.ID)
                    FROM [app].[College] College
                    LEFT JOIN [app].[University] University_alias1 
                            ON College.UniversityId = University_alias1.ID
LEFT JOIN [app].[Campus] Campus_alias2 
                            ON College.PlantId = Campus_alias2.ID
                    ";
        #endregion

        public static string CampusbyUniversity => 
         @"SELECT *
            FROM [app].Campus
            WHERE UniversityId = @UniversityId";
    }
}
