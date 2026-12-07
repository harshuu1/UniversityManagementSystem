namespace Application.Modules.FeeStructure.Queries
{
    public static class FeeStructureSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].FeeStructure 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].FeeStructure";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[FeeStructure]
                      (
                          CreatedBy,
                         CreatedDate,
                         StructureCode,
                         ProgramId,
                         AcademicSessionId,
                         SemesterNumber,
                         TuitionFee,
                         ExamFee,
                         DevelopmentFee,
                         TotalSemesterFee
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @StructureCode,
                         @ProgramId,
                         @AcademicSessionId,
                         @SemesterNumber,
                         @TuitionFee,
                         @ExamFee,
                         @DevelopmentFee,
                         @TotalSemesterFee
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].FeeStructure 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  StructureCode = @StructureCode,
                  ProgramId = @ProgramId,
                  AcademicSessionId = @AcademicSessionId,
                  SemesterNumber = @SemesterNumber,
                  TuitionFee = @TuitionFee,
                  ExamFee = @ExamFee,
                  DevelopmentFee = @DevelopmentFee,
                  TotalSemesterFee = @TotalSemesterFee 
               WHERE ID = @ID";

        #endregion

        #region FeeStructureForm POST & PUT
        public static string CreateFeeStructureForm => 
                    @"INSERT INTO [app].[FeeStructure]
                      (
                          StructureCode,
                        ProgramId,
                        AcademicSessionId,
                        SemesterNumber,
                        TuitionFee,
                        ExamFee,
                        DevelopmentFee,
                        TotalSemesterFee,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @StructureCode,
                        @ProgramId,
                        @AcademicSessionId,
                        @SemesterNumber,
                        @TuitionFee,
                        @ExamFee,
                        @DevelopmentFee,
                        @TotalSemesterFee,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateFeeStructureForm => 
                      @"UPDATE [app].FeeStructure 
                        SET 
                           StructureCode = @StructureCode,
                           ProgramId = @ProgramId,
                           AcademicSessionId = @AcademicSessionId,
                           SemesterNumber = @SemesterNumber,
                           TuitionFee = @TuitionFee,
                           ExamFee = @ExamFee,
                           DevelopmentFee = @DevelopmentFee,
                           TotalSemesterFee = @TotalSemesterFee,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[FeeStructure]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT FeeStructure.*,
                         FeeStructure.StructureCode,
                         AcademicProgram_alias1.ProgramName AS ProgramId_AcademicProgram,
                         AcademicSession_alias2.SessionName AS AcademicSessionId_AcademicSession,
                         FeeStructure.SemesterNumber,
                         FeeStructure.TuitionFee,
                         FeeStructure.ExamFee,
                         FeeStructure.DevelopmentFee,
                         FeeStructure.TotalSemesterFee
                    FROM [app].[FeeStructure] FeeStructure
                    LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias1 
                        ON FeeStructure.ProgramId = AcademicProgram_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                        ON FeeStructure.AcademicSessionId = AcademicSession_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT FeeStructure.ID)
                     FROM [app].[FeeStructure] FeeStructure
                     LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias1 
                        ON FeeStructure.ProgramId = AcademicProgram_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                        ON FeeStructure.AcademicSessionId = AcademicSession_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 31
        public static string BaseQuery_FeeStructureListProfile => 
                  @"SELECT
                         DISTINCT FeeStructure.ID,
                         FeeStructure.StructureCode,
                         FeeStructure.ProgramId,
                         AcademicProgram_alias1.ProgramName AS ProgramId_AcademicProgram,
                         FeeStructure.AcademicSessionId,
                         AcademicSession_alias2.SessionName AS AcademicSessionId_AcademicSession,
                         FeeStructure.SemesterNumber,
                         FeeStructure.TuitionFee,
                         FeeStructure.ExamFee,
                         FeeStructure.DevelopmentFee,
                         FeeStructure.TotalSemesterFee
                    FROM [app].[FeeStructure] FeeStructure
                    LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias1 
                            ON FeeStructure.ProgramId = AcademicProgram_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                            ON FeeStructure.AcademicSessionId = AcademicSession_alias2.ID
                    ";
        public static string CountQuery_FeeStructureListProfile => 
                  @"SELECT COUNT(DISTINCT FeeStructure.ID)
                    FROM [app].[FeeStructure] FeeStructure
                    LEFT JOIN [app].[AcademicProgram] AcademicProgram_alias1 
                            ON FeeStructure.ProgramId = AcademicProgram_alias1.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias2 
                            ON FeeStructure.AcademicSessionId = AcademicSession_alias2.ID
                    ";
        #endregion

    }
}
