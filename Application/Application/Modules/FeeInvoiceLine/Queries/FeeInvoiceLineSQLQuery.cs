namespace Application.Modules.FeeInvoiceLine.Queries
{
    public static class FeeInvoiceLineSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].FeeInvoiceLine 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].FeeInvoiceLine";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[FeeInvoiceLine]
                      (
                          FeeInvoiceId,
                         CreatedBy,
                         CreatedDate,
                         LineCode,
                         FeeHeadId,
                         Quantity,
                         UnitFee,
                         DiscountAmount,
                         LineTotal
                      )
                      VALUES
                      (
                          @FeeInvoiceId,
                         @CreatedBy,
                         @CreatedDate,
                         @LineCode,
                         @FeeHeadId,
                         @Quantity,
                         @UnitFee,
                         @DiscountAmount,
                         @LineTotal
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].FeeInvoiceLine 
               SET
                  FeeInvoiceId = @FeeInvoiceId,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  LineCode = @LineCode,
                  FeeHeadId = @FeeHeadId,
                  Quantity = @Quantity,
                  UnitFee = @UnitFee,
                  DiscountAmount = @DiscountAmount,
                  LineTotal = @LineTotal 
               WHERE ID = @ID";

        #endregion

        #region FeeInvoiceLineForm POST & PUT
        public static string CreateFeeInvoiceLineForm => 
                    @"INSERT INTO [app].[FeeInvoiceLine]
                      (
                          LineCode,
                        FeeHeadId,
                        Quantity,
                        UnitFee,
                        DiscountAmount,
                        LineTotal,
                        CreatedBy,
                        CreatedDate,
                        FeeInvoiceId
                      )
                      VALUES
                      (
                          @LineCode,
                        @FeeHeadId,
                        @Quantity,
                        @UnitFee,
                        @DiscountAmount,
                        @LineTotal,
                        @CreatedBy,
                        @CreatedDate,
                        @FeeInvoiceId
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateFeeInvoiceLineForm => 
                      @"UPDATE [app].FeeInvoiceLine 
                        SET 
                           LineCode = @LineCode,
                           FeeHeadId = @FeeHeadId,
                           Quantity = @Quantity,
                           UnitFee = @UnitFee,
                           DiscountAmount = @DiscountAmount,
                           LineTotal = @LineTotal,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate,
                           FeeInvoiceId = @FeeInvoiceId 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[FeeInvoiceLine]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT FeeInvoiceLine.*,
                         FeeInvoiceLine.LineCode,
                         FeeHead_alias1.FeeHeadName AS FeeHeadId_FeeHead,
                         FeeInvoiceLine.Quantity,
                         FeeInvoiceLine.UnitFee,
                         FeeInvoiceLine.DiscountAmount,
                         FeeInvoiceLine.LineTotal
                    FROM [app].[FeeInvoiceLine] FeeInvoiceLine
                    LEFT JOIN [app].[FeeHead] FeeHead_alias1 
                        ON FeeInvoiceLine.FeeHeadId = FeeHead_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT FeeInvoiceLine.ID)
                     FROM [app].[FeeInvoiceLine] FeeInvoiceLine
                     LEFT JOIN [app].[FeeHead] FeeHead_alias1 
                        ON FeeInvoiceLine.FeeHeadId = FeeHead_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 33
        public static string BaseQuery_FeeInvoiceLineListProfile => 
                  @"SELECT
                         DISTINCT FeeInvoiceLine.ID,
                         FeeInvoiceLine.LineCode,
                         FeeInvoiceLine.FeeHeadId,
                         FeeHead_alias1.FeeHeadName AS FeeHeadId_FeeHead,
                         FeeInvoiceLine.Quantity,
                         FeeInvoiceLine.UnitFee,
                         FeeInvoiceLine.DiscountAmount,
                         FeeInvoiceLine.LineTotal
                    FROM [app].[FeeInvoiceLine] FeeInvoiceLine
                    LEFT JOIN [app].[FeeHead] FeeHead_alias1 
                            ON FeeInvoiceLine.FeeHeadId = FeeHead_alias1.ID
                    ";
        public static string CountQuery_FeeInvoiceLineListProfile => 
                  @"SELECT COUNT(DISTINCT FeeInvoiceLine.ID)
                    FROM [app].[FeeInvoiceLine] FeeInvoiceLine
                    LEFT JOIN [app].[FeeHead] FeeHead_alias1 
                            ON FeeInvoiceLine.FeeHeadId = FeeHead_alias1.ID
                    ";
        #endregion

    }
}
