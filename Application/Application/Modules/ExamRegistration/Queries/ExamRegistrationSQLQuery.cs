namespace Application.Modules.ExamRegistration.Queries
{
    public static class ExamRegistrationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ExamRegistration 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ExamRegistration";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ExamRegistration]
                      (
                          CreatedBy,
                         CreatedDate,
                         HallTicketNo,
                         PlantId,
                         ExamSessionId,
                         StudentId,
                         ExamCenterId,
                         SeatNumber,
                         IsAttendanceEligible,
                         IsFeeCleared,
                         HallTicketBarcode,
                         RegistrationStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @HallTicketNo,
                         @PlantId,
                         @ExamSessionId,
                         @StudentId,
                         @ExamCenterId,
                         @SeatNumber,
                         @IsAttendanceEligible,
                         @IsFeeCleared,
                         @HallTicketBarcode,
                         @RegistrationStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ExamRegistration 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  HallTicketNo = @HallTicketNo,
                  PlantId = @PlantId,
                  ExamSessionId = @ExamSessionId,
                  StudentId = @StudentId,
                  ExamCenterId = @ExamCenterId,
                  SeatNumber = @SeatNumber,
                  IsAttendanceEligible = @IsAttendanceEligible,
                  IsFeeCleared = @IsFeeCleared,
                  HallTicketBarcode = @HallTicketBarcode,
                  RegistrationStatus = @RegistrationStatus 
               WHERE ID = @ID";

        #endregion

        #region ExamRegistrationForm POST & PUT
        public static string CreateExamRegistrationForm => 
                    @"INSERT INTO [app].[ExamRegistration]
                      (
                          HallTicketNo,
                        PlantId,
                        ExamSessionId,
                        StudentId,
                        ExamCenterId,
                        SeatNumber,
                        IsAttendanceEligible,
                        IsFeeCleared,
                        HallTicketBarcode,
                        RegistrationStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @HallTicketNo,
                        @PlantId,
                        @ExamSessionId,
                        @StudentId,
                        @ExamCenterId,
                        @SeatNumber,
                        @IsAttendanceEligible,
                        @IsFeeCleared,
                        @HallTicketBarcode,
                        @RegistrationStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateExamRegistrationForm => 
                      @"UPDATE [app].ExamRegistration 
                        SET 
                           HallTicketNo = @HallTicketNo,
                           PlantId = @PlantId,
                           ExamSessionId = @ExamSessionId,
                           StudentId = @StudentId,
                           ExamCenterId = @ExamCenterId,
                           SeatNumber = @SeatNumber,
                           IsAttendanceEligible = @IsAttendanceEligible,
                           IsFeeCleared = @IsFeeCleared,
                           HallTicketBarcode = @HallTicketBarcode,
                           RegistrationStatus = @RegistrationStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ExamRegistration]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ExamRegistration.*,
                         ExamRegistration.HallTicketNo,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         ExamSession_alias2.ExamTitle AS ExamSessionId_ExamSession,
                         StudentProfile_alias3.FullName AS StudentId_StudentProfile,
                         RoomVenue_alias4.RoomName AS ExamCenterId_RoomVenue,
                         ExamRegistration.SeatNumber,
                         ExamRegistration.IsAttendanceEligible,
                         ExamRegistration.IsFeeCleared,
                         ExamRegistration.RegistrationStatus
                    FROM [app].[ExamRegistration] ExamRegistration
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON ExamRegistration.PlantId = Campus_alias1.ID
LEFT JOIN [app].[ExamSession] ExamSession_alias2 
                        ON ExamRegistration.ExamSessionId = ExamSession_alias2.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias3 
                        ON ExamRegistration.StudentId = StudentProfile_alias3.ID
LEFT JOIN [app].[RoomVenue] RoomVenue_alias4 
                        ON ExamRegistration.ExamCenterId = RoomVenue_alias4.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ExamRegistration.ID)
                     FROM [app].[ExamRegistration] ExamRegistration
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON ExamRegistration.PlantId = Campus_alias1.ID
LEFT JOIN [app].[ExamSession] ExamSession_alias2 
                        ON ExamRegistration.ExamSessionId = ExamSession_alias2.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias3 
                        ON ExamRegistration.StudentId = StudentProfile_alias3.ID
LEFT JOIN [app].[RoomVenue] RoomVenue_alias4 
                        ON ExamRegistration.ExamCenterId = RoomVenue_alias4.ID
                     ";
        #endregion

        #region LIST PROFILE 27
        public static string BaseQuery_ExamRegistrationListProfile => 
                  @"SELECT
                         DISTINCT ExamRegistration.ID,
                         ExamRegistration.HallTicketNo,
                         ExamRegistration.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         ExamRegistration.ExamSessionId,
                         ExamSession_alias2.ExamTitle AS ExamSessionId_ExamSession,
                         ExamRegistration.StudentId,
                         StudentProfile_alias3.FullName AS StudentId_StudentProfile,
                         ExamRegistration.ExamCenterId,
                         RoomVenue_alias4.RoomName AS ExamCenterId_RoomVenue,
                         ExamRegistration.SeatNumber,
                         ExamRegistration.IsAttendanceEligible,
                         ExamRegistration.IsFeeCleared,
                         ExamRegistration.RegistrationStatus
                    FROM [app].[ExamRegistration] ExamRegistration
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON ExamRegistration.PlantId = Campus_alias1.ID
LEFT JOIN [app].[ExamSession] ExamSession_alias2 
                            ON ExamRegistration.ExamSessionId = ExamSession_alias2.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias3 
                            ON ExamRegistration.StudentId = StudentProfile_alias3.ID
LEFT JOIN [app].[RoomVenue] RoomVenue_alias4 
                            ON ExamRegistration.ExamCenterId = RoomVenue_alias4.ID
                    ";
        public static string CountQuery_ExamRegistrationListProfile => 
                  @"SELECT COUNT(DISTINCT ExamRegistration.ID)
                    FROM [app].[ExamRegistration] ExamRegistration
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON ExamRegistration.PlantId = Campus_alias1.ID
LEFT JOIN [app].[ExamSession] ExamSession_alias2 
                            ON ExamRegistration.ExamSessionId = ExamSession_alias2.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias3 
                            ON ExamRegistration.StudentId = StudentProfile_alias3.ID
LEFT JOIN [app].[RoomVenue] RoomVenue_alias4 
                            ON ExamRegistration.ExamCenterId = RoomVenue_alias4.ID
                    ";
        #endregion

        public static string RoomVenuebyCampus => 
         @"SELECT *
            FROM [app].RoomVenue
            WHERE PlantId = @PlantId";
    }
}
