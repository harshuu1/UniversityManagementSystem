namespace Application.Modules.AlumniProfile.Queries
{
    public static class AlumniProfileSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].AlumniProfile 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].AlumniProfile";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[AlumniProfile]
                      (
                          CreatedBy,
                         CreatedDate,
                         AlumniCode,
                         FullName,
                         ProgramId,
                         GraduationYear,
                         CurrentOrganization,
                         IsMentorAvailable,
                         DonationPledged
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @AlumniCode,
                         @FullName,
                         @ProgramId,
                         @GraduationYear,
                         @CurrentOrganization,
                         @IsMentorAvailable,
                         @DonationPledged
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].AlumniProfile 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  AlumniCode = @AlumniCode,
                  FullName = @FullName,
                  ProgramId = @ProgramId,
                  GraduationYear = @GraduationYear,
                  CurrentOrganization = @CurrentOrganization,
                  IsMentorAvailable = @IsMentorAvailable,
                  DonationPledged = @DonationPledged 
               WHERE ID = @ID";

        #endregion

        #region AlumniProfileForm POST & PUT
        public static string CreateAlumniProfileForm => 
                    @"INSERT INTO [app].[AlumniProfile]
                      (
                          AlumniCode,
                        FullName,
                        ProgramId,
                        GraduationYear,
                        CurrentOrganization,
                        IsMentorAvailable,
                        DonationPledged,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @AlumniCode,
                        @FullName,
                        @ProgramId,
                        @GraduationYear,
                        @CurrentOrganization,
                        @IsMentorAvailable,
                        @DonationPledged,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateAlumniProfileForm => 
                      @"UPDATE [app].AlumniProfile 
                        SET 
                           AlumniCode = @AlumniCode,
                           FullName = @FullName,
                           ProgramId = @ProgramId,
                           GraduationYear = @GraduationYear,
                           CurrentOrganization = @CurrentOrganization,
                           IsMentorAvailable = @IsMentorAvailable,
                           DonationPledged = @DonationPledged,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[AlumniProfile]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT AlumniProfile.*,
                         AlumniProfile.AlumniCode,
                         AlumniProfile.FullName,
                         AcademicProgram_alias1.ProgramName AS ProgramId_AcademicProgram,
                         AlumniProfile.GraduationYear,
                         AlumniProfile.CurrentOrganization,
                         AlumniProfile.IsMentorAvailable,
                         AlumniProfile.DonationPledged
                    FROM [app].[AlumniProfile] AlumniProfile
                    LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias1 
                        ON AlumniProfile.ProgramId = AcademicProgram_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT AlumniProfile.ID)
                     FROM [app].[AlumniProfile] AlumniProfile
                     LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias1 
                        ON AlumniProfile.ProgramId = AcademicProgram_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 55
        public static string BaseQuery_AlumniProfileListProfile => 
                  @"SELECT
                         DISTINCT AlumniProfile.ID,
                         AlumniProfile.AlumniCode,
                         AlumniProfile.FullName,
                         AlumniProfile.ProgramId,
                         AcademicProgram_alias1.ProgramName AS ProgramId_AcademicProgram,
                         AlumniProfile.GraduationYear,
                         AlumniProfile.CurrentOrganization,
                         AlumniProfile.IsMentorAvailable,
                         AlumniProfile.DonationPledged
                    FROM [app].[AlumniProfile] AlumniProfile
                    LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias1 
                            ON AlumniProfile.ProgramId = AcademicProgram_alias1.ID
                    ";
        public static string CountQuery_AlumniProfileListProfile => 
                  @"SELECT COUNT(DISTINCT AlumniProfile.ID)
                    FROM [app].[AlumniProfile] AlumniProfile
                    LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias1 
                            ON AlumniProfile.ProgramId = AcademicProgram_alias1.ID
                    ";
        #endregion

    }
}
