namespace Application.Modules.Campus.Queries
{
    public static class CampusSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].Campus 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].Campus";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[Campus]
                      (
                          CreatedBy,
                         CreatedDate,
                         CampusCode,
                         CampusName,
                         UniversityId,
                         CampusDirector,
                         City,
                         State,
                         Address,
                         ThemeColor,
                         IsMainCampus,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CampusCode,
                         @CampusName,
                         @UniversityId,
                         @CampusDirector,
                         @City,
                         @State,
                         @Address,
                         @ThemeColor,
                         @IsMainCampus,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].Campus 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CampusCode = @CampusCode,
                  CampusName = @CampusName,
                  UniversityId = @UniversityId,
                  CampusDirector = @CampusDirector,
                  City = @City,
                  State = @State,
                  Address = @Address,
                  ThemeColor = @ThemeColor,
                  IsMainCampus = @IsMainCampus,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region CampusForm POST & PUT
        public static string CreateCampusForm => 
                    @"INSERT INTO [app].[Campus]
                      (
                          CampusCode,
                        CampusName,
                        UniversityId,
                        CampusDirector,
                        City,
                        State,
                        Address,
                        ThemeColor,
                        IsMainCampus,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CampusCode,
                        @CampusName,
                        @UniversityId,
                        @CampusDirector,
                        @City,
                        @State,
                        @Address,
                        @ThemeColor,
                        @IsMainCampus,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateCampusForm => 
                      @"UPDATE [app].Campus 
                        SET 
                           CampusCode = @CampusCode,
                           CampusName = @CampusName,
                           UniversityId = @UniversityId,
                           CampusDirector = @CampusDirector,
                           City = @City,
                           State = @State,
                           Address = @Address,
                           ThemeColor = @ThemeColor,
                           IsMainCampus = @IsMainCampus,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[Campus]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT Campus.*,
                         Campus.CampusCode,
                         Campus.CampusName,
                         University_alias1.UniversityName AS UniversityId_University,
                         Campus.CampusDirector,
                         Campus.City,
                         Campus.State,
                         Campus.IsMainCampus,
                         Campus.IsActive
                    FROM [app].[Campus] Campus
                    LEFT JOIN [app].[University] University_alias1 
                        ON Campus.UniversityId = University_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT Campus.ID)
                     FROM [app].[Campus] Campus
                     LEFT JOIN [app].[University] University_alias1 
                        ON Campus.UniversityId = University_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 2
        public static string BaseQuery_CampusListProfile => 
                  @"SELECT
                         DISTINCT Campus.ID,
                         Campus.CampusCode,
                         Campus.CampusName,
                         Campus.UniversityId,
                         University_alias1.UniversityName AS UniversityId_University,
                         Campus.CampusDirector,
                         Campus.City,
                         Campus.State,
                         Campus.IsMainCampus,
                         Campus.IsActive
                    FROM [app].[Campus] Campus
                    LEFT JOIN [app].[University] University_alias1 
                            ON Campus.UniversityId = University_alias1.ID
                    ";
        public static string CountQuery_CampusListProfile => 
                  @"SELECT COUNT(DISTINCT Campus.ID)
                    FROM [app].[Campus] Campus
                    LEFT JOIN [app].[University] University_alias1 
                            ON Campus.UniversityId = University_alias1.ID
                    ";
        #endregion

    }
}
