namespace Application.Modules.IqacCriterion.Queries
{
    public static class IqacCriterionSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].IqacCriterion 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].IqacCriterion";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[IqacCriterion]
                      (
                          CreatedBy,
                         CreatedDate,
                         CriterionCode,
                         CriterionTitle,
                         FrameworkId,
                         MaxWeightage,
                         CriterionType
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CriterionCode,
                         @CriterionTitle,
                         @FrameworkId,
                         @MaxWeightage,
                         @CriterionType
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].IqacCriterion 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CriterionCode = @CriterionCode,
                  CriterionTitle = @CriterionTitle,
                  FrameworkId = @FrameworkId,
                  MaxWeightage = @MaxWeightage,
                  CriterionType = @CriterionType 
               WHERE ID = @ID";

        #endregion

        #region IqacCriterionForm POST & PUT
        public static string CreateIqacCriterionForm => 
                    @"INSERT INTO [app].[IqacCriterion]
                      (
                          CriterionCode,
                        CriterionTitle,
                        FrameworkId,
                        MaxWeightage,
                        CriterionType,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CriterionCode,
                        @CriterionTitle,
                        @FrameworkId,
                        @MaxWeightage,
                        @CriterionType,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateIqacCriterionForm => 
                      @"UPDATE [app].IqacCriterion 
                        SET 
                           CriterionCode = @CriterionCode,
                           CriterionTitle = @CriterionTitle,
                           FrameworkId = @FrameworkId,
                           MaxWeightage = @MaxWeightage,
                           CriterionType = @CriterionType,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[IqacCriterion]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT IqacCriterion.*,
                         IqacCriterion.CriterionCode,
                         IqacCriterion.CriterionTitle,
                         AccreditationFramework_alias1.FrameworkName AS FrameworkId_AccreditationFramework,
                         IqacCriterion.MaxWeightage,
                         IqacCriterion.CriterionType
                    FROM [app].[IqacCriterion] IqacCriterion
                    LEFT JOIN [app].[AccreditationFramework] AccreditationFramework_alias1 
                        ON IqacCriterion.FrameworkId = AccreditationFramework_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT IqacCriterion.ID)
                     FROM [app].[IqacCriterion] IqacCriterion
                     LEFT JOIN [app].[AccreditationFramework] AccreditationFramework_alias1 
                        ON IqacCriterion.FrameworkId = AccreditationFramework_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 45
        public static string BaseQuery_IqacCriterionListProfile => 
                  @"SELECT
                         DISTINCT IqacCriterion.ID,
                         IqacCriterion.CriterionCode,
                         IqacCriterion.CriterionTitle,
                         IqacCriterion.FrameworkId,
                         AccreditationFramework_alias1.FrameworkName AS FrameworkId_AccreditationFramework,
                         IqacCriterion.MaxWeightage,
                         IqacCriterion.CriterionType
                    FROM [app].[IqacCriterion] IqacCriterion
                    LEFT JOIN [app].[AccreditationFramework] AccreditationFramework_alias1 
                            ON IqacCriterion.FrameworkId = AccreditationFramework_alias1.ID
                    ";
        public static string CountQuery_IqacCriterionListProfile => 
                  @"SELECT COUNT(DISTINCT IqacCriterion.ID)
                    FROM [app].[IqacCriterion] IqacCriterion
                    LEFT JOIN [app].[AccreditationFramework] AccreditationFramework_alias1 
                            ON IqacCriterion.FrameworkId = AccreditationFramework_alias1.ID
                    ";
        #endregion

    }
}
