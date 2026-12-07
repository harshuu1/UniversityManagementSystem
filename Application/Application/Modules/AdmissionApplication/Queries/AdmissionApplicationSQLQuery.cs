namespace Application.Modules.AdmissionApplication.Queries
{
    public static class AdmissionApplicationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].AdmissionApplication 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].AdmissionApplication";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[AdmissionApplication]
                      (
                          CreatedBy,
                         CreatedDate,
                         ApplicationNumber,
                         PlantId,
                         AdmissionSessionId,
                         ProgramId,
                         ApplicantName,
                         ApplicantEmail,
                         PhoneNumber,
                         AdmissionCategory,
                         QualifyingPercent,
                         EntranceScore,
                         CompositeMeritScore,
                         MeritRank,
                         ApplicantSignature,
                         ApplicationFeePaid,
                         DocumentsVerified,
                         SeatAllocated,
                         WorkflowStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @ApplicationNumber,
                         @PlantId,
                         @AdmissionSessionId,
                         @ProgramId,
                         @ApplicantName,
                         @ApplicantEmail,
                         @PhoneNumber,
                         @AdmissionCategory,
                         @QualifyingPercent,
                         @EntranceScore,
                         @CompositeMeritScore,
                         @MeritRank,
                         @ApplicantSignature,
                         @ApplicationFeePaid,
                         @DocumentsVerified,
                         @SeatAllocated,
                         @WorkflowStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].AdmissionApplication 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ApplicationNumber = @ApplicationNumber,
                  PlantId = @PlantId,
                  AdmissionSessionId = @AdmissionSessionId,
                  ProgramId = @ProgramId,
                  ApplicantName = @ApplicantName,
                  ApplicantEmail = @ApplicantEmail,
                  PhoneNumber = @PhoneNumber,
                  AdmissionCategory = @AdmissionCategory,
                  QualifyingPercent = @QualifyingPercent,
                  EntranceScore = @EntranceScore,
                  CompositeMeritScore = @CompositeMeritScore,
                  MeritRank = @MeritRank,
                  ApplicantSignature = @ApplicantSignature,
                  ApplicationFeePaid = @ApplicationFeePaid,
                  DocumentsVerified = @DocumentsVerified,
                  SeatAllocated = @SeatAllocated,
                  WorkflowStatus = @WorkflowStatus 
               WHERE ID = @ID";

        #endregion

        #region AdmissionApplicationForm POST & PUT
        public static string CreateAdmissionApplicationForm => 
                    @"INSERT INTO [app].[AdmissionApplication]
                      (
                          ApplicationNumber,
                        PlantId,
                        AdmissionSessionId,
                        ProgramId,
                        ApplicantName,
                        ApplicantEmail,
                        PhoneNumber,
                        AdmissionCategory,
                        QualifyingPercent,
                        EntranceScore,
                        CompositeMeritScore,
                        MeritRank,
                        ApplicantSignature,
                        ApplicationFeePaid,
                        DocumentsVerified,
                        SeatAllocated,
                        WorkflowStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @ApplicationNumber,
                        @PlantId,
                        @AdmissionSessionId,
                        @ProgramId,
                        @ApplicantName,
                        @ApplicantEmail,
                        @PhoneNumber,
                        @AdmissionCategory,
                        @QualifyingPercent,
                        @EntranceScore,
                        @CompositeMeritScore,
                        @MeritRank,
                        @ApplicantSignature,
                        @ApplicationFeePaid,
                        @DocumentsVerified,
                        @SeatAllocated,
                        @WorkflowStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateAdmissionApplicationForm => 
                      @"UPDATE [app].AdmissionApplication 
                        SET 
                           ApplicationNumber = @ApplicationNumber,
                           PlantId = @PlantId,
                           AdmissionSessionId = @AdmissionSessionId,
                           ProgramId = @ProgramId,
                           ApplicantName = @ApplicantName,
                           ApplicantEmail = @ApplicantEmail,
                           PhoneNumber = @PhoneNumber,
                           AdmissionCategory = @AdmissionCategory,
                           QualifyingPercent = @QualifyingPercent,
                           EntranceScore = @EntranceScore,
                           CompositeMeritScore = @CompositeMeritScore,
                           MeritRank = @MeritRank,
                           ApplicantSignature = @ApplicantSignature,
                           ApplicationFeePaid = @ApplicationFeePaid,
                           DocumentsVerified = @DocumentsVerified,
                           SeatAllocated = @SeatAllocated,
                           WorkflowStatus = @WorkflowStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[AdmissionApplication]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT AdmissionApplication.*,
                         AdmissionApplication.ApplicationNumber,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         AdmissionSession_alias2.Title AS AdmissionSessionId_AdmissionSession,
                         AcademicProgram_alias3.ProgramName AS ProgramId_AcademicProgram,
                         AdmissionApplication.ApplicantName,
                         AdmissionApplication.ApplicantEmail,
                         AdmissionApplication.PhoneNumber,
                         AdmissionApplication.AdmissionCategory,
                         AdmissionApplication.QualifyingPercent,
                         AdmissionApplication.EntranceScore,
                         AdmissionApplication.CompositeMeritScore,
                         AdmissionApplication.MeritRank,
                         AdmissionApplication.ApplicationFeePaid,
                         AdmissionApplication.DocumentsVerified,
                         AdmissionApplication.SeatAllocated,
                         AdmissionApplication.WorkflowStatus
                    FROM [app].[AdmissionApplication] AdmissionApplication
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON AdmissionApplication.PlantId = Campus_alias1.ID
LEFT JOIN [app].[AdmissionSession] AdmissionSession_alias2 
                        ON AdmissionApplication.AdmissionSessionId = AdmissionSession_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                        ON AdmissionApplication.ProgramId = AcademicProgram_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT AdmissionApplication.ID)
                     FROM [app].[AdmissionApplication] AdmissionApplication
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON AdmissionApplication.PlantId = Campus_alias1.ID
LEFT JOIN [app].[AdmissionSession] AdmissionSession_alias2 
                        ON AdmissionApplication.AdmissionSessionId = AdmissionSession_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                        ON AdmissionApplication.ProgramId = AcademicProgram_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 17
        public static string BaseQuery_AdmissionApplicationListProfile => 
                  @"SELECT
                         DISTINCT AdmissionApplication.ID,
                         AdmissionApplication.ApplicationNumber,
                         AdmissionApplication.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         AdmissionApplication.AdmissionSessionId,
                         AdmissionSession_alias2.Title AS AdmissionSessionId_AdmissionSession,
                         AdmissionApplication.ProgramId,
                         AcademicProgram_alias3.ProgramName AS ProgramId_AcademicProgram,
                         AdmissionApplication.ApplicantName,
                         AdmissionApplication.ApplicantEmail,
                         AdmissionApplication.PhoneNumber,
                         AdmissionApplication.AdmissionCategory,
                         AdmissionApplication.QualifyingPercent,
                         AdmissionApplication.EntranceScore,
                         AdmissionApplication.CompositeMeritScore,
                         AdmissionApplication.MeritRank,
                         AdmissionApplication.ApplicationFeePaid,
                         AdmissionApplication.DocumentsVerified,
                         AdmissionApplication.SeatAllocated,
                         AdmissionApplication.WorkflowStatus
                    FROM [app].[AdmissionApplication] AdmissionApplication
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON AdmissionApplication.PlantId = Campus_alias1.ID
LEFT JOIN [app].[AdmissionSession] AdmissionSession_alias2 
                            ON AdmissionApplication.AdmissionSessionId = AdmissionSession_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                            ON AdmissionApplication.ProgramId = AcademicProgram_alias3.ID
                    ";
        public static string CountQuery_AdmissionApplicationListProfile => 
                  @"SELECT COUNT(DISTINCT AdmissionApplication.ID)
                    FROM [app].[AdmissionApplication] AdmissionApplication
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON AdmissionApplication.PlantId = Campus_alias1.ID
LEFT JOIN [app].[AdmissionSession] AdmissionSession_alias2 
                            ON AdmissionApplication.AdmissionSessionId = AdmissionSession_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                            ON AdmissionApplication.ProgramId = AcademicProgram_alias3.ID
                    ";
        #endregion

        public static string AdmissionSessionbyCampus => 
         @"SELECT *
            FROM [app].AdmissionSession
            WHERE PlantId = @PlantId";
    }
}
