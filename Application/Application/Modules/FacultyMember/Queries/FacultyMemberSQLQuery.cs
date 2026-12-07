namespace Application.Modules.FacultyMember.Queries
{
    public static class FacultyMemberSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT 
                       FacultyMember.*, 
                       STRING_AGG(CAST(t_AssignedSubjects.ID AS VARCHAR(MAX)), ',') AS AssignedSubjects_AcademicSubjectIds
                   FROM [app].FacultyMember
                   
                   LEFT JOIN [app].FacultyMember_AssignedSubjects dtm_AssignedSubjects 
                        ON dtm_AssignedSubjects.FacultyMemberID = FacultyMember.ID

                   LEFT JOIN [app].AcademicSubject t_AssignedSubjects
                        ON t_AssignedSubjects.ID = dtm_AssignedSubjects.AcademicSubjectID
                   WHERE FacultyMember.ID = @ID
                   GROUP BY FacultyMember.ID, FacultyMember.CreatedBy, FacultyMember.ModifiedBy, FacultyMember.CreatedDate, FacultyMember.ModifiedDate, FacultyMember.FacultyCode, FacultyMember.FullName, FacultyMember.PlantId, FacultyMember.DepartmentId, FacultyMember.DesignationId, FacultyMember.HighestQualification, FacultyMember.Email, FacultyMember.WeeklyTeachingHours, FacultyMember.PublicationsCount, FacultyMember.AppraisalRating, FacultyMember.IsActive, FacultyMember.FacultyCode, FacultyMember.FullName, FacultyMember.PlantId, FacultyMember.DepartmentId, FacultyMember.DesignationId, FacultyMember.HighestQualification, FacultyMember.Email, FacultyMember.WeeklyTeachingHours, FacultyMember.PublicationsCount, FacultyMember.AppraisalRating, FacultyMember.IsActive";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].FacultyMember";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[FacultyMember]
                      (
                          CreatedBy,
                         CreatedDate,
                         FacultyCode,
                         FullName,
                         PlantId,
                         DepartmentId,
                         DesignationId,
                         HighestQualification,
                         Email,
                         WeeklyTeachingHours,
                         PublicationsCount,
                         AppraisalRating,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @FacultyCode,
                         @FullName,
                         @PlantId,
                         @DepartmentId,
                         @DesignationId,
                         @HighestQualification,
                         @Email,
                         @WeeklyTeachingHours,
                         @PublicationsCount,
                         @AppraisalRating,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].FacultyMember 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  FacultyCode = @FacultyCode,
                  FullName = @FullName,
                  PlantId = @PlantId,
                  DepartmentId = @DepartmentId,
                  DesignationId = @DesignationId,
                  HighestQualification = @HighestQualification,
                  Email = @Email,
                  WeeklyTeachingHours = @WeeklyTeachingHours,
                  PublicationsCount = @PublicationsCount,
                  AppraisalRating = @AppraisalRating,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region FacultyMemberForm POST & PUT
        public static string CreateFacultyMemberForm => 
                    @"INSERT INTO [app].[FacultyMember]
                      (
                          FacultyCode,
                        FullName,
                        PlantId,
                        DepartmentId,
                        DesignationId,
                        HighestQualification,
                        Email,
                        WeeklyTeachingHours,
                        PublicationsCount,
                        AppraisalRating,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @FacultyCode,
                        @FullName,
                        @PlantId,
                        @DepartmentId,
                        @DesignationId,
                        @HighestQualification,
                        @Email,
                        @WeeklyTeachingHours,
                        @PublicationsCount,
                        @AppraisalRating,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateFacultyMemberForm => 
                      @"UPDATE [app].FacultyMember 
                        SET 
                           FacultyCode = @FacultyCode,
                           FullName = @FullName,
                           PlantId = @PlantId,
                           DepartmentId = @DepartmentId,
                           DesignationId = @DesignationId,
                           HighestQualification = @HighestQualification,
                           Email = @Email,
                           WeeklyTeachingHours = @WeeklyTeachingHours,
                           PublicationsCount = @PublicationsCount,
                           AppraisalRating = @AppraisalRating,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[FacultyMember]
               WHERE ID = @ID";

        #endregion

        #region Mapping Queries FacultyMember_AssignedSubjects
        public static string InsertFacultyMember_AssignedSubjectsMappings => "INSERT INTO [app].[FacultyMember_AssignedSubjects] (FacultyMemberID, [AcademicSubjectID]) VALUES (@FacultyMemberID, @AcademicSubjectID)";
        public static string DeleteFacultyMember_AssignedSubjectsMappingsByFacultyMemberId => "DELETE FROM [app].[FacultyMember_AssignedSubjects] WHERE FacultyMemberID = @FacultyMemberID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT FacultyMember.*,
                         FacultyMember.FacultyCode,
                         FacultyMember.FullName,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         Department_alias2.DepartmentName AS DepartmentId_Department,
                         Designation_alias3.DesignationTitle AS DesignationId_Designation,
                         FacultyMember.HighestQualification,
                         FacultyMember.Email,
                         FacultyMember.WeeklyTeachingHours,
                         FacultyMember.PublicationsCount,
                         FacultyMember.AppraisalRating,
                         FacultyMember.IsActive
                    FROM [app].[FacultyMember] FacultyMember
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON FacultyMember.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                        ON FacultyMember.DepartmentId = Department_alias2.ID
LEFT JOIN [app].[Designation] Designation_alias3 
                        ON FacultyMember.DesignationId = Designation_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT FacultyMember.ID)
                     FROM [app].[FacultyMember] FacultyMember
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON FacultyMember.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                        ON FacultyMember.DepartmentId = Department_alias2.ID
LEFT JOIN [app].[Designation] Designation_alias3 
                        ON FacultyMember.DesignationId = Designation_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 23
        public static string BaseQuery_FacultyMemberListProfile => 
                  @"SELECT
                         DISTINCT FacultyMember.ID,
                         FacultyMember.FacultyCode,
                         FacultyMember.FullName,
                         FacultyMember.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         FacultyMember.DepartmentId,
                         Department_alias2.DepartmentName AS DepartmentId_Department,
                         FacultyMember.DesignationId,
                         Designation_alias3.DesignationTitle AS DesignationId_Designation,
                         FacultyMember.HighestQualification,
                         FacultyMember.Email,
                         FacultyMember.WeeklyTeachingHours,
                         FacultyMember.PublicationsCount,
                         FacultyMember.AppraisalRating,
                         FacultyMember.IsActive
                    FROM [app].[FacultyMember] FacultyMember
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON FacultyMember.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                            ON FacultyMember.DepartmentId = Department_alias2.ID
LEFT JOIN [app].[Designation] Designation_alias3 
                            ON FacultyMember.DesignationId = Designation_alias3.ID
                    ";
        public static string CountQuery_FacultyMemberListProfile => 
                  @"SELECT COUNT(DISTINCT FacultyMember.ID)
                    FROM [app].[FacultyMember] FacultyMember
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON FacultyMember.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                            ON FacultyMember.DepartmentId = Department_alias2.ID
LEFT JOIN [app].[Designation] Designation_alias3 
                            ON FacultyMember.DesignationId = Designation_alias3.ID
                    ";
        #endregion

    }
}
