namespace Application.Modules.PlacementDrive.Queries
{
    public static class PlacementDriveSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT 
                       PlacementDrive.*, 
                       STRING_AGG(CAST(ms_EligiblePrograms.ID AS VARCHAR), ',') AS EligiblePrograms_AcademicProgramIds
                   FROM [app].PlacementDrive
                   
                   LEFT JOIN [app].PlacementDrive_EligiblePrograms msm_EligiblePrograms 
                        ON msm_EligiblePrograms.PlacementDriveID = PlacementDrive.ID

                   LEFT JOIN [app].AcademicProgram ms_EligiblePrograms
                        ON ms_EligiblePrograms.ID = msm_EligiblePrograms.AcademicProgramID
                   WHERE PlacementDrive.ID = @ID
                   GROUP BY PlacementDrive.ID, PlacementDrive.CreatedBy, PlacementDrive.ModifiedBy, PlacementDrive.CreatedDate, PlacementDrive.ModifiedDate, PlacementDrive.DriveCode, PlacementDrive.RecruiterId, PlacementDrive.AcademicSessionId, PlacementDrive.JobRoleTitle, PlacementDrive.PackageLpa, PlacementDrive.MinCgpaCutoff, PlacementDrive.DriveDate, PlacementDrive.DriveStatus, PlacementDrive.CgpaBandRangeMin, PlacementDrive.CgpaBandRangeMax, PlacementDrive.DriveCode, PlacementDrive.RecruiterId, PlacementDrive.AcademicSessionId, PlacementDrive.JobRoleTitle, PlacementDrive.PackageLpa, PlacementDrive.MinCgpaCutoff, PlacementDrive.CgpaBandRangeMin, PlacementDrive.CgpaBandRangeMax, PlacementDrive.DriveDate, PlacementDrive.DriveStatus";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].PlacementDrive";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[PlacementDrive]
                      (
                          CreatedBy,
                         CreatedDate,
                         DriveCode,
                         RecruiterId,
                         AcademicSessionId,
                         JobRoleTitle,
                         PackageLpa,
                         MinCgpaCutoff,
                         CgpaBandRangeMin,
                         CgpaBandRangeMax,
                         DriveDate,
                         DriveStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @DriveCode,
                         @RecruiterId,
                         @AcademicSessionId,
                         @JobRoleTitle,
                         @PackageLpa,
                         @MinCgpaCutoff,
                         @CgpaBandRangeMin,
                         @CgpaBandRangeMax,
                         @DriveDate,
                         @DriveStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].PlacementDrive 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  DriveCode = @DriveCode,
                  RecruiterId = @RecruiterId,
                  AcademicSessionId = @AcademicSessionId,
                  JobRoleTitle = @JobRoleTitle,
                  PackageLpa = @PackageLpa,
                  MinCgpaCutoff = @MinCgpaCutoff,
                  CgpaBandRangeMin = @CgpaBandRangeMin,
                  CgpaBandRangeMax = @CgpaBandRangeMax,
                  DriveDate = @DriveDate,
                  DriveStatus = @DriveStatus 
               WHERE ID = @ID";

        #endregion

