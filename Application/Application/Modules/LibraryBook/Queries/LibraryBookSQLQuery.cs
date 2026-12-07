namespace Application.Modules.LibraryBook.Queries
{
    public static class LibraryBookSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].LibraryBook 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].LibraryBook";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[LibraryBook]
                      (
                          CreatedBy,
                         CreatedDate,
                         IsbnNumber,
                         BookTitle,
                         PlantId,
                         DepartmentId,
                         AuthorName,
                         PublisherName,
                         TotalCopies,
                         IsDigitalAvailable
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @IsbnNumber,
                         @BookTitle,
                         @PlantId,
                         @DepartmentId,
                         @AuthorName,
                         @PublisherName,
                         @TotalCopies,
                         @IsDigitalAvailable
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].LibraryBook 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  IsbnNumber = @IsbnNumber,
                  BookTitle = @BookTitle,
                  PlantId = @PlantId,
                  DepartmentId = @DepartmentId,
                  AuthorName = @AuthorName,
                  PublisherName = @PublisherName,
                  TotalCopies = @TotalCopies,
                  IsDigitalAvailable = @IsDigitalAvailable 
               WHERE ID = @ID";

        #endregion

        #region LibraryBookForm POST & PUT
        public static string CreateLibraryBookForm => 
                    @"INSERT INTO [app].[LibraryBook]
                      (
                          IsbnNumber,
                        BookTitle,
                        PlantId,
                        DepartmentId,
                        AuthorName,
                        PublisherName,
                        TotalCopies,
                        IsDigitalAvailable,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @IsbnNumber,
                        @BookTitle,
                        @PlantId,
                        @DepartmentId,
                        @AuthorName,
                        @PublisherName,
                        @TotalCopies,
                        @IsDigitalAvailable,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateLibraryBookForm => 
                      @"UPDATE [app].LibraryBook 
                        SET 
                           IsbnNumber = @IsbnNumber,
                           BookTitle = @BookTitle,
                           PlantId = @PlantId,
                           DepartmentId = @DepartmentId,
                           AuthorName = @AuthorName,
                           PublisherName = @PublisherName,
                           TotalCopies = @TotalCopies,
                           IsDigitalAvailable = @IsDigitalAvailable,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[LibraryBook]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT LibraryBook.*,
                         LibraryBook.IsbnNumber,
                         LibraryBook.BookTitle,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         Department_alias2.DepartmentName AS DepartmentId_Department,
                         LibraryBook.AuthorName,
                         LibraryBook.PublisherName,
                         LibraryBook.TotalCopies,
                         LibraryBook.IsDigitalAvailable
                    FROM [app].[LibraryBook] LibraryBook
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON LibraryBook.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                        ON LibraryBook.DepartmentId = Department_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT LibraryBook.ID)
                     FROM [app].[LibraryBook] LibraryBook
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON LibraryBook.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                        ON LibraryBook.DepartmentId = Department_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 36
        public static string BaseQuery_LibraryBookListProfile => 
                  @"SELECT
                         DISTINCT LibraryBook.ID,
                         LibraryBook.IsbnNumber,
                         LibraryBook.BookTitle,
                         LibraryBook.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         LibraryBook.DepartmentId,
                         Department_alias2.DepartmentName AS DepartmentId_Department,
                         LibraryBook.AuthorName,
                         LibraryBook.PublisherName,
                         LibraryBook.TotalCopies,
                         LibraryBook.IsDigitalAvailable
                    FROM [app].[LibraryBook] LibraryBook
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON LibraryBook.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                            ON LibraryBook.DepartmentId = Department_alias2.ID
                    ";
        public static string CountQuery_LibraryBookListProfile => 
                  @"SELECT COUNT(DISTINCT LibraryBook.ID)
                    FROM [app].[LibraryBook] LibraryBook
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON LibraryBook.PlantId = Campus_alias1.ID
LEFT JOIN [app].[Department] Department_alias2 
                            ON LibraryBook.DepartmentId = Department_alias2.ID
                    ";
        #endregion

    }
}
