namespace Application.Modules.AcademicSession.Queries
{
    public static class AcademicSessionSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].AcademicSession 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].AcademicSession";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[AcademicSession]
                      (
                          CreatedBy,
                         CreatedDate,
                         SessionCode,
                         SessionName,
                         UniversityId,
                         StartDate,
                         EndDate,
                         IsCurrentSession,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @SessionCode,
                         @SessionName,
                         @UniversityId,
                         @StartDate,
                         @EndDate,
                         @IsCurrentSession,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].AcademicSession 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  SessionCode = @SessionCode,
                  SessionName = @SessionName,
                  UniversityId = @UniversityId,
                  StartDate = @StartDate,
                  EndDate = @EndDate,
                  IsCurrentSession = @IsCurrentSession,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region AcademicSessionForm POST & PUT
        public static string CreateAcademicSessionForm => 
                    @"INSERT INTO [app].[AcademicSession]
                      (
                          SessionCode,
                        SessionName,
                        UniversityId,
                        StartDate,
                        EndDate,
                        IsCurrentSession,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @SessionCode,
                        @SessionName,
                        @UniversityId,
                        @StartDate,
                        @EndDate,
                        @IsCurrentSession,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateAcademicSessionForm => 
                      @"UPDATE [app].AcademicSession 
                        SET 
                           SessionCode = @SessionCode,
                           SessionName = @SessionName,
                           UniversityId = @UniversityId,
                           StartDate = @StartDate,
                           EndDate = @EndDate,
                           IsCurrentSession = @IsCurrentSession,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[AcademicSession]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT AcademicSession.*,
                         AcademicSession.SessionCode,
                         AcademicSession.SessionName,
                         University_alias1.UniversityName AS UniversityId_University,
                         AcademicSession.StartDate,
                         AcademicSession.EndDate,
                         AcademicSession.IsCurrentSession,
                         AcademicSession.IsActive
                    FROM [app].[AcademicSession] AcademicSession
                    LEFT JOIN [app].[University] University_alias1 
                        ON AcademicSession.UniversityId = University_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT AcademicSession.ID)
                     FROM [app].[AcademicSession] AcademicSession
                     LEFT JOIN [app].[University] University_alias1 
                        ON AcademicSession.UniversityId = University_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 6
        public static string BaseQuery_AcademicSessionListProfile => 
                  @"SELECT
                         DISTINCT AcademicSession.ID,
                         AcademicSession.SessionCode,
                         AcademicSession.SessionName,
                         AcademicSession.UniversityId,
                         University_alias1.UniversityName AS UniversityId_University,
                         AcademicSession.StartDate,
                         AcademicSession.EndDate,
                         AcademicSession.IsCurrentSession,
                         AcademicSession.IsActive
                    FROM [app].[AcademicSession] AcademicSession
                    LEFT JOIN [app].[University] University_alias1 
                            ON AcademicSession.UniversityId = University_alias1.ID
                    ";
        public static string CountQuery_AcademicSessionListProfile => 
                  @"SELECT COUNT(DISTINCT AcademicSession.ID)
                    FROM [app].[AcademicSession] AcademicSession
                    LEFT JOIN [app].[University] University_alias1 
                            ON AcademicSession.UniversityId = University_alias1.ID
                    ";
        #endregion

    }
}
