namespace Application.Modules.ClassTimetable.Queries
{
    public static class ClassTimetableSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ClassTimetable 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ClassTimetable";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ClassTimetable]
                      (
                          CreatedBy,
                         CreatedDate,
                         SlotCode,
                         PlantId,
                         AcademicSessionId,
                         ProgramId,
                         SemesterNumber,
                         SubjectId,
                         FacultyId,
                         RoomVenueId,
                         DayOfWeek,
                         StartTime,
                         SessionDuration,
                         IsPublished
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @SlotCode,
                         @PlantId,
                         @AcademicSessionId,
                         @ProgramId,
                         @SemesterNumber,
                         @SubjectId,
                         @FacultyId,
                         @RoomVenueId,
                         @DayOfWeek,
                         @StartTime,
                         @SessionDuration,
                         @IsPublished
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ClassTimetable 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  SlotCode = @SlotCode,
                  PlantId = @PlantId,
                  AcademicSessionId = @AcademicSessionId,
                  ProgramId = @ProgramId,
                  SemesterNumber = @SemesterNumber,
                  SubjectId = @SubjectId,
                  FacultyId = @FacultyId,
                  RoomVenueId = @RoomVenueId,
                  DayOfWeek = @DayOfWeek,
                  StartTime = @StartTime,
                  SessionDuration = @SessionDuration,
                  IsPublished = @IsPublished 
               WHERE ID = @ID";

        #endregion

        #region ClassTimetableForm POST & PUT
        public static string CreateClassTimetableForm => 
                    @"INSERT INTO [app].[ClassTimetable]
                      (
                          SlotCode,
                        PlantId,
                        AcademicSessionId,
                        ProgramId,
                        SemesterNumber,
                        SubjectId,
                        FacultyId,
                        RoomVenueId,
                        DayOfWeek,
                        StartTime,
                        SessionDuration,
                        IsPublished,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @SlotCode,
                        @PlantId,
                        @AcademicSessionId,
                        @ProgramId,
                        @SemesterNumber,
                        @SubjectId,
                        @FacultyId,
                        @RoomVenueId,
                        @DayOfWeek,
                        @StartTime,
                        @SessionDuration,
                        @IsPublished,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateClassTimetableForm => 
                      @"UPDATE [app].ClassTimetable 
                        SET 
                           SlotCode = @SlotCode,
                           PlantId = @PlantId,
                           AcademicSessionId = @AcademicSessionId,
                           ProgramId = @ProgramId,
                           SemesterNumber = @SemesterNumber,
                           SubjectId = @SubjectId,
                           FacultyId = @FacultyId,
                           RoomVenueId = @RoomVenueId,
                           DayOfWeek = @DayOfWeek,
                           StartTime = @StartTime,
                           SessionDuration = @SessionDuration,
                           IsPublished = @IsPublished,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ClassTimetable]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ClassTimetable.*,
                         ClassTimetable.SlotCode,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         AcademicSession_alias2.SessionName AS AcademicSessionId_AcademicSession,
                         AcademicProgram_alias3.ProgramName AS ProgramId_AcademicProgram,
                         ClassTimetable.SemesterNumber,
                         AcademicSubject_alias4.SubjectName AS SubjectId_AcademicSubject,
                         FacultyMember_alias5.FullName AS FacultyId_FacultyMember,
                         RoomVenue_alias6.RoomName AS RoomVenueId_RoomVenue,
                         ClassTimetable.DayOfWeek,
                         ClassTimetable.StartTime,
                         ClassTimetable.SessionDuration,
                         ClassTimetable.IsPublished
                    FROM [app].[ClassTimetable] ClassTimetable
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON ClassTimetable.PlantId = Campus_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                        ON ClassTimetable.AcademicSessionId = AcademicSession_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                        ON ClassTimetable.ProgramId = AcademicProgram_alias3.ID
LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias4 
                        ON ClassTimetable.SubjectId = AcademicSubject_alias4.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias5 
                        ON ClassTimetable.FacultyId = FacultyMember_alias5.ID
LEFT JOIN [app].[RoomVenue] RoomVenue_alias6 
                        ON ClassTimetable.RoomVenueId = RoomVenue_alias6.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ClassTimetable.ID)
                     FROM [app].[ClassTimetable] ClassTimetable
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON ClassTimetable.PlantId = Campus_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                        ON ClassTimetable.AcademicSessionId = AcademicSession_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                        ON ClassTimetable.ProgramId = AcademicProgram_alias3.ID
LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias4 
                        ON ClassTimetable.SubjectId = AcademicSubject_alias4.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias5 
                        ON ClassTimetable.FacultyId = FacultyMember_alias5.ID
LEFT JOIN [app].[RoomVenue] RoomVenue_alias6 
                        ON ClassTimetable.RoomVenueId = RoomVenue_alias6.ID
                     ";
        #endregion

        #region LIST PROFILE 24
        public static string BaseQuery_ClassTimetableListProfile => 
                  @"SELECT
                         DISTINCT ClassTimetable.ID,
                         ClassTimetable.SlotCode,
                         ClassTimetable.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         ClassTimetable.AcademicSessionId,
                         AcademicSession_alias2.SessionName AS AcademicSessionId_AcademicSession,
                         ClassTimetable.ProgramId,
                         AcademicProgram_alias3.ProgramName AS ProgramId_AcademicProgram,
                         ClassTimetable.SemesterNumber,
                         ClassTimetable.SubjectId,
                         AcademicSubject_alias4.SubjectName AS SubjectId_AcademicSubject,
                         ClassTimetable.FacultyId,
                         FacultyMember_alias5.FullName AS FacultyId_FacultyMember,
                         ClassTimetable.RoomVenueId,
                         RoomVenue_alias6.RoomName AS RoomVenueId_RoomVenue,
                         ClassTimetable.DayOfWeek,
                         ClassTimetable.StartTime,
                         ClassTimetable.SessionDuration,
                         ClassTimetable.IsPublished
                    FROM [app].[ClassTimetable] ClassTimetable
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON ClassTimetable.PlantId = Campus_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                            ON ClassTimetable.AcademicSessionId = AcademicSession_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                            ON ClassTimetable.ProgramId = AcademicProgram_alias3.ID
LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias4 
                            ON ClassTimetable.SubjectId = AcademicSubject_alias4.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias5 
                            ON ClassTimetable.FacultyId = FacultyMember_alias5.ID
LEFT JOIN [app].[RoomVenue] RoomVenue_alias6 
                            ON ClassTimetable.RoomVenueId = RoomVenue_alias6.ID
                    ";
        public static string CountQuery_ClassTimetableListProfile => 
                  @"SELECT COUNT(DISTINCT ClassTimetable.ID)
                    FROM [app].[ClassTimetable] ClassTimetable
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON ClassTimetable.PlantId = Campus_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                            ON ClassTimetable.AcademicSessionId = AcademicSession_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                            ON ClassTimetable.ProgramId = AcademicProgram_alias3.ID
LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias4 
                            ON ClassTimetable.SubjectId = AcademicSubject_alias4.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias5 
                            ON ClassTimetable.FacultyId = FacultyMember_alias5.ID
LEFT JOIN [app].[RoomVenue] RoomVenue_alias6 
                            ON ClassTimetable.RoomVenueId = RoomVenue_alias6.ID
                    ";
        #endregion

        public static string RoomVenuebyCampus => 
         @"SELECT *
            FROM [app].RoomVenue
            WHERE PlantId = @PlantId";
    }
}
