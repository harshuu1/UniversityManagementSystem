namespace Application.Modules.FeeInvoice.Queries
{
    public static class FeeInvoiceSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].FeeInvoice 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].FeeInvoice";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[FeeInvoice]
                      (
                          CreatedBy,
                         CreatedDate,
                         InvoiceNumber,
                         PlantId,
                         StudentId,
                         AcademicSessionId,
                         InvoiceDate,
                         DueDate,
                         TuitionFee,
                         ExamFee,
                         HostelFee,
                         TransportFee,
                         LateFee,
                         ScholarshipDiscount,
                         NetPayableAmount,
                         AmountPaid,
                         BalanceDue,
                         InvoiceStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @InvoiceNumber,
                         @PlantId,
                         @StudentId,
                         @AcademicSessionId,
                         @InvoiceDate,
                         @DueDate,
                         @TuitionFee,
                         @ExamFee,
                         @HostelFee,
                         @TransportFee,
                         @LateFee,
                         @ScholarshipDiscount,
                         @NetPayableAmount,
                         @AmountPaid,
                         @BalanceDue,
                         @InvoiceStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].FeeInvoice 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  InvoiceNumber = @InvoiceNumber,
                  PlantId = @PlantId,
                  StudentId = @StudentId,
                  AcademicSessionId = @AcademicSessionId,
                  InvoiceDate = @InvoiceDate,
                  DueDate = @DueDate,
                  TuitionFee = @TuitionFee,
                  ExamFee = @ExamFee,
                  HostelFee = @HostelFee,
                  TransportFee = @TransportFee,
                  LateFee = @LateFee,
                  ScholarshipDiscount = @ScholarshipDiscount,
                  NetPayableAmount = @NetPayableAmount,
                  AmountPaid = @AmountPaid,
                  BalanceDue = @BalanceDue,
                  InvoiceStatus = @InvoiceStatus 
               WHERE ID = @ID";

        #endregion

        #region FeeInvoiceForm POST & PUT
        public static string CreateFeeInvoiceForm => 
                    @"INSERT INTO [app].[FeeInvoice]
                      (
                          InvoiceNumber,
                        PlantId,
                        StudentId,
                        AcademicSessionId,
                        InvoiceDate,
                        DueDate,
                        TuitionFee,
                        ExamFee,
                        HostelFee,
                        TransportFee,
                        LateFee,
                        ScholarshipDiscount,
                        NetPayableAmount,
                        AmountPaid,
                        BalanceDue,
                        InvoiceStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @InvoiceNumber,
                        @PlantId,
                        @StudentId,
                        @AcademicSessionId,
                        @InvoiceDate,
                        @DueDate,
                        @TuitionFee,
                        @ExamFee,
                        @HostelFee,
                        @TransportFee,
                        @LateFee,
                        @ScholarshipDiscount,
                        @NetPayableAmount,
                        @AmountPaid,
                        @BalanceDue,
                        @InvoiceStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateFeeInvoiceForm => 
                      @"UPDATE [app].FeeInvoice 
                        SET 
                           InvoiceNumber = @InvoiceNumber,
                           PlantId = @PlantId,
                           StudentId = @StudentId,
                           AcademicSessionId = @AcademicSessionId,
                           InvoiceDate = @InvoiceDate,
                           DueDate = @DueDate,
                           TuitionFee = @TuitionFee,
                           ExamFee = @ExamFee,
                           HostelFee = @HostelFee,
                           TransportFee = @TransportFee,
                           LateFee = @LateFee,
                           ScholarshipDiscount = @ScholarshipDiscount,
                           NetPayableAmount = @NetPayableAmount,
                           AmountPaid = @AmountPaid,
                           BalanceDue = @BalanceDue,
                           InvoiceStatus = @InvoiceStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[FeeInvoice]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT FeeInvoice.*,
                         FeeInvoice.InvoiceNumber,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         AcademicSession_alias3.SessionName AS AcademicSessionId_AcademicSession,
                         FeeInvoice.InvoiceDate,
                         FeeInvoice.DueDate,
                         FeeInvoice.TuitionFee,
                         FeeInvoice.ScholarshipDiscount,
                         FeeInvoice.NetPayableAmount,
                         FeeInvoice.AmountPaid,
                         FeeInvoice.BalanceDue,
                         FeeInvoice.InvoiceStatus
                    FROM [app].[FeeInvoice] FeeInvoice
                    LEFT JOIN [app].[Campus] Campus_alias1 
                        ON FeeInvoice.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON FeeInvoice.StudentId = StudentProfile_alias2.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias3 
                        ON FeeInvoice.AcademicSessionId = AcademicSession_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT FeeInvoice.ID)
                     FROM [app].[FeeInvoice] FeeInvoice
                     LEFT JOIN [app].[Campus] Campus_alias1 
                        ON FeeInvoice.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                        ON FeeInvoice.StudentId = StudentProfile_alias2.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias3 
                        ON FeeInvoice.AcademicSessionId = AcademicSession_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 32
        public static string BaseQuery_FeeInvoiceListProfile => 
                  @"SELECT
                         DISTINCT FeeInvoice.ID,
                         FeeInvoice.InvoiceNumber,
                         FeeInvoice.PlantId,
                         Campus_alias1.CampusName AS PlantId_Campus,
                         FeeInvoice.StudentId,
                         StudentProfile_alias2.FullName AS StudentId_StudentProfile,
                         FeeInvoice.AcademicSessionId,
                         AcademicSession_alias3.SessionName AS AcademicSessionId_AcademicSession,
                         FeeInvoice.InvoiceDate,
                         FeeInvoice.DueDate,
                         FeeInvoice.TuitionFee,
                         FeeInvoice.ScholarshipDiscount,
                         FeeInvoice.NetPayableAmount,
                         FeeInvoice.AmountPaid,
                         FeeInvoice.BalanceDue,
                         FeeInvoice.InvoiceStatus
                    FROM [app].[FeeInvoice] FeeInvoice
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON FeeInvoice.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON FeeInvoice.StudentId = StudentProfile_alias2.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias3 
                            ON FeeInvoice.AcademicSessionId = AcademicSession_alias3.ID
                    ";
        public static string CountQuery_FeeInvoiceListProfile => 
                  @"SELECT COUNT(DISTINCT FeeInvoice.ID)
                    FROM [app].[FeeInvoice] FeeInvoice
                    LEFT JOIN [app].[Campus] Campus_alias1 
                            ON FeeInvoice.PlantId = Campus_alias1.ID
LEFT JOIN [app].[StudentProfile] StudentProfile_alias2 
                            ON FeeInvoice.StudentId = StudentProfile_alias2.ID
LEFT JOIN [app].[AcademicSession] AcademicSession_alias3 
                            ON FeeInvoice.AcademicSessionId = AcademicSession_alias3.ID
                    ";
        #endregion

    }
}
