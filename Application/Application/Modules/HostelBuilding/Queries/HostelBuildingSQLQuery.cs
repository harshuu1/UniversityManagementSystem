namespace Application.Modules.HostelBuilding.Queries
{
    public static class HostelBuildingSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].HostelBuilding 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].HostelBuilding";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[HostelBuilding]
                      (
                          CreatedBy,
                         CreatedDate,
                         HostelCode,
                         HostelName,
                         PlantId,
                         HostelType,
                         TotalRooms,
                         TotalBeds,
                         WardenName
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @HostelCode,
                         @HostelName,
                         @PlantId,
                         @HostelType,
                         @TotalRooms,
                         @TotalBeds,
                         @WardenName
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].HostelBuilding 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  HostelCode = @HostelCode,
                  HostelName = @HostelName,
                  PlantId = @PlantId,
                  HostelType = @HostelType,
                  TotalRooms = @TotalRooms,
                  TotalBeds = @TotalBeds,
                  WardenName = @WardenName 
               WHERE ID = @ID";

        #endregion

        #region HostelBuildingForm POST & PUT
        public static string CreateHostelBuildingForm => 
                    @"INSERT INTO [app].[HostelBuilding]
                      (
                          HostelCode,
                        HostelName,
                        PlantId,
                        HostelType,
                        TotalRooms,
                        TotalBeds,
                        WardenName,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @HostelCode,
                        @HostelName,
                        @PlantId,
                        @HostelType,
                        @TotalRooms,
                        @TotalBeds,
                        @WardenName,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateHostelBuildingForm => 
                      @"UPDATE [app].HostelBuilding 
                        SET 
                           HostelCode = @HostelCode,
                           HostelName = @HostelName,
                           PlantId = @PlantId,
                           HostelType = @HostelType,
                           TotalRooms = @TotalRooms,
                           TotalBeds = @TotalBeds,
                           WardenName = @WardenName,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[HostelBuilding]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT HostelBuilding.*,
                         HostelBuilding.HostelCode,
                         HostelBuilding.HostelName,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         HostelBuilding.HostelType,
                         HostelBuilding.TotalRooms,
                         HostelBuilding.TotalBeds,
                         HostelBuilding.WardenName
                    FROM [app].[HostelBuilding] HostelBuilding
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON HostelBuilding.PlantId = Campus_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT HostelBuilding.ID)
                     FROM [app].[HostelBuilding] HostelBuilding
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON HostelBuilding.PlantId = Campus_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 39
        public static string BaseQuery_HostelBuildingListProfile => 
                  @"SELECT
                         DISTINCT HostelBuilding.ID,
                         HostelBuilding.HostelCode,
                         HostelBuilding.HostelName,
                         HostelBuilding.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         HostelBuilding.HostelType,
                         HostelBuilding.TotalRooms,
                         HostelBuilding.TotalBeds,
                         HostelBuilding.WardenName
                    FROM [app].[HostelBuilding] HostelBuilding
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON HostelBuilding.PlantId = Campus_alias1.ID
                    ";
        public static string CountQuery_HostelBuildingListProfile => 
                  @"SELECT COUNT(DISTINCT HostelBuilding.ID)
                    FROM [app].[HostelBuilding] HostelBuilding
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON HostelBuilding.PlantId = Campus_alias1.ID
                    ";
        #endregion

    }
}
