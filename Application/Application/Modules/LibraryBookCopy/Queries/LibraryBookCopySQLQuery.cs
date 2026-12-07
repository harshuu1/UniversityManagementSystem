namespace Application.Modules.LibraryBookCopy.Queries
{
    public static class LibraryBookCopySQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].LibraryBookCopy 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].LibraryBookCopy";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[LibraryBookCopy]
                      (
                          CreatedBy,
                         CreatedDate,
                         AccessionNumber,
                         LibraryBookId,
                         ShelfLocation,
                         CopyBarcode,
                         CopyStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @AccessionNumber,
                         @LibraryBookId,
                         @ShelfLocation,
                         @CopyBarcode,
                         @CopyStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].LibraryBookCopy 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  AccessionNumber = @AccessionNumber,
                  LibraryBookId = @LibraryBookId,
                  ShelfLocation = @ShelfLocation,
                  CopyBarcode = @CopyBarcode,
                  CopyStatus = @CopyStatus 
               WHERE ID = @ID";

        #endregion

        #region LibraryBookCopyForm POST & PUT
        public static string CreateLibraryBookCopyForm => 
                    @"INSERT INTO [app].[LibraryBookCopy]
                      (
                          AccessionNumber,
                        LibraryBookId,
                        ShelfLocation,
                        CopyBarcode,
                        CopyStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @AccessionNumber,
                        @LibraryBookId,
                        @ShelfLocation,
                        @CopyBarcode,
                        @CopyStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateLibraryBookCopyForm => 
                      @"UPDATE [app].LibraryBookCopy 
                        SET 
                           AccessionNumber = @AccessionNumber,
                           LibraryBookId = @LibraryBookId,
                           ShelfLocation = @ShelfLocation,
                           CopyBarcode = @CopyBarcode,
                           CopyStatus = @CopyStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[LibraryBookCopy]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT LibraryBookCopy.*,
                         LibraryBookCopy.AccessionNumber,
                         LibraryBook_alias1.BookTitle AS LibraryBookId_LibraryBook,
                         LibraryBookCopy.ShelfLocation,
                         LibraryBookCopy.CopyStatus
                    FROM [app].[LibraryBookCopy] LibraryBookCopy
                    LEFT JOIN [app].[LibraryBook] LibraryBook_alias1 
                        ON LibraryBookCopy.LibraryBookId = LibraryBook_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT LibraryBookCopy.ID)
                     FROM [app].[LibraryBookCopy] LibraryBookCopy
                     LEFT JOIN [app].[LibraryBook] LibraryBook_alias1 
                        ON LibraryBookCopy.LibraryBookId = LibraryBook_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 37
        public static string BaseQuery_LibraryBookCopyListProfile => 
                  @"SELECT
                         DISTINCT LibraryBookCopy.ID,
                         LibraryBookCopy.AccessionNumber,
                         LibraryBookCopy.LibraryBookId,
                         LibraryBook_alias1.BookTitle AS LibraryBookId_LibraryBook,
                         LibraryBookCopy.ShelfLocation,
                         LibraryBookCopy.CopyStatus
                    FROM [app].[LibraryBookCopy] LibraryBookCopy
                    LEFT JOIN [app].[LibraryBook] LibraryBook_alias1 
                            ON LibraryBookCopy.LibraryBookId = LibraryBook_alias1.ID
                    ";
        public static string CountQuery_LibraryBookCopyListProfile => 
                  @"SELECT COUNT(DISTINCT LibraryBookCopy.ID)
                    FROM [app].[LibraryBookCopy] LibraryBookCopy
                    LEFT JOIN [app].[LibraryBook] LibraryBook_alias1 
                            ON LibraryBookCopy.LibraryBookId = LibraryBook_alias1.ID
                    ";
        #endregion

    }
}
