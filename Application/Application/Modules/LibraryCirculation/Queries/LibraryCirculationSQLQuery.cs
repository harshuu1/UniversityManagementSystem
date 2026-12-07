namespace Application.Modules.LibraryCirculation.Queries
{
    public static class LibraryCirculationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].LibraryCirculation 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].LibraryCirculation";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[LibraryCirculation]
                      (
                          CreatedBy,
                         CreatedDate,
                         IssueRefNo,
                         LibraryBookId,
                         BookCopyId,
                         StudentId,
                         IssueDate,
                         DueDate,
                         ReturnDate,
                         OverdueDays,
                         DailyFineRate,
                         FineAmount,
                         CirculationStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @IssueRefNo,
                         @LibraryBookId,
                         @BookCopyId,
                         @StudentId,
                         @IssueDate,
                         @DueDate,
                         @ReturnDate,
                         @OverdueDays,
                         @DailyFineRate,
                         @FineAmount,
                         @CirculationStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].LibraryCirculation 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  IssueRefNo = @IssueRefNo,
                  LibraryBookId = @LibraryBookId,
                  BookCopyId = @BookCopyId,
                  StudentId = @StudentId,
                  IssueDate = @IssueDate,
                  DueDate = @DueDate,
                  ReturnDate = @ReturnDate,
                  OverdueDays = @OverdueDays,
                  DailyFineRate = @DailyFineRate,
                  FineAmount = @FineAmount,
                  CirculationStatus = @CirculationStatus 
               WHERE ID = @ID";

        #endregion

        #region LibraryCirculationForm POST & PUT
        public static string CreateLibraryCirculationForm => 
                    @"INSERT INTO [app].[LibraryCirculation]
                      (
                          IssueRefNo,
                        LibraryBookId,
                        BookCopyId,
                        StudentId,
                        IssueDate,
                        DueDate,
                        ReturnDate,
                        OverdueDays,
                        DailyFineRate,
                        FineAmount,
                        CirculationStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @IssueRefNo,
                        @LibraryBookId,
                        @BookCopyId,
                        @StudentId,
                        @IssueDate,
                        @DueDate,
                        @ReturnDate,
                        @OverdueDays,
                        @DailyFineRate,
                        @FineAmount,
                        @CirculationStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateLibraryCirculationForm => 
                      @"UPDATE [app].LibraryCirculation 
                        SET 
                           IssueRefNo = @IssueRefNo,
                           LibraryBookId = @LibraryBookId,
                           BookCopyId = @BookCopyId,
                           StudentId = @StudentId,
                           IssueDate = @IssueDate,
                           DueDate = @DueDate,
                           ReturnDate = @ReturnDate,
                           OverdueDays = @OverdueDays,
                           DailyFineRate = @DailyFineRate,
                           FineAmount = @FineAmount,
                           CirculationStatus = @CirculationStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[LibraryCirculation]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT LibraryCirculation.*,
                         LibraryCirculation.IssueRefNo,
                         LibraryBook_alias1.BookTitle AS LibraryBookId_LibraryBook,
                         LibraryBookCopy_alias2.AccessionNumber AS BookCopyId_LibraryBookCopy,
                         StudentProfile_alias3.FullName AS StudentId_StudentProfile,
                         LibraryCirculation.IssueDate,
                         LibraryCirculation.DueDate,
                         LibraryCirculation.ReturnDate,
                         LibraryCirculation.OverdueDays,
                         LibraryCirculation.FineAmount,
                         LibraryCirculation.CirculationStatus
                    FROM [app].[LibraryCirculation] LibraryCirculation
                    LEFT JOIN [app].[LibraryBook] LibraryBook_alias1 
                        ON LibraryCirculation.LibraryBookId = LibraryBook_alias1.ID
LEFT JOIN [app].[LibraryBookCopy] LibraryBookCopy_alias2 
                        ON LibraryCirculation.BookCopyId = LibraryBookCopy_alias2.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias3 
                        ON LibraryCirculation.StudentId = StudentProfile_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT LibraryCirculation.ID)
                     FROM [app].[LibraryCirculation] LibraryCirculation
                     LEFT JOIN [app].[LibraryBook] LibraryBook_alias1 
                        ON LibraryCirculation.LibraryBookId = LibraryBook_alias1.ID
LEFT JOIN [app].[LibraryBookCopy] LibraryBookCopy_alias2 
                        ON LibraryCirculation.BookCopyId = LibraryBookCopy_alias2.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias3 
                        ON LibraryCirculation.StudentId = StudentProfile_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 38
        public static string BaseQuery_LibraryCirculationListProfile => 
                  @"SELECT
                         DISTINCT LibraryCirculation.ID,
                         LibraryCirculation.IssueRefNo,
                         LibraryCirculation.LibraryBookId,
                         LibraryBook_alias1.BookTitle AS LibraryBookId_LibraryBook,
                         LibraryCirculation.BookCopyId,
                         LibraryBookCopy_alias2.AccessionNumber AS BookCopyId_LibraryBookCopy,
                         LibraryCirculation.StudentId,
                         StudentProfile_alias3.FullName AS StudentId_StudentProfile,
                         LibraryCirculation.IssueDate,
                         LibraryCirculation.DueDate,
                         LibraryCirculation.ReturnDate,
                         LibraryCirculation.OverdueDays,
                         LibraryCirculation.FineAmount,
                         LibraryCirculation.CirculationStatus
                    FROM [app].[LibraryCirculation] LibraryCirculation
                    LEFT JOIN [app].[LibraryBook] LibraryBook_alias1 
                            ON LibraryCirculation.LibraryBookId = LibraryBook_alias1.ID
LEFT JOIN [app].[LibraryBookCopy] LibraryBookCopy_alias2 
                            ON LibraryCirculation.BookCopyId = LibraryBookCopy_alias2.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias3 
                            ON LibraryCirculation.StudentId = StudentProfile_alias3.ID
                    ";
        public static string CountQuery_LibraryCirculationListProfile => 
                  @"SELECT COUNT(DISTINCT LibraryCirculation.ID)
                    FROM [app].[LibraryCirculation] LibraryCirculation
                    LEFT JOIN [app].[LibraryBook] LibraryBook_alias1 
                            ON LibraryCirculation.LibraryBookId = LibraryBook_alias1.ID
LEFT JOIN [app].[LibraryBookCopy] LibraryBookCopy_alias2 
                            ON LibraryCirculation.BookCopyId = LibraryBookCopy_alias2.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias3 
                            ON LibraryCirculation.StudentId = StudentProfile_alias3.ID
                    ";
        #endregion

        public static string LibraryBookCopybyLibraryBook => 
         @"SELECT *
            FROM [app].LibraryBookCopy
            WHERE LibraryBookId = @LibraryBookId";
    }
}
