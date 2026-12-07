namespace Application.Modules.Designation.Queries
{
    public static class DesignationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].Designation 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].Designation";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[Designation]
                      (
                          CreatedBy,
                         CreatedDate,
                         DesignationCode,
                         DesignationTitle,
                         Category,
                         HierarchyLevel,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @DesignationCode,
                         @DesignationTitle,
                         @Category,
                         @HierarchyLevel,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].Designation 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  DesignationCode = @DesignationCode,
                  DesignationTitle = @DesignationTitle,
                  Category = @Category,
                  HierarchyLevel = @HierarchyLevel,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region DesignationForm POST & PUT
        public static string CreateDesignationForm => 
                    @"INSERT INTO [app].[Designation]
                      (
                          DesignationCode,
                        DesignationTitle,
                        Category,
                        HierarchyLevel,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @DesignationCode,
                        @DesignationTitle,
                        @Category,
                        @HierarchyLevel,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateDesignationForm => 
                      @"UPDATE [app].Designation 
                        SET 
                           DesignationCode = @DesignationCode,
                           DesignationTitle = @DesignationTitle,
                           Category = @Category,
                           HierarchyLevel = @HierarchyLevel,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[Designation]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT Designation.*,
                         Designation.DesignationCode,
                         Designation.DesignationTitle,
                         Designation.Category,
                         Designation.HierarchyLevel,
                         Designation.IsActive
                    FROM [app].[Designation] Designation
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT Designation.ID)
                     FROM [app].[Designation] Designation
                     
                     ";
        #endregion

        #region LIST PROFILE 5
        public static string BaseQuery_DesignationListProfile => 
                  @"SELECT
                         DISTINCT Designation.ID,
                         Designation.DesignationCode,
                         Designation.DesignationTitle,
                         Designation.Category,
                         Designation.HierarchyLevel,
                         Designation.IsActive
                    FROM [app].[Designation] Designation
                    
                    ";
        public static string CountQuery_DesignationListProfile => 
                  @"SELECT COUNT(DISTINCT Designation.ID)
                    FROM [app].[Designation] Designation
                    
                    ";
        #endregion

    }
}
