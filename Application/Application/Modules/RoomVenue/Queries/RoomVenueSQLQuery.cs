namespace Application.Modules.RoomVenue.Queries
{
    public static class RoomVenueSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].RoomVenue 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].RoomVenue";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[RoomVenue]
                      (
                          CreatedBy,
                         CreatedDate,
                         RoomCode,
                         RoomName,
                         PlantId,
                         VenueType,
                         SeatingCapacity,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @RoomCode,
                         @RoomName,
                         @PlantId,
                         @VenueType,
                         @SeatingCapacity,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].RoomVenue 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  RoomCode = @RoomCode,
                  RoomName = @RoomName,
                  PlantId = @PlantId,
                  VenueType = @VenueType,
                  SeatingCapacity = @SeatingCapacity,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region RoomVenueForm POST & PUT
        public static string CreateRoomVenueForm => 
                    @"INSERT INTO [app].[RoomVenue]
                      (
                          RoomCode,
                        RoomName,
                        PlantId,
                        VenueType,
                        SeatingCapacity,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @RoomCode,
                        @RoomName,
                        @PlantId,
                        @VenueType,
                        @SeatingCapacity,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateRoomVenueForm => 
                      @"UPDATE [app].RoomVenue 
                        SET 
                           RoomCode = @RoomCode,
                           RoomName = @RoomName,
                           PlantId = @PlantId,
                           VenueType = @VenueType,
                           SeatingCapacity = @SeatingCapacity,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[RoomVenue]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT RoomVenue.*,
                         RoomVenue.RoomCode,
                         RoomVenue.RoomName,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         RoomVenue.VenueType,
                         RoomVenue.SeatingCapacity,
                         RoomVenue.IsActive
                    FROM [app].[RoomVenue] RoomVenue
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON RoomVenue.PlantId = Campus_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT RoomVenue.ID)
                     FROM [app].[RoomVenue] RoomVenue
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON RoomVenue.PlantId = Campus_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 10
        public static string BaseQuery_RoomVenueListProfile => 
                  @"SELECT
                         DISTINCT RoomVenue.ID,
                         RoomVenue.RoomCode,
                         RoomVenue.RoomName,
                         RoomVenue.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         RoomVenue.VenueType,
                         RoomVenue.SeatingCapacity,
                         RoomVenue.IsActive
                    FROM [app].[RoomVenue] RoomVenue
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON RoomVenue.PlantId = Campus_alias1.ID
                    ";
        public static string CountQuery_RoomVenueListProfile => 
                  @"SELECT COUNT(DISTINCT RoomVenue.ID)
                    FROM [app].[RoomVenue] RoomVenue
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON RoomVenue.PlantId = Campus_alias1.ID
                    ";
        #endregion

    }
}
