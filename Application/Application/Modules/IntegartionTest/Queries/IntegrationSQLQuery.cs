using Entities.Enums;

namespace Application.Modules.Integration.Queries
{
    public static class IntegrationSQLQuery
    {
        public static string Insert =>
            $@"
            INSERT INTO  [{DatabaseSchema.Admin.ToSchemaName()}].[IntegartionField]
            (
            PopulationCount, IsActive, CreatedOn, AccountBalance, Temperature,
            Name, Description, Age, Salary, Rank, BirthDate, StatusCode,
            [Switch], RangeSlider, Rating, ColorPicker, RichTextEditor,
            TimeDuration, Slider, Image, Signature, Barcode,
            CREATEDBY, MODIFIEDBY, CREATEDDATE, MODIFIEDDATE
            )
            VALUES
            (
            @PopulationCount, @IsActive, @CreatedOn, @AccountBalance, @Temperature,
            @Name, @Description, @Age, @Salary, @Rank, @BirthDate, @StatusCode,
            @Switch, @RangeSlider, @Rating, @ColorPicker, @RichTextEditor,
            @TimeDuration, @Slider, @Image, @Signature, @Barcode,
            @CREATEDBY, @MODIFIEDBY, GETDATE(), GETDATE()
            )

            SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

        public static string InsertChildOne =>
                $@"
            INSERT INTO [{DatabaseSchema.Admin.ToSchemaName()}].[ChaildOneIntegartionField]
            (
            IntegrationFieldID,
            PopulationCount, IsActive, CreatedOn, AccountBalance, Temperature,
            Name, Description, Age, Salary, Rank, BirthDate, StatusCode,
            [Switch], RangeSlider, Rating, ColorPicker, RichTextEditor,
            TimeDuration, Slider, Image, Signature, Barcode,
            CREATEDBY, MODIFIEDBY, CREATEDDATE, MODIFIEDDATE
            )
            VALUES
            (
            @IntegrationFieldID,
            @PopulationCount, @IsActive, @CreatedOn, @AccountBalance, @Temperature,
            @Name, @Description, @Age, @Salary, @Rank, @BirthDate, @StatusCode,
            @Switch, @RangeSlider, @Rating, @ColorPicker, @RichTextEditor,
            @TimeDuration, @Slider, @Image, @Signature, @Barcode,
            @CREATEDBY, @MODIFIEDBY, GETDATE(), GETDATE()
            )";

        public static string InsertChildTwo =>
            $@"
            INSERT INTO [{DatabaseSchema.Admin.ToSchemaName()}].[ChaildTwoIntegartionField]
            (
            IntegrationFieldID,
            PopulationCount, IsActive, CreatedOn, AccountBalance, Temperature,
            Name, Description, Age, Salary, Rank, BirthDate, StatusCode,
            [Switch], RangeSlider, Rating, ColorPicker, RichTextEditor,
            TimeDuration, Slider, Image, Signature, Barcode,
            CREATEDBY, MODIFIEDBY, CREATEDDATE, MODIFIEDDATE
            )
            VALUES
            (
            @IntegrationFieldID,
            @PopulationCount, @IsActive, @CreatedOn, @AccountBalance, @Temperature,
            @Name, @Description, @Age, @Salary, @Rank, @BirthDate, @StatusCode,
            @Switch, @RangeSlider, @Rating, @ColorPicker, @RichTextEditor,
            @TimeDuration, @Slider, @Image, @Signature, @Barcode,
            @CREATEDBY, @MODIFIEDBY, GETDATE(), GETDATE()
            )";

        public static string Update =>
                $@"
                UPDATE [{DatabaseSchema.Admin.ToSchemaName()}].[IntegartionField]
                SET
                    PopulationCount = @PopulationCount,
                    IsActive = @IsActive,
                    CreatedOn = @CreatedOn,
                    AccountBalance = @AccountBalance,
                    Temperature = @Temperature,
                    Name = @Name,
                    Description = @Description,
                    Age = @Age,
                    Salary = @Salary,
                    Rank = @Rank,
                    BirthDate = @BirthDate,
                    StatusCode = @StatusCode,
                    [Switch] = @Switch,
                    RangeSlider = @RangeSlider,
                    Rating = @Rating,
                    ColorPicker = @ColorPicker,
                    RichTextEditor = @RichTextEditor,
                    TimeDuration = @TimeDuration,
                    Slider = @Slider,
                    Image = @Image,
                    Signature = @Signature,
                    Barcode = @Barcode,
                    MODIFIEDBY = @MODIFIEDBY,
                    MODIFIEDDATE = GETDATE()
                WHERE Id = @Id;

                ";

        public static string DeleteChildOne => $@"
            DELETE FROM [{DatabaseSchema.Admin.ToSchemaName()}].[ChaildOneIntegartionField]
            WHERE IntegrationFieldID = @IntegrationFieldID";

       public static string DeleteChildTwo => $@"
            DELETE FROM [{DatabaseSchema.Admin.ToSchemaName()}].[ChaildTwoIntegartionField]
            WHERE IntegrationFieldID = @IntegrationFieldID";
    }
}