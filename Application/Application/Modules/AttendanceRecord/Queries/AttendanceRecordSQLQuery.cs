namespace Application.Modules.AttendanceRecord.Queries
{
    public static class AttendanceRecordSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].AttendanceRecord 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].AttendanceRecord";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[AttendanceRecord]
                      (
                          CreatedBy,
                         CreatedDate,
                         AttendanceCode,
                         PlantId,
                         StudentId,
                         SubjectId,
                         FacultyId,
                         SessionDate,
                         ConductedClasses,
                         AttendedClasses,
                         AttendancePercent,
                         CaptureSource,
                         ShortageAlert
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @AttendanceCode,
                         @PlantId,
                         @StudentId,
                         @SubjectId,
                         @FacultyId,
                         @SessionDate,
                         @ConductedClasses,
                         @AttendedClasses,
                         @AttendancePercent,
                         @CaptureSource,
                         @ShortageAlert
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].AttendanceRecord 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  AttendanceCode = @AttendanceCode,
                  PlantId = @PlantId,
                  StudentId = @StudentId,
                  SubjectId = @SubjectId,
                  FacultyId = @FacultyId,
                  SessionDate = @SessionDate,
                  ConductedClasses = @ConductedClasses,
                  AttendedClasses = @AttendedClasses,
                  AttendancePercent = @AttendancePercent,
                  CaptureSource = @CaptureSource,
                  ShortageAlert = @ShortageAlert 
               WHERE ID = @ID";

        #endregion

        #region AttendanceRecordForm POST & PUT
        public static string CreateAttendanceRecordForm => 
                    @"INSERT INTO [app].[AttendanceRecord]
                      (
                          AttendanceCode,
                        PlantId,
                        StudentId,
                        SubjectId,
                        FacultyId,
                        SessionDate,
                        ConductedClasses,
                        AttendedClasses,
                        AttendancePercent,
                        CaptureSource,
                        ShortageAlert,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @AttendanceCode,
                        @PlantId,
                        @StudentId,
                        @SubjectId,
                        @FacultyId,
                        @SessionDate,
                        @ConductedClasses,
                        @AttendedClasses,
                        @AttendancePercent,
                        @CaptureSource,
                        @ShortageAlert,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateAttendanceRecordForm => 
                      @"UPDATE [app].AttendanceRecord 
                        SET 
                           AttendanceCode = @AttendanceCode,
                           PlantId = @PlantId,
                           StudentId = @StudentId,
                           SubjectId = @SubjectId,
                           FacultyId = @FacultyId,
                           SessionDate = @SessionDate,
                           ConductedClasses = @ConductedClasses,
                           AttendedClasses = @AttendedClasses,
                           AttendancePercent = @AttendancePercent,
                           CaptureSource = @CaptureSource,
                           ShortageAlert = @ShortageAlert,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[AttendanceRecord]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT AttendanceRecord.*,
                         AttendanceRecord.AttendanceCode,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         AcademicSubject_alias3.SubjectName AS SubjectId_AcademicSubject,
                         FacultyMember_alias4.FullName AS FacultyId_FacultyMember,
                         AttendanceRecord.SessionDate,
                         AttendanceRecord.ConductedClasses,
                         AttendanceRecord.AttendedClasses,
                         AttendanceRecord.AttendancePercent,
                         AttendanceRecord.CaptureSource,
                         AttendanceRecord.ShortageAlert
                    FROM [app].[AttendanceRecord] AttendanceRecord
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON AttendanceRecord.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON AttendanceRecord.StudentId = StudentProfile_alias2.ID
LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias3 
                        ON AttendanceRecord.SubjectId = AcademicSubject_alias3.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias4 
                        ON AttendanceRecord.FacultyId = FacultyMember_alias4.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT AttendanceRecord.ID)
                     FROM [app].[AttendanceRecord] AttendanceRecord
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON AttendanceRecord.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON AttendanceRecord.StudentId = StudentProfile_alias2.ID
LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias3 
                        ON AttendanceRecord.SubjectId = AcademicSubject_alias3.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias4 
                        ON AttendanceRecord.FacultyId = FacultyMember_alias4.ID
                     ";
        #endregion

        #region LIST PROFILE 25
        public static string BaseQuery_AttendanceRecordListProfile => 
                  @"SELECT
                         DISTINCT AttendanceRecord.ID,
                         AttendanceRecord.AttendanceCode,
                         AttendanceRecord.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         AttendanceRecord.StudentId,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         AttendanceRecord.SubjectId,
                         AcademicSubject_alias3.SubjectName AS SubjectId_AcademicSubject,
                         AttendanceRecord.FacultyId,
                         FacultyMember_alias4.FullName AS FacultyId_FacultyMember,
                         AttendanceRecord.SessionDate,
                         AttendanceRecord.ConductedClasses,
                         AttendanceRecord.AttendedClasses,
                         AttendanceRecord.AttendancePercent,
                         AttendanceRecord.CaptureSource,
                         AttendanceRecord.ShortageAlert
                    FROM [app].[AttendanceRecord] AttendanceRecord
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON AttendanceRecord.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON AttendanceRecord.StudentId = StudentProfile_alias2.ID
LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias3 
                            ON AttendanceRecord.SubjectId = AcademicSubject_alias3.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias4 
                            ON AttendanceRecord.FacultyId = FacultyMember_alias4.ID
                    ";
        public static string CountQuery_AttendanceRecordListProfile => 
                  @"SELECT COUNT(DISTINCT AttendanceRecord.ID)
                    FROM [app].[AttendanceRecord] AttendanceRecord
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON AttendanceRecord.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON AttendanceRecord.StudentId = StudentProfile_alias2.ID
LEFT JOIN [app].[AcademicSubject] AcademicSubject_alias3 
                            ON AttendanceRecord.SubjectId = AcademicSubject_alias3.ID
LEFT JOIN [app].[FacultyMember] FacultyMember_alias4 
                            ON AttendanceRecord.FacultyId = FacultyMember_alias4.ID
                    ";
        #endregion

    }
}
