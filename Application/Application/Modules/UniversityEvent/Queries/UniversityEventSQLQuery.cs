namespace Application.Modules.UniversityEvent.Queries
{
    public static class UniversityEventSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].UniversityEvent 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].UniversityEvent";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[UniversityEvent]
                      (
                          CreatedBy,
                         CreatedDate,
                         EventCode,
                         EventTitle,
                         PlantId,
                         EventCategory,
                         EventDate,
                         EventDuration,
                         VenueId,
                         EventStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @EventCode,
                         @EventTitle,
                         @PlantId,
                         @EventCategory,
                         @EventDate,
                         @EventDuration,
                         @VenueId,
                         @EventStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].UniversityEvent 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  EventCode = @EventCode,
                  EventTitle = @EventTitle,
                  PlantId = @PlantId,
                  EventCategory = @EventCategory,
                  EventDate = @EventDate,
                  EventDuration = @EventDuration,
                  VenueId = @VenueId,
                  EventStatus = @EventStatus 
               WHERE ID = @ID";

        #endregion

        #region UniversityEventForm POST & PUT
        public static string CreateUniversityEventForm => 
                    @"INSERT INTO [app].[UniversityEvent]
                      (
                          EventCode,
                        EventTitle,
                        PlantId,
                        EventCategory,
                        EventDate,
                        EventDuration,
                        VenueId,
                        EventStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @EventCode,
                        @EventTitle,
                        @PlantId,
                        @EventCategory,
                        @EventDate,
                        @EventDuration,
                        @VenueId,
                        @EventStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateUniversityEventForm => 
                      @"UPDATE [app].UniversityEvent 
                        SET 
                           EventCode = @EventCode,
                           EventTitle = @EventTitle,
                           PlantId = @PlantId,
                           EventCategory = @EventCategory,
                           EventDate = @EventDate,
                           EventDuration = @EventDuration,
                           VenueId = @VenueId,
                           EventStatus = @EventStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[UniversityEvent]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT UniversityEvent.*,
                         UniversityEvent.EventCode,
                         UniversityEvent.EventTitle,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         UniversityEvent.EventCategory,
                         UniversityEvent.EventDate,
                         UniversityEvent.EventDuration,
                         RoomVenue_alias2.RoomName AS VenueId_RoomVenue,
                         UniversityEvent.EventStatus
                    FROM [app].[UniversityEvent] UniversityEvent
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON UniversityEvent.PlantId = Campus_alias1.ID
LEFT JOIN [app].[RoomVenue] RoomVenue_alias2 
                        ON UniversityEvent.VenueId = RoomVenue_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT UniversityEvent.ID)
                     FROM [app].[UniversityEvent] UniversityEvent
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON UniversityEvent.PlantId = Campus_alias1.ID
LEFT JOIN [app].[RoomVenue] RoomVenue_alias2 
                        ON UniversityEvent.VenueId = RoomVenue_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 51
        public static string BaseQuery_UniversityEventListProfile => 
                  @"SELECT
                         DISTINCT UniversityEvent.ID,
                         UniversityEvent.EventCode,
                         UniversityEvent.EventTitle,
                         UniversityEvent.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         UniversityEvent.EventCategory,
                         UniversityEvent.EventDate,
                         UniversityEvent.EventDuration,
                         UniversityEvent.VenueId,
                         RoomVenue_alias2.RoomName AS VenueId_RoomVenue,
                         UniversityEvent.EventStatus
                    FROM [app].[UniversityEvent] UniversityEvent
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON UniversityEvent.PlantId = Campus_alias1.ID
LEFT JOIN [app].[RoomVenue] RoomVenue_alias2 
                            ON UniversityEvent.VenueId = RoomVenue_alias2.ID
                    ";
        public static string CountQuery_UniversityEventListProfile => 
                  @"SELECT COUNT(DISTINCT UniversityEvent.ID)
                    FROM [app].[UniversityEvent] UniversityEvent
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON UniversityEvent.PlantId = Campus_alias1.ID
LEFT JOIN [app].[RoomVenue] RoomVenue_alias2 
                            ON UniversityEvent.VenueId = RoomVenue_alias2.ID
                    ";
        #endregion

        public static string RoomVenuebyCampus => 
         @"SELECT *
            FROM [app].RoomVenue
            WHERE PlantId = @PlantId";
    }
}
