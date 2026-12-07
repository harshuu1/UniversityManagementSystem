namespace Application.Modules.PlacementOffer.Queries
{
    public static class PlacementOfferSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].PlacementOffer 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].PlacementOffer";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[PlacementOffer]
                      (
                          CreatedBy,
                         CreatedDate,
                         OfferCode,
                         PlacementDriveId,
                         StudentId,
                         OfferedCtcLpa,
                         OfferDate,
                         OfferStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @OfferCode,
                         @PlacementDriveId,
                         @StudentId,
                         @OfferedCtcLpa,
                         @OfferDate,
                         @OfferStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].PlacementOffer 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  OfferCode = @OfferCode,
                  PlacementDriveId = @PlacementDriveId,
                  StudentId = @StudentId,
                  OfferedCtcLpa = @OfferedCtcLpa,
                  OfferDate = @OfferDate,
                  OfferStatus = @OfferStatus 
               WHERE ID = @ID";

        #endregion

        #region PlacementOfferForm POST & PUT
        public static string CreatePlacementOfferForm => 
                    @"INSERT INTO [app].[PlacementOffer]
                      (
                          OfferCode,
                        PlacementDriveId,
                        StudentId,
                        OfferedCtcLpa,
                        OfferDate,
                        OfferStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @OfferCode,
                        @PlacementDriveId,
                        @StudentId,
                        @OfferedCtcLpa,
                        @OfferDate,
                        @OfferStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdatePlacementOfferForm => 
                      @"UPDATE [app].PlacementOffer 
                        SET 
                           OfferCode = @OfferCode,
                           PlacementDriveId = @PlacementDriveId,
                           StudentId = @StudentId,
                           OfferedCtcLpa = @OfferedCtcLpa,
                           OfferDate = @OfferDate,
                           OfferStatus = @OfferStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[PlacementOffer]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT PlacementOffer.*,
                         PlacementOffer.OfferCode,
                         PlacementDrive_alias1.DriveCode AS PlacementDriveId_PlacementDrive,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         PlacementOffer.OfferedCtcLpa,
                         PlacementOffer.OfferDate,
                         PlacementOffer.OfferStatus
                    FROM [app].[PlacementOffer] PlacementOffer
                    LEFT JOIN [app].[PlacementDrive] PlacementDrive_alias1 
                        ON PlacementOffer.PlacementDriveId = PlacementDrive_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON PlacementOffer.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT PlacementOffer.ID)
                     FROM [app].[PlacementOffer] PlacementOffer
                     LEFT JOIN [app].[PlacementDrive] PlacementDrive_alias1 
                        ON PlacementOffer.PlacementDriveId = PlacementDrive_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON PlacementOffer.StudentId = StudentProfile_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 44
        public static string BaseQuery_PlacementOfferListProfile => 
                  @"SELECT
                         DISTINCT PlacementOffer.ID,
                         PlacementOffer.OfferCode,
                         PlacementOffer.PlacementDriveId,
                         PlacementDrive_alias1.DriveCode AS PlacementDriveId_PlacementDrive,
                         PlacementOffer.StudentId,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         PlacementOffer.OfferedCtcLpa,
                         PlacementOffer.OfferDate,
                         PlacementOffer.OfferStatus
                    FROM [app].[PlacementOffer] PlacementOffer
                    LEFT JOIN [app].[PlacementDrive] PlacementDrive_alias1 
                            ON PlacementOffer.PlacementDriveId = PlacementDrive_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON PlacementOffer.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery_PlacementOfferListProfile => 
                  @"SELECT COUNT(DISTINCT PlacementOffer.ID)
                    FROM [app].[PlacementOffer] PlacementOffer
                    LEFT JOIN [app].[PlacementDrive] PlacementDrive_alias1 
                            ON PlacementOffer.PlacementDriveId = PlacementDrive_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON PlacementOffer.StudentId = StudentProfile_alias2.ID
                    ";
        #endregion

    }
}