        #region PlacementDriveForm POST & PUT
        public static string CreatePlacementDriveForm => 
                    @"INSERT INTO [app].[PlacementDrive]
                      (
                          DriveCode,
                        RecruiterId,
                        AcademicSessionId,
                        JobRoleTitle,
                        PackageLpa,
                        MinCgpaCutoff,
                        CgpaBandRangeMin,
                        CgpaBandRangeMax,
                        DriveDate,
                        DriveStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @DriveCode,
                        @RecruiterId,
                        @AcademicSessionId,
                        @JobRoleTitle,
                        @PackageLpa,
                        @MinCgpaCutoff,
                        @CgpaBandRangeMin,
                        @CgpaBandRangeMax,
                        @DriveDate,
                        @DriveStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdatePlacementDriveForm => 
                      @"UPDATE [app].PlacementDrive 
                        SET 
                           DriveCode = @DriveCode,
                           RecruiterId = @RecruiterId,
                           AcademicSessionId = @AcademicSessionId,
                           JobRoleTitle = @JobRoleTitle,
                           PackageLpa = @PackageLpa,
                           MinCgpaCutoff = @MinCgpaCutoff,
                           CgpaBandRangeMin = @CgpaBandRangeMin,
                           CgpaBandRangeMax = @CgpaBandRangeMax,
                           DriveDate = @DriveDate,
                           DriveStatus = @DriveStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[PlacementDrive]
               WHERE ID = @ID";

        #endregion

        #region Mapping Queries PlacementDrive_EligiblePrograms
        public static string InsertPlacementDrive_EligibleProgramsMappings => "INSERT INTO [app].[PlacementDrive_EligiblePrograms] (PlacementDriveID, [AcademicProgramID]) VALUES (@PlacementDriveID, @AcademicProgramID)";
        public static string DeletePlacementDrive_EligibleProgramsMappingsByPlacementDriveId => "DELETE FROM [app].[PlacementDrive_EligiblePrograms] WHERE PlacementDriveID = @PlacementDriveID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT PlacementDrive.*,
                         PlacementDrive.DriveCode,
                         RecruiterCompany_alias1.CompanyName AS RecruiterId_RecruiterCompany,
                         AcademicSession_alias2.SessionName AS AcademicSessionId_AcademicSession,
                         PlacementDrive.JobRoleTitle,
                         PlacementDrive.PackageLpa,
                         PlacementDrive.MinCgpaCutoff,
                         PlacementDrive.DriveDate,
                         PlacementDrive.DriveStatus
                    FROM [app].[PlacementDrive] PlacementDrive
                    LEFT JOIN [app].[RecruiterCompany] RecruiterCompany_alias1 
                        ON PlacementDrive.RecruiterId = RecruiterCompany_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                        ON PlacementDrive.AcademicSessionId = AcademicSession_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT PlacementDrive.ID)
                     FROM [app].[PlacementDrive] PlacementDrive
                     LEFT JOIN [app].[RecruiterCompany] RecruiterCompany_alias1 
                        ON PlacementDrive.RecruiterId = RecruiterCompany_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                        ON PlacementDrive.AcademicSessionId = AcademicSession_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 43
        public static string BaseQuery_PlacementDriveListProfile => 
                  @"SELECT
                         DISTINCT PlacementDrive.ID,
                         PlacementDrive.DriveCode,
                         PlacementDrive.RecruiterId,
                         RecruiterCompany_alias1.CompanyName AS RecruiterId_RecruiterCompany,
                         PlacementDrive.AcademicSessionId,
                         AcademicSession_alias2.SessionName AS AcademicSessionId_AcademicSession,
                         PlacementDrive.JobRoleTitle,
                         PlacementDrive.PackageLpa,
                         PlacementDrive.MinCgpaCutoff,
                         PlacementDrive.DriveDate,
                         PlacementDrive.DriveStatus
                    FROM [app].[PlacementDrive] PlacementDrive
                    LEFT JOIN [app].[RecruiterCompany] RecruiterCompany_alias1 
                            ON PlacementDrive.RecruiterId = RecruiterCompany_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                            ON PlacementDrive.AcademicSessionId = AcademicSession_alias2.ID
                    ";
        public static string CountQuery_PlacementDriveListProfile => 
                  @"SELECT COUNT(DISTINCT PlacementDrive.ID)
                    FROM [app].[PlacementDrive] PlacementDrive
                    LEFT JOIN [app].[RecruiterCompany] RecruiterCompany_alias1 
                            ON PlacementDrive.RecruiterId = RecruiterCompany_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                            ON PlacementDrive.AcademicSessionId = AcademicSession_alias2.ID
                    ";
        #endregion

    }
}
