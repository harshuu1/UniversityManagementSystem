namespace Application.Modules.HostelRoomAllocation.Queries
{
    public static class HostelRoomAllocationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].HostelRoomAllocation 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].HostelRoomAllocation";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[HostelRoomAllocation]
                      (
                          CreatedBy,
                         CreatedDate,
                         AllocationCode,
                         PlantId,
                         HostelBuildingId,
                         RoomNumber,
                         BedNumber,
                         StudentId,
                         AnnualHostelFee,
                         MoveInDate,
                         AllocationStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @AllocationCode,
                         @PlantId,
                         @HostelBuildingId,
                         @RoomNumber,
                         @BedNumber,
                         @StudentId,
                         @AnnualHostelFee,
                         @MoveInDate,
                         @AllocationStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].HostelRoomAllocation 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  AllocationCode = @AllocationCode,
                  PlantId = @PlantId,
                  HostelBuildingId = @HostelBuildingId,
                  RoomNumber = @RoomNumber,
                  BedNumber = @BedNumber,
                  StudentId = @StudentId,
                  AnnualHostelFee = @AnnualHostelFee,
                  MoveInDate = @MoveInDate,
                  AllocationStatus = @AllocationStatus 
               WHERE ID = @ID";

        #endregion

        #region HostelRoomAllocationForm POST & PUT
        public static string CreateHostelRoomAllocationForm => 
                    @"INSERT INTO [app].[HostelRoomAllocation]
                      (
                          AllocationCode,
                        PlantId,
                        HostelBuildingId,
                        RoomNumber,
                        BedNumber,
                        StudentId,
                        AnnualHostelFee,
                        MoveInDate,
                        AllocationStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @AllocationCode,
                        @PlantId,
                        @HostelBuildingId,
                        @RoomNumber,
                        @BedNumber,
                        @StudentId,
                        @AnnualHostelFee,
                        @MoveInDate,
                        @AllocationStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateHostelRoomAllocationForm => 
                      @"UPDATE [app].HostelRoomAllocation 
                        SET 
                           AllocationCode = @AllocationCode,
                           PlantId = @PlantId,
                           HostelBuildingId = @HostelBuildingId,
                           RoomNumber = @RoomNumber,
                           BedNumber = @BedNumber,
                           StudentId = @StudentId,
                           AnnualHostelFee = @AnnualHostelFee,
                           MoveInDate = @MoveInDate,
                           AllocationStatus = @AllocationStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[HostelRoomAllocation]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT HostelRoomAllocation.*,
                         HostelRoomAllocation.AllocationCode,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         HostelBuilding_alias2.HostelName AS HostelBuildingId_HostelBuilding,
                         HostelRoomAllocation.RoomNumber,
                         HostelRoomAllocation.BedNumber,
                         StudentProfile_alias3.FullName AS StudentId_StudentProfile,
                         HostelRoomAllocation.AnnualHostelFee,
                         HostelRoomAllocation.MoveInDate,
                         HostelRoomAllocation.AllocationStatus
                    FROM [app].[HostelRoomAllocation] HostelRoomAllocation
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON HostelRoomAllocation.PlantId = Campus_alias1.ID
LEFT JOIN [app].[HostelBuilding] HostelBuilding_alias2 
                        ON HostelRoomAllocation.HostelBuildingId = HostelBuilding_alias2.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias3 
                        ON HostelRoomAllocation.StudentId = StudentProfile_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT HostelRoomAllocation.ID)
                     FROM [app].[HostelRoomAllocation] HostelRoomAllocation
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON HostelRoomAllocation.PlantId = Campus_alias1.ID
LEFT JOIN [app].[HostelBuilding] HostelBuilding_alias2 
                        ON HostelRoomAllocation.HostelBuildingId = HostelBuilding_alias2.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias3 
                        ON HostelRoomAllocation.StudentId = StudentProfile_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 40
        public static string BaseQuery_HostelRoomAllocationListProfile => 
                  @"SELECT
                         DISTINCT HostelRoomAllocation.ID,
                         HostelRoomAllocation.AllocationCode,
                         HostelRoomAllocation.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         HostelRoomAllocation.HostelBuildingId,
                         HostelBuilding_alias2.HostelName AS HostelBuildingId_HostelBuilding,
                         HostelRoomAllocation.RoomNumber,
                         HostelRoomAllocation.BedNumber,
                         HostelRoomAllocation.StudentId,
                         StudentProfile_alias3.FullName AS StudentId_StudentProfile,
                         HostelRoomAllocation.AnnualHostelFee,
                         HostelRoomAllocation.MoveInDate,
                         HostelRoomAllocation.AllocationStatus
                    FROM [app].[HostelRoomAllocation] HostelRoomAllocation
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON HostelRoomAllocation.PlantId = Campus_alias1.ID
LEFT JOIN [app].[HostelBuilding] HostelBuilding_alias2 
                            ON HostelRoomAllocation.HostelBuildingId = HostelBuilding_alias2.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias3 
                            ON HostelRoomAllocation.StudentId = StudentProfile_alias3.ID
                    ";
        public static string CountQuery_HostelRoomAllocationListProfile => 
                  @"SELECT COUNT(DISTINCT HostelRoomAllocation.ID)
                    FROM [app].[HostelRoomAllocation] HostelRoomAllocation
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON HostelRoomAllocation.PlantId = Campus_alias1.ID
LEFT JOIN [app].[HostelBuilding] HostelBuilding_alias2 
                            ON HostelRoomAllocation.HostelBuildingId = HostelBuilding_alias2.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias3 
                            ON HostelRoomAllocation.StudentId = StudentProfile_alias3.ID
                    ";
        #endregion

        public static string HostelBuildingbyCampus => 
         @"SELECT *
            FROM [app].HostelBuilding
            WHERE PlantId = @PlantId";
    }
}
