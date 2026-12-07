namespace Application.Modules.PaymentCollection.Queries
{
    public static class PaymentCollectionSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].PaymentCollection 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].PaymentCollection";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[PaymentCollection]
                      (
                          CreatedBy,
                         CreatedDate,
                         ReceiptNumber,
                         FeeInvoiceId,
                         StudentId,
                         PaymentDate,
                         PaymentMode,
                         GatewayRef,
                         AmountPaid,
                         ReconciliationStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @ReceiptNumber,
                         @FeeInvoiceId,
                         @StudentId,
                         @PaymentDate,
                         @PaymentMode,
                         @GatewayRef,
                         @AmountPaid,
                         @ReconciliationStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].PaymentCollection 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ReceiptNumber = @ReceiptNumber,
                  FeeInvoiceId = @FeeInvoiceId,
                  StudentId = @StudentId,
                  PaymentDate = @PaymentDate,
                  PaymentMode = @PaymentMode,
                  GatewayRef = @GatewayRef,
                  AmountPaid = @AmountPaid,
                  ReconciliationStatus = @ReconciliationStatus 
               WHERE ID = @ID";

        #endregion

        #region PaymentCollectionForm POST & PUT
        public static string CreatePaymentCollectionForm => 
                    @"INSERT INTO [app].[PaymentCollection]
                      (
                          ReceiptNumber,
                        FeeInvoiceId,
                        StudentId,
                        PaymentDate,
                        PaymentMode,
                        GatewayRef,
                        AmountPaid,
                        ReconciliationStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @ReceiptNumber,
                        @FeeInvoiceId,
                        @StudentId,
                        @PaymentDate,
                        @PaymentMode,
                        @GatewayRef,
                        @AmountPaid,
                        @ReconciliationStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdatePaymentCollectionForm => 
                      @"UPDATE [app].PaymentCollection 
                        SET 
                           ReceiptNumber = @ReceiptNumber,
                           FeeInvoiceId = @FeeInvoiceId,
                           StudentId = @StudentId,
                           PaymentDate = @PaymentDate,
                           PaymentMode = @PaymentMode,
                           GatewayRef = @GatewayRef,
                           AmountPaid = @AmountPaid,
                           ReconciliationStatus = @ReconciliationStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[PaymentCollection]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT PaymentCollection.*,
                         PaymentCollection.ReceiptNumber,
                         FeeInvoice_alias1.InvoiceNumber AS FeeInvoiceId_FeeInvoice,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         PaymentCollection.PaymentDate,
                         PaymentCollection.PaymentMode,
                         PaymentCollection.GatewayRef,
                         PaymentCollection.AmountPaid,
                         PaymentCollection.ReconciliationStatus
                    FROM [app].[PaymentCollection] PaymentCollection
                    LEFT JOIN [app].[FeeInvoice] FeeInvoice_alias1 
                        ON PaymentCollection.FeeInvoiceId = FeeInvoice_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON PaymentCollection.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT PaymentCollection.ID)
                     FROM [app].[PaymentCollection] PaymentCollection
                     LEFT JOIN [app].[FeeInvoice] FeeInvoice_alias1 
                        ON PaymentCollection.FeeInvoiceId = FeeInvoice_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON PaymentCollection.StudentId = StudentProfile_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 34
        public static string BaseQuery_PaymentCollectionListProfile => 
                  @"SELECT
                         DISTINCT PaymentCollection.ID,
                         PaymentCollection.ReceiptNumber,
                         PaymentCollection.FeeInvoiceId,
                         FeeInvoice_alias1.InvoiceNumber AS FeeInvoiceId_FeeInvoice,
                         PaymentCollection.StudentId,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         PaymentCollection.PaymentDate,
                         PaymentCollection.PaymentMode,
                         PaymentCollection.GatewayRef,
                         PaymentCollection.AmountPaid,
                         PaymentCollection.ReconciliationStatus
                    FROM [app].[PaymentCollection] PaymentCollection
                    LEFT JOIN [app].[FeeInvoice] FeeInvoice_alias1 
                            ON PaymentCollection.FeeInvoiceId = FeeInvoice_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON PaymentCollection.StudentId = StudentProfile_alias2.ID
                    ";
        public static string CountQuery_PaymentCollectionListProfile => 
                  @"SELECT COUNT(DISTINCT PaymentCollection.ID)
                    FROM [app].[PaymentCollection] PaymentCollection
                    LEFT JOIN [app].[FeeInvoice] FeeInvoice_alias1 
                            ON PaymentCollection.FeeInvoiceId = FeeInvoice_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON PaymentCollection.StudentId = StudentProfile_alias2.ID
                    ";
        #endregion

    }
}
