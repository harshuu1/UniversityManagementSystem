namespace Application.Modules.AcademicCouncilMeeting.Queries
{
    public static class AcademicCouncilMeetingSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].AcademicCouncilMeeting 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].AcademicCouncilMeeting";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[AcademicCouncilMeeting]
                      (
                          CreatedBy,
                         CreatedDate,
                         MeetingCode,
                         UniversityId,
                         BodyType,
                         MeetingDate,
                         AgendaSummary,
                         ResolutionsPassed,
                         MeetingStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @MeetingCode,
                         @UniversityId,
                         @BodyType,
                         @MeetingDate,
                         @AgendaSummary,
                         @ResolutionsPassed,
                         @MeetingStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].AcademicCouncilMeeting 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  MeetingCode = @MeetingCode,
                  UniversityId = @UniversityId,
                  BodyType = @BodyType,
                  MeetingDate = @MeetingDate,
                  AgendaSummary = @AgendaSummary,
                  ResolutionsPassed = @ResolutionsPassed,
                  MeetingStatus = @MeetingStatus 
               WHERE ID = @ID";

        #endregion

        #region AcademicCouncilMeetingForm POST & PUT
        public static string CreateAcademicCouncilMeetingForm => 
                    @"INSERT INTO [app].[AcademicCouncilMeeting]
                      (
                          MeetingCode,
                        UniversityId,
                        BodyType,
                        MeetingDate,
                        AgendaSummary,
                        ResolutionsPassed,
                        MeetingStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @MeetingCode,
                        @UniversityId,
                        @BodyType,
                        @MeetingDate,
                        @AgendaSummary,
                        @ResolutionsPassed,
                        @MeetingStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateAcademicCouncilMeetingForm => 
                      @"UPDATE [app].AcademicCouncilMeeting 
                        SET 
                           MeetingCode = @MeetingCode,
                           UniversityId = @UniversityId,
                           BodyType = @BodyType,
                           MeetingDate = @MeetingDate,
                           AgendaSummary = @AgendaSummary,
                           ResolutionsPassed = @ResolutionsPassed,
                           MeetingStatus = @MeetingStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[AcademicCouncilMeeting]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT AcademicCouncilMeeting.*,
                         AcademicCouncilMeeting.MeetingCode,
                         University_alias1.UniversityName AS UniversityId_University,
                         AcademicCouncilMeeting.BodyType,
                         AcademicCouncilMeeting.MeetingDate,
                         AcademicCouncilMeeting.MeetingStatus
                    FROM [app].[AcademicCouncilMeeting] AcademicCouncilMeeting
                    LEFT JOIN [app].[University] University_alias1 
                        ON AcademicCouncilMeeting.UniversityId = University_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT AcademicCouncilMeeting.ID)
                     FROM [app].[AcademicCouncilMeeting] AcademicCouncilMeeting
                     LEFT JOIN [app].[University] University_alias1 
                        ON AcademicCouncilMeeting.UniversityId = University_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 56
        public static string BaseQuery_AcademicCouncilMeetingListProfile => 
                  @"SELECT
                         DISTINCT AcademicCouncilMeeting.ID,
                         AcademicCouncilMeeting.MeetingCode,
                         AcademicCouncilMeeting.UniversityId,
                         University_alias1.UniversityName AS UniversityId_University,
                         AcademicCouncilMeeting.BodyType,
                         AcademicCouncilMeeting.MeetingDate,
                         AcademicCouncilMeeting.MeetingStatus
                    FROM [app].[AcademicCouncilMeeting] AcademicCouncilMeeting
                    LEFT JOIN [app].[University] University_alias1 
                            ON AcademicCouncilMeeting.UniversityId = University_alias1.ID
                    ";
        public static string CountQuery_AcademicCouncilMeetingListProfile => 
                  @"SELECT COUNT(DISTINCT AcademicCouncilMeeting.ID)
                    FROM [app].[AcademicCouncilMeeting] AcademicCouncilMeeting
                    LEFT JOIN [app].[University] University_alias1 
                            ON AcademicCouncilMeeting.UniversityId = University_alias1.ID
                    ";
        #endregion

    }
}
