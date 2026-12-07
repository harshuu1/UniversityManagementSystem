namespace Application.Modules.Department.Queries
{
    public static class DepartmentSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].Department 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].Department";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[Department]
                      (
                          CreatedBy,
                         CreatedDate,
                         DepartmentCode,
                         DepartmentName,
                         PlantId,
                         CollegeId,
                         HodName,
                         DepartmentEmail,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @DepartmentCode,
                         @DepartmentName,
                         @PlantId,
                         @CollegeId,
                         @HodName,
                         @DepartmentEmail,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].Department 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  DepartmentCode = @DepartmentCode,
                  DepartmentName = @DepartmentName,
                  PlantId = @PlantId,
                  CollegeId = @CollegeId,
                  HodName = @HodName,
                  DepartmentEmail = @DepartmentEmail,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region DepartmentForm POST & PUT
        public static string CreateDepartmentForm => 
                    @"INSERT INTO [app].[Department]
                      (
                          DepartmentCode,
                        DepartmentName,
                        PlantId,
                        CollegeId,
                        HodName,
                        DepartmentEmail,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @DepartmentCode,
                        @DepartmentName,
                        @PlantId,
                        @CollegeId,
                        @HodName,
                        @DepartmentEmail,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateDepartmentForm => 
                      @"UPDATE [app].Department 
                        SET 
                           DepartmentCode = @DepartmentCode,
                           DepartmentName = @DepartmentName,
                           PlantId = @PlantId,
                           CollegeId = @CollegeId,
                           HodName = @HodName,
                           DepartmentEmail = @DepartmentEmail,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[Department]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT Department.*,
                         Department.DepartmentCode,
                         Department.DepartmentName,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         College_alias2.CollegeName AS CollegeId_College,
                         Department.HodName,
                         Department.DepartmentEmail,
                         Department.IsActive
                    FROM [app].[Department] Department
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON Department.PlantId = Campus_alias1.ID
LEFT JOIN [app].[College] College_alias2 
                        ON Department.CollegeId = College_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT Department.ID)
                     FROM [app].[Department] Department
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON Department.PlantId = Campus_alias1.ID
LEFT JOIN [app].[College] College_alias2 
                        ON Department.CollegeId = College_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 4
        public static string BaseQuery_DepartmentListProfile => 
                  @"SELECT
                         DISTINCT Department.ID,
                         Department.DepartmentCode,
                         Department.DepartmentName,
                         Department.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         Department.CollegeId,
                         College_alias2.CollegeName AS CollegeId_College,
                         Department.HodName,
                         Department.DepartmentEmail,
                         Department.IsActive
                    FROM [app].[Department] Department
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON Department.PlantId = Campus_alias1.ID
LEFT JOIN [app].[College] College_alias2 
                            ON Department.CollegeId = College_alias2.ID
                    ";
        public static string CountQuery_DepartmentListProfile => 
                  @"SELECT COUNT(DISTINCT Department.ID)
                    FROM [app].[Department] Department
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON Department.PlantId = Campus_alias1.ID
LEFT JOIN [app].[College] College_alias2 
                            ON Department.CollegeId = College_alias2.ID
                    ";
        #endregion

        public static string CollegebyCampus => 
         @"SELECT *
            FROM [app].College
            WHERE PlantId = @PlantId";
    }
}
