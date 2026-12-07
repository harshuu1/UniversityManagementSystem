namespace Application.Modules.StudentProfile.Queries
{
    public static class StudentProfileSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].StudentProfile 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].StudentProfile";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[StudentProfile]
                      (
                          CreatedBy,
                         CreatedDate,
                         StudentIdCode,
                         FullName,
                         PlantId,
                         DepartmentId,
                         ProgramId,
                         AdmissionSessionId,
                         CurrentSemester,
                         EnrollmentStatus,
                         AdmissionCategory,
                         Email,
                         PhoneNumber,
                         GuardianName,
                         GuardianPhone,
                         IdCardBarcode,
                         StudentPhoto,
                         DisciplinaryFlag,
                         FeeConcessionNotes,
                         IsAlumni
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @StudentIdCode,
                         @FullName,
                         @PlantId,
                         @DepartmentId,
                         @ProgramId,
                         @AdmissionSessionId,
                         @CurrentSemester,
                         @EnrollmentStatus,
                         @AdmissionCategory,
                         @Email,
                         @PhoneNumber,
                         @GuardianName,
                         @GuardianPhone,
                         @IdCardBarcode,
                         @StudentPhoto,
                         @DisciplinaryFlag,
                         @FeeConcessionNotes,
                         @IsAlumni
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].StudentProfile 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  StudentIdCode = @StudentIdCode,
                  FullName = @FullName,
                  PlantId = @PlantId,
                  DepartmentId = @DepartmentId,
                  ProgramId = @ProgramId,
                  AdmissionSessionId = @AdmissionSessionId,
                  CurrentSemester = @CurrentSemester,
                  EnrollmentStatus = @EnrollmentStatus,
                  AdmissionCategory = @AdmissionCategory,
                  Email = @Email,
                  PhoneNumber = @PhoneNumber,
                  GuardianName = @GuardianName,
                  GuardianPhone = @GuardianPhone,
                  IdCardBarcode = @IdCardBarcode,
                  StudentPhoto = @StudentPhoto,
                  DisciplinaryFlag = @DisciplinaryFlag,
                  FeeConcessionNotes = @FeeConcessionNotes,
                  IsAlumni = @IsAlumni 
               WHERE ID = @ID";

        #endregion

        #region StudentProfileForm POST & PUT
        public static string CreateStudentProfileForm => 
                    @"INSERT INTO [app].[StudentProfile]
                      (
                          StudentIdCode,
                        FullName,
                        PlantId,
                        DepartmentId,
                        ProgramId,
                        AdmissionSessionId,
                        CurrentSemester,
                        EnrollmentStatus,
                        AdmissionCategory,
                        Email,
                        PhoneNumber,
                        GuardianName,
                        GuardianPhone,
                        IdCardBarcode,
                        StudentPhoto,
                        DisciplinaryFlag,
                        FeeConcessionNotes,
                        IsAlumni,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @StudentIdCode,
                        @FullName,
                        @PlantId,
                        @DepartmentId,
                        @ProgramId,
                        @AdmissionSessionId,
                        @CurrentSemester,
                        @EnrollmentStatus,
                        @AdmissionCategory,
                        @Email,
                        @PhoneNumber,
                        @GuardianName,
                        @GuardianPhone,
                        @IdCardBarcode,
                        @StudentPhoto,
                        @DisciplinaryFlag,
                        @FeeConcessionNotes,
                        @IsAlumni,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateStudentProfileForm => 
                      @"UPDATE [app].StudentProfile 
                        SET 
                           StudentIdCode = @StudentIdCode,
                           FullName = @FullName,
                           PlantId = @PlantId,
                           DepartmentId = @DepartmentId,
                           ProgramId = @ProgramId,
                           AdmissionSessionId = @AdmissionSessionId,
                           CurrentSemester = @CurrentSemester,
                           EnrollmentStatus = @EnrollmentStatus,
                           AdmissionCategory = @AdmissionCategory,
                           Email = @Email,
                           PhoneNumber = @PhoneNumber,
                           GuardianName = @GuardianName,
                           GuardianPhone = @GuardianPhone,
                           IdCardBarcode = @IdCardBarcode,
                           StudentPhoto = @StudentPhoto,
                           DisciplinaryFlag = @DisciplinaryFlag,
                           FeeConcessionNotes = @FeeConcessionNotes,
                           IsAlumni = @IsAlumni,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[StudentProfile]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT StudentProfile.*,
                         StudentProfile.StudentIdCode,
                         StudentProfile.FullName,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         Department_alias2.DepartmentName AS DepartmentId_Department,
                         AcademicProgram_alias3.ProgramName AS ProgramId_AcademicProgram,
                         AcademicSession_alias4.SessionName AS AdmissionSessionId_AcademicSession,
                         StudentProfile.CurrentSemester,
                         StudentProfile.EnrollmentStatus,
                         StudentProfile.AdmissionCategory,
                         StudentProfile.Email,
                         StudentProfile.PhoneNumber,
                         StudentProfile.IsAlumni
                    FROM [app].[StudentProfile] StudentProfile
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON StudentProfile.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                        ON StudentProfile.DepartmentId = Department_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                        ON StudentProfile.ProgramId = AcademicProgram_alias3.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias4 
                        ON StudentProfile.AdmissionSessionId = AcademicSession_alias4.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT StudentProfile.ID)
                     FROM [app].[StudentProfile] StudentProfile
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON StudentProfile.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                        ON StudentProfile.DepartmentId = Department_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                        ON StudentProfile.ProgramId = AcademicProgram_alias3.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias4 
                        ON StudentProfile.AdmissionSessionId = AcademicSession_alias4.ID
                     ";
        #endregion

        #region LIST PROFILE 18
        public static string BaseQuery_StudentProfileListProfile => 
                  @"SELECT
                         DISTINCT StudentProfile.ID,
                         StudentProfile.StudentIdCode,
                         StudentProfile.FullName,
                         StudentProfile.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         StudentProfile.DepartmentId,
                         Department_alias2.DepartmentName AS DepartmentId_Department,
                         StudentProfile.ProgramId,
                         AcademicProgram_alias3.ProgramName AS ProgramId_AcademicProgram,
                         StudentProfile.AdmissionSessionId,
                         AcademicSession_alias4.SessionName AS AdmissionSessionId_AcademicSession,
                         StudentProfile.CurrentSemester,
                         StudentProfile.EnrollmentStatus,
                         StudentProfile.AdmissionCategory,
                         StudentProfile.Email,
                         StudentProfile.PhoneNumber,
                         StudentProfile.IsAlumni
                    FROM [app].[StudentProfile] StudentProfile
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON StudentProfile.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                            ON StudentProfile.DepartmentId = Department_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                            ON StudentProfile.ProgramId = AcademicProgram_alias3.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias4 
                            ON StudentProfile.AdmissionSessionId = AcademicSession_alias4.ID
                    ";
        public static string CountQuery_StudentProfileListProfile => 
                  @"SELECT COUNT(DISTINCT StudentProfile.ID)
                    FROM [app].[StudentProfile] StudentProfile
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON StudentProfile.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                            ON StudentProfile.DepartmentId = Department_alias2.ID
LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias3 
                            ON StudentProfile.ProgramId = AcademicProgram_alias3.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias4 
                            ON StudentProfile.AdmissionSessionId = AcademicSession_alias4.ID
                    ";
        #endregion

        public static string DepartmentbyCampus => 
         @"SELECT *
            FROM [app].Department
            WHERE PlantId = @PlantId";
        public static string AcademicProgrambyDepartment => 
         @"SELECT *
            FROM [app].AcademicProgram
            WHERE DepartmentId = @DepartmentId";
    }
}
