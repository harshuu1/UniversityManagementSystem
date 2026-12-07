namespace Application.Modules.TransportRoute.Queries
{
    public static class TransportRouteSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].TransportRoute 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].TransportRoute";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[TransportRoute]
                      (
                          CreatedBy,
                         CreatedDate,
                         RouteCode,
                         RouteName,
                         VehicleRegNo,
                         DriverName,
                         SeatingCapacity,
                         SemesterPassFee
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @RouteCode,
                         @RouteName,
                         @VehicleRegNo,
                         @DriverName,
                         @SeatingCapacity,
                         @SemesterPassFee
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].TransportRoute 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  RouteCode = @RouteCode,
                  RouteName = @RouteName,
                  VehicleRegNo = @VehicleRegNo,
                  DriverName = @DriverName,
                  SeatingCapacity = @SeatingCapacity,
                  SemesterPassFee = @SemesterPassFee 
               WHERE ID = @ID";

        #endregion

        #region TransportRouteForm POST & PUT
        public static string CreateTransportRouteForm => 
                    @"INSERT INTO [app].[TransportRoute]
                      (
                          RouteCode,
                        RouteName,
                        VehicleRegNo,
                        DriverName,
                        SeatingCapacity,
                        SemesterPassFee,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @RouteCode,
                        @RouteName,
                        @VehicleRegNo,
                        @DriverName,
                        @SeatingCapacity,
                        @SemesterPassFee,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateTransportRouteForm => 
                      @"UPDATE [app].TransportRoute 
                        SET 
                           RouteCode = @RouteCode,
                           RouteName = @RouteName,
                           VehicleRegNo = @VehicleRegNo,
                           DriverName = @DriverName,
                           SeatingCapacity = @SeatingCapacity,
                           SemesterPassFee = @SemesterPassFee,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[TransportRoute]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT TransportRoute.*,
                         TransportRoute.RouteCode,
                         TransportRoute.RouteName,
                         TransportRoute.VehicleRegNo,
                         TransportRoute.DriverName,
                         TransportRoute.SeatingCapacity,
                         TransportRoute.SemesterPassFee
                    FROM [app].[TransportRoute] TransportRoute
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT TransportRoute.ID)
                     FROM [app].[TransportRoute] TransportRoute
                     
                     ";
        #endregion

        #region LIST PROFILE 41
        public static string BaseQuery_TransportRouteListProfile => 
                  @"SELECT
                         DISTINCT TransportRoute.ID,
                         TransportRoute.RouteCode,
                         TransportRoute.RouteName,
                         TransportRoute.VehicleRegNo,
                         TransportRoute.DriverName,
                         TransportRoute.SeatingCapacity,
                         TransportRoute.SemesterPassFee
                    FROM [app].[TransportRoute] TransportRoute
                    
                    ";
        public static string CountQuery_TransportRouteListProfile => 
                  @"SELECT COUNT(DISTINCT TransportRoute.ID)
                    FROM [app].[TransportRoute] TransportRoute
                    
                    ";
        #endregion

    }
}
