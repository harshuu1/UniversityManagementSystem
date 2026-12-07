namespace Application.Modules.GrievanceTicket.Queries
{
    public static class GrievanceTicketSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].GrievanceTicket 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].GrievanceTicket";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[GrievanceTicket]
                      (
                          CreatedBy,
                         CreatedDate,
                         TicketNumber,
                         PlantId,
                         StudentId,
                         Category,
                         Priority,
                         Description,
                         TicketStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @TicketNumber,
                         @PlantId,
                         @StudentId,
                         @Category,
                         @Priority,
                         @Description,
                         @TicketStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].GrievanceTicket 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  TicketNumber = @TicketNumber,
                  PlantId = @PlantId,
                  StudentId = @StudentId,
                  Category = @Category,
                  Priority = @Priority,
                  Description = @Description,
                  TicketStatus = @TicketStatus 
               WHERE ID = @ID";

        #endregion

        #region GrievanceTicketForm POST & PUT
        public static string CreateGrievanceTicketForm => 
                    @"INSERT INTO [app].[GrievanceTicket]
                      (
                          TicketNumber,
                        PlantId,
                        StudentId,
                        Category,
                        Priority,
                        Description,
                        TicketStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @TicketNumber,
                        @PlantId,
                        @StudentId,
                        @Category,
                        @Priority,
                        @Description,
                        @TicketStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateGrievanceTicketForm => 
                      @"UPDATE [app].GrievanceTicket 
                        SET 
                           TicketNumber = @TicketNumber,
                           PlantId = @PlantId,
                           StudentId = @StudentId,
                           Category = @Category,
                           Priority = @Priority,
                           Description = @Description,
                           TicketStatus = @TicketStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[GrievanceTicket]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT GrievanceTicket.*,
                         GrievanceTicket.TicketNumber,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         GrievanceTicket.Category,
                         GrievanceTicket.Priority,
                         GrievanceTicket.TicketStatus
                    FROM [app].[GrievanceTicket] GrievanceTicket
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON GrievanceTicket.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON GrievanceTicket.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT GrievanceTicket.ID)
                     FROM [app].[GrievanceTicket] GrievanceTicket
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON GrievanceTicket.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON GrievanceTicket.StudentId = StudentProfile_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 53
        public static string BaseQuery_GrievanceTicketListProfile => 
                  @"SELECT
                         DISTINCT GrievanceTicket.ID,
                         GrievanceTicket.TicketNumber,
                         GrievanceTicket.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         GrievanceTicket.StudentId,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         GrievanceTicket.Category,
                         GrievanceTicket.Priority,
                         GrievanceTicket.TicketStatus
                    FROM [app].[GrievanceTicket] GrievanceTicket
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON GrievanceTicket.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON GrievanceTicket.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery_GrievanceTicketListProfile => 
                  @"SELECT COUNT(DISTINCT GrievanceTicket.ID)
                    FROM [app].[GrievanceTicket] GrievanceTicket
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON GrievanceTicket.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON GrievanceTicket.StudentId = StudentProfile_alias2.ID
                    ";
        #endregion

    }
}
