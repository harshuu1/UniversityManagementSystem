namespace Application.Modules.TransportPass.Queries
{
    public static class TransportPassSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].TransportPass 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].TransportPass";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[TransportPass]
                      (
                          CreatedBy,
                         CreatedDate,
                         PassNumber,
                         RouteId,
                         StudentId,
                         BoardingStop,
                         ValidUntil,
                         PassBarcode,
                         PassStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @PassNumber,
                         @RouteId,
                         @StudentId,
                         @BoardingStop,
                         @ValidUntil,
                         @PassBarcode,
                         @PassStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].TransportPass 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  PassNumber = @PassNumber,
                  RouteId = @RouteId,
                  StudentId = @StudentId,
                  BoardingStop = @BoardingStop,
                  ValidUntil = @ValidUntil,
                  PassBarcode = @PassBarcode,
                  PassStatus = @PassStatus 
               WHERE ID = @ID";

        #endregion

        #region TransportPassForm POST & PUT
        public static string CreateTransportPassForm => 
                    @"INSERT INTO [app].[TransportPass]
                      (
                          PassNumber,
                        RouteId,
                        StudentId,
                        BoardingStop,
                        ValidUntil,
                        PassBarcode,
                        PassStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @PassNumber,
                        @RouteId,
                        @StudentId,
                        @BoardingStop,
                        @ValidUntil,
                        @PassBarcode,
                        @PassStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateTransportPassForm => 
                      @"UPDATE [app].TransportPass 
                        SET 
                           PassNumber = @PassNumber,
                           RouteId = @RouteId,
                           StudentId = @StudentId,
                           BoardingStop = @BoardingStop,
                           ValidUntil = @ValidUntil,
                           PassBarcode = @PassBarcode,
                           PassStatus = @PassStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[TransportPass]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT TransportPass.*,
                         TransportPass.PassNumber,
                         TransportRoute_alias1.RouteName AS RouteId_TransportRoute,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         TransportPass.BoardingStop,
                         TransportPass.ValidUntil,
                         TransportPass.PassStatus
                    FROM [app].[TransportPass] TransportPass
                    LEFT JOIN [app].[TransportRoute] TransportRoute_alias1 
                        ON TransportPass.RouteId = TransportRoute_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON TransportPass.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT TransportPass.ID)
                     FROM [app].[TransportPass] TransportPass
                     LEFT JOIN [app].[TransportRoute] TransportRoute_alias1 
                        ON TransportPass.RouteId = TransportRoute_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON TransportPass.StudentId = StudentProfile_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 42
        public static string BaseQuery_TransportPassListProfile => 
                  @"SELECT
                         DISTINCT TransportPass.ID,
                         TransportPass.PassNumber,
                         TransportPass.RouteId,
                         TransportRoute_alias1.RouteName AS RouteId_TransportRoute,
                         TransportPass.StudentId,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         TransportPass.BoardingStop,
                         TransportPass.ValidUntil,
                         TransportPass.PassStatus
                    FROM [app].[TransportPass] TransportPass
                    LEFT JOIN [app].[TransportRoute] TransportRoute_alias1 
                            ON TransportPass.RouteId = TransportRoute_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON TransportPass.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery_TransportPassListProfile => 
                  @"SELECT COUNT(DISTINCT TransportPass.ID)
                    FROM [app].[TransportPass] TransportPass
                    LEFT JOIN [app].[TransportRoute] TransportRoute_alias1 
                            ON TransportPass.RouteId = TransportRoute_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON TransportPass.StudentId = StudentProfile_alias2.ID
                    ";
        #endregion

    }
}
