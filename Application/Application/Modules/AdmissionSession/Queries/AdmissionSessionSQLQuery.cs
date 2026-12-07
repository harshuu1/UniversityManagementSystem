namespace Application.Modules.AdmissionSession.Queries
{
    public static class AdmissionSessionSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].AdmissionSession 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].AdmissionSession";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[AdmissionSession]
                      (
                          CreatedBy,
                         CreatedDate,
                         SessionCode,
                         Title,
                         AcademicSessionId,
                         PlantId,
                         ProgramId,
                         ApprovedIntakeSeats,
                         MinEligibilityPercent,
                         ApplicationStartDate,
                         ApplicationEndDate,
                         ApplicationFee,
                         SessionStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @SessionCode,
                         @Title,
                         @AcademicSessionId,
                         @PlantId,
                         @ProgramId,
                         @ApprovedIntakeSeats,
                         @MinEligibilityPercent,
                         @ApplicationStartDate,
                         @ApplicationEndDate,
                         @ApplicationFee,
                         @SessionStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].AdmissionSession 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  SessionCode = @SessionCode,
                  Title = @Title,
                  AcademicSessionId = @AcademicSessionId,
                  PlantId = @PlantId,
                  ProgramId = @ProgramId,
                  ApprovedIntakeSeats = @ApprovedIntakeSeats,
                  MinEligibilityPercent = @MinEligibilityPercent,
                  ApplicationStartDate = @ApplicationStartDate,
                  ApplicationEndDate = @ApplicationEndDate,
                  ApplicationFee = @ApplicationFee,
                  SessionStatus = @SessionStatus 
               WHERE ID = @ID";

        #endregion

        #region AdmissionSessionForm POST & PUT
        public static string CreateAdmissionSessionForm => 
                    @"INSERT INTO [app].[AdmissionSession]
                      (
                          SessionCode,
                        Title,
                        AcademicSessionId,
                        PlantId,
                        ProgramId,
                        ApprovedIntakeSeats,
                        MinEligibilityPercent,
                        ApplicationStartDate,
                        ApplicationEndDate,
                        ApplicationFee,
                        SessionStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @SessionCode,
                        @Title,
                        @AcademicSessionId,
                        @PlantId,
                        @ProgramId,
                        @ApprovedIntakeSeats,
                        @MinEligibilityPercent,
                        @ApplicationStartDate,
                        @ApplicationEndDate,
                        @ApplicationFee,
                        @SessionStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateAdmissionSessionForm => 
                      @"UPDATE [app].AdmissionSession 
                        SET 
                           SessionCode = @SessionCode,
                           Title = @Title,
                           AcademicSessionId = @AcademicSessionId,
                           PlantId = @PlantId,
                           ProgramId = @ProgramId,
                           ApprovedIntakeSeats = @ApprovedIntakeSeats,
                           MinEligibilityPercent = @MinEligibilityPercent,
                           ApplicationStartDate = @ApplicationStartDate,
                           ApplicationEndDate = @ApplicationEndDate,
                           ApplicationFee = @ApplicationFee,
                           SessionStatus = @SessionStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[AdmissionSession]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT AdmissionSession.*,
                         AdmissionSession.SessionCode,
                         AdmissionSession.Title,
                         AcademicSession_alias1.SessionName AS AcademicSessionId_AcademicSession,
                         Campus_alias2.CampusName AS PlantId_Campus,
                         AcademicProgram_alias3.ProgramName AS ProgramId_AcademicProgram,
                         AdmissionSession.ApprovedIntakeSeats,
                         AdmissionSession.MinEligibilityPercent,
                         AdmissionSession.ApplicationStartDate,
                         AdmissionSession.ApplicationEndDate,
                         AdmissionSession.ApplicationFee,
                         AdmissionSession.SessionStatus
                    FROM [app].[AdmissionSession] AdmissionSession
                    LEFT JOIN [app].[AcademicSession] AcademicSession_alias1 
                        ON AdmissionSession.AcademicSessionId = AcademicSession_alias1.ID
LEFT JOIN [app].[Campus] Campus_alias2 
                        ON AdmissionSession.PlantId = Campus_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                        ON AdmissionSession.ProgramId = AcademicProgram_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT AdmissionSession.ID)
                     FROM [app].[AdmissionSession] AdmissionSession
                     LEFT JOIN [app].[AcademicSession] AcademicSession_alias1 
                        ON AdmissionSession.AcademicSessionId = AcademicSession_alias1.ID
LEFT JOIN [app].[Campus] Campus_alias2 
                        ON AdmissionSession.PlantId = Campus_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                        ON AdmissionSession.ProgramId = AcademicProgram_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 16
        public static string BaseQuery_AdmissionSessionListProfile => 
                  @"SELECT
                         DISTINCT AdmissionSession.ID,
                         AdmissionSession.SessionCode,
                         AdmissionSession.Title,
                         AdmissionSession.AcademicSessionId,
                         AcademicSession_alias1.SessionName AS AcademicSessionId_AcademicSession,
                         AdmissionSession.PlantId,
                         Campus_alias2.CampusName AS PlantId_Campus,
                         AdmissionSession.ProgramId,
                         AcademicProgram_alias3.ProgramName AS ProgramId_AcademicProgram,
                         AdmissionSession.ApprovedIntakeSeats,
                         AdmissionSession.MinEligibilityPercent,
                         AdmissionSession.ApplicationStartDate,
                         AdmissionSession.ApplicationEndDate,
                         AdmissionSession.ApplicationFee,
                         AdmissionSession.SessionStatus
                    FROM [app].[AdmissionSession] AdmissionSession
                    LEFT JOIN [app].[AcademicSession] AcademicSession_alias1 
                            ON AdmissionSession.AcademicSessionId = AcademicSession_alias1.ID
LEFT JOIN [app].[Campus] Campus_alias2 
                            ON AdmissionSession.PlantId = Campus_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                            ON AdmissionSession.ProgramId = AcademicProgram_alias3.ID
                    ";
        public static string CountQuery_AdmissionSessionListProfile => 
                  @"SELECT COUNT(DISTINCT AdmissionSession.ID)
                    FROM [app].[AdmissionSession] AdmissionSession
                    LEFT JOIN [app].[AcademicSession] AcademicSession_alias1 
                            ON AdmissionSession.AcademicSessionId = AcademicSession_alias1.ID
LEFT JOIN [app].[Campus] Campus_alias2 
                            ON AdmissionSession.PlantId = Campus_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                            ON AdmissionSession.ProgramId = AcademicProgram_alias3.ID
                    ";
        #endregion

    }
}
